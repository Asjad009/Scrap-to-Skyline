from __future__ import annotations

import shutil
import tempfile
from pathlib import Path

from local_event_logger import LocalJsonlEventLogger


def main() -> None:
    target = Path("Docs/Fixtures/m4a-local-events-sample.jsonl")
    with tempfile.TemporaryDirectory() as directory:
        logger = LocalJsonlEventLogger(directory, max_file_bytes=4096, max_files=2)
        events = [
            ("session_start", None, None, {"buildType": "fixture", "configVersion": "m4a-fixture"}),
            ("material_collected", "fixture-run-001", "job_awning", {"materialId": "wood", "acceptedQuantity": 4}),
            ("deposit_committed", "fixture-run-001", "job_awning", {"materialId": "wood", "acceptedQuantity": 4}),
            ("job_complete", "fixture-run-001", "job_awning", {"firstClear": True}),
            ("save_failed", "fixture-run-001", "job_awning", {"failureCategory": "fixture-write-failure"}),
            ("replay_started", "fixture-run-002", "fixture-yard", {"source": "fixture"}),
        ]
        for index, (event_type, run_id, job_id, properties) in enumerate(events, start=1):
            if not logger.emit(
                event_type,
                f"2026-11-09T12:00:{index:02d}Z",
                run_id=run_id,
                job_id=job_id,
                properties=properties,
                event_id=f"fixture-event-{index:03d}",
            ):
                raise RuntimeError(f"fixture event failed: {event_type}")
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(Path(directory) / "events-000001.jsonl", target)


if __name__ == "__main__":
    main()
