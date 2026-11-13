"""Bounded local JSONL event logging for offline diagnostics.

This module deliberately has no Unity, network, analytics SDK, or gameplay
dependency. Callers can ignore a False return from emit and continue play.
"""

from __future__ import annotations

import json
import os
import uuid
from datetime import datetime, timezone
from pathlib import Path
from typing import Any


EVENT_SCHEMA_VERSION = 1


class LocalJsonlEventLogger:
    """Write bounded, append-only event files with failure isolation."""

    def __init__(
        self,
        directory: str | os.PathLike[str],
        *,
        max_file_bytes: int = 1024 * 1024,
        max_files: int = 5,
    ) -> None:
        if max_file_bytes < 128:
            raise ValueError("max_file_bytes must be at least 128")
        if max_files < 1:
            raise ValueError("max_files must be at least 1")
        self.directory = Path(directory)
        self.max_file_bytes = max_file_bytes
        self.max_files = max_files

    def emit(
        self,
        event_type: str,
        timestamp_utc: str,
        *,
        run_id: str | None = None,
        job_id: str | None = None,
        properties: dict[str, Any] | None = None,
        event_id: str | None = None,
    ) -> bool:
        """Append one event; return False instead of raising on disk failure."""
        try:
            record = self._record(
                event_type,
                timestamp_utc,
                run_id=run_id,
                job_id=job_id,
                properties=properties,
                event_id=event_id,
            )
            encoded = (json.dumps(record, separators=(",", ":"), ensure_ascii=False) + "\n").encode("utf-8")
            self.directory.mkdir(parents=True, exist_ok=True)
            self._append_bounded(encoded)
            return True
        except (OSError, TypeError, ValueError):
            return False

    def _record(
        self,
        event_type: str,
        timestamp_utc: str,
        *,
        run_id: str | None,
        job_id: str | None,
        properties: dict[str, Any] | None,
        event_id: str | None,
    ) -> dict[str, Any]:
        if not isinstance(event_type, str) or not event_type.strip():
            raise ValueError("event_type is required")
        if not isinstance(timestamp_utc, str) or not timestamp_utc.strip():
            raise ValueError("timestamp_utc is required")
        parsed = datetime.fromisoformat(timestamp_utc.replace("Z", "+00:00"))
        if parsed.tzinfo is None or parsed.utcoffset() is None:
            raise ValueError("timestamp_utc must include a timezone")
        for name, value in (("run_id", run_id), ("job_id", job_id), ("event_id", event_id)):
            if value is not None and (not isinstance(value, str) or not value.strip()):
                raise ValueError(f"{name} must be a non-empty string")
        if properties is not None and not isinstance(properties, dict):
            raise ValueError("properties must be an object")

        record: dict[str, Any] = {
            "schemaVersion": EVENT_SCHEMA_VERSION,
            "eventId": event_id or str(uuid.uuid4()),
            "eventType": event_type,
            "timestampUtc": timestamp_utc,
        }
        if run_id is not None:
            record["runId"] = run_id
        if job_id is not None:
            record["jobId"] = job_id
        if properties:
            record["properties"] = properties
        return record

    def _append_bounded(self, encoded: bytes) -> None:
        current = self._current_file()
        if current.exists() and current.stat().st_size + len(encoded) > self.max_file_bytes:
            current = self._rotate()
        if len(encoded) > self.max_file_bytes:
            raise ValueError("event exceeds max_file_bytes")
        with current.open("ab") as stream:
            stream.write(encoded)

    def _current_file(self) -> Path:
        files = self._files()
        if not files:
            return self.directory / "events-000001.jsonl"
        return files[-1]

    def _rotate(self) -> Path:
        files = self._files()
        if len(files) >= self.max_files:
            files[0].unlink()
            files = files[1:]
        next_number = int(files[-1].stem.split("-")[-1]) + 1 if files else 1
        return self.directory / f"events-{next_number:06d}.jsonl"

    def _files(self) -> list[Path]:
        return sorted(self.directory.glob("events-*.jsonl"))


def utc_now() -> str:
    return datetime.now(timezone.utc).isoformat(timespec="milliseconds").replace("+00:00", "Z")
