from __future__ import annotations

import json
import tempfile
import unittest
from pathlib import Path

from Tools.local_event_logger import LocalJsonlEventLogger


class LocalJsonlEventLoggerTests(unittest.TestCase):
    def test_records_are_valid_jsonl_and_preserve_ids(self) -> None:
        with tempfile.TemporaryDirectory() as directory:
            logger = LocalJsonlEventLogger(directory)
            self.assertTrue(
                logger.emit(
                    "job_complete",
                    "2026-11-09T12:00:00Z",
                    run_id="fixture-run-001",
                    job_id="job_awning",
                    properties={"firstClear": True},
                    event_id="fixture-event-001",
                )
            )
            line = (Path(directory) / "events-000001.jsonl").read_text(encoding="utf-8").splitlines()[0]
            record = json.loads(line)
            self.assertEqual(record["eventType"], "job_complete")
            self.assertEqual(record["timestampUtc"], "2026-11-09T12:00:00Z")
            self.assertEqual(record["runId"], "fixture-run-001")
            self.assertEqual(record["jobId"], "job_awning")
            self.assertEqual(record["eventId"], "fixture-event-001")

    def test_rotation_keeps_total_disk_usage_bounded(self) -> None:
        with tempfile.TemporaryDirectory() as directory:
            logger = LocalJsonlEventLogger(directory, max_file_bytes=256, max_files=2)
            for index in range(20):
                self.assertTrue(
                    logger.emit(
                        "material_collected",
                        "2026-11-09T12:00:00Z",
                        run_id=f"fixture-run-{index}",
                        properties={"materialId": "wood", "acceptedQuantity": 1},
                    )
                )
            files = sorted(Path(directory).glob("events-*.jsonl"))
            self.assertLessEqual(len(files), 2)
            self.assertLessEqual(sum(path.stat().st_size for path in files), 512)
            for path in files:
                for line in path.read_text(encoding="utf-8").splitlines():
                    json.loads(line)

    def test_disk_failure_returns_false_and_caller_can_continue(self) -> None:
        with tempfile.TemporaryDirectory() as directory:
            blocked = Path(directory) / "not-a-directory"
            blocked.write_text("fixture", encoding="utf-8")
            logger = LocalJsonlEventLogger(blocked)
            continued = logger.emit(
                "save_failed",
                "2026-11-09T12:00:00Z",
                run_id="fixture-run-001",
                properties={"failureCategory": "simulated-write-failure"},
            )
            self.assertFalse(continued)
            self.assertTrue(True, "caller remains free to continue after logger failure")

    def test_rejects_missing_event_contract_fields(self) -> None:
        with tempfile.TemporaryDirectory() as directory:
            logger = LocalJsonlEventLogger(directory)
            self.assertFalse(logger.emit("", "2026-11-09T12:00:00Z"))
            self.assertFalse(logger.emit("job_start", "2026-11-09T12:00:00"))


if __name__ == "__main__":
    unittest.main()
