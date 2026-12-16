import sys
import os
import time
import unittest
import multiprocessing

# Ensure parent directory is in python path
sys.path.insert(0, os.path.abspath(os.path.join(os.path.dirname(__file__), '..')))

from db.database import db_manager, AIDatabaseManager
from services.cost_ledger import AICostLedger

def mp_worker_reserve(learner_id: str, model_id: str, cost_zar: float, cap: float, return_dict, key: str):
    db = AIDatabaseManager()
    res = db.atomic_reserve_budget(learner_id, model_id, cost_zar, cap)
    return_dict[key] = res

def mp_worker_idempotency(key: str, learner_id: str, payload_json: dict, return_dict):
    db = AIDatabaseManager()
    db.save_idempotent_record(key, learner_id, f"hash_{key}", payload_json)
    return_dict["saved"] = True

class TestPostgresDistributedAccounting(unittest.TestCase):

    def test_01_multiprocess_atomic_budget_reservation(self):
        """Test 1: Multi-process atomic budget reservation across independent OS processes."""
        learner_id = f"learner_mp_{int(time.time() * 1000)}"
        manager = multiprocessing.Manager()
        return_dict = manager.dict()

        # Process 1 reserves R15.00 against R25.00 cap (Allowed)
        p1 = multiprocessing.Process(target=mp_worker_reserve, args=(learner_id, "gpt-4o", 15.00, 25.00, return_dict, "p1"))
        # Process 2 reserves R12.00 against R25.00 cap simultaneously (R15 + R12 = R27 > R25 -> Rejected)
        p2 = multiprocessing.Process(target=mp_worker_reserve, args=(learner_id, "gpt-4o", 12.00, 25.00, return_dict, "p2"))

        p1.start()
        p2.start()
        p1.join()
        p2.join()

        res1 = return_dict.get("p1")
        res2 = return_dict.get("p2")

        # One process must be allowed and the other process blocked
        allowed_count = (1 if res1 and res1["allowed"] else 0) + (1 if res2 and res2["allowed"] else 0)
        blocked_count = (1 if res1 and not res1["allowed"] else 0) + (1 if res2 and not res2["allowed"] else 0)

        self.assertEqual(allowed_count, 1, "Exactly one multi-process reservation should succeed.")
        self.assertEqual(blocked_count, 1, "The competing multi-process reservation exceeding cap must be atomically blocked.")

    def test_02_multiprocess_durable_idempotency(self):
        """Test 2: Multi-process durable idempotency cache across independent OS processes."""
        key = f"idemp_mp_shared_{int(time.time() * 1000)}"
        learner_id = "learner_idemp_mp"
        manager = multiprocessing.Manager()
        return_dict = manager.dict()

        # Process 1 writes idempotency record to database
        p1 = multiprocessing.Process(target=mp_worker_idempotency, args=(key, learner_id, {"success": True, "generated_text": "Shared DB answer"}, return_dict))
        p1.start()
        p1.join()

        # Process 2 (separate DB manager) queries the record
        db2 = AIDatabaseManager()
        cached = db2.get_idempotent_record(key)
        self.assertIsNotNone(cached, "Process 2 should retrieve idempotency record written by Process 1 from database.")
        self.assertEqual(cached["generated_text"], "Shared DB answer")

    def test_03_process_restart_durability(self):
        """Test 3: Process restart durability (Simulating container redeployment)."""
        db1 = AIDatabaseManager()
        req_id = f"req_restart_test_{int(time.time() * 1000)}"
        learner_id = "learner_restart_test"

        db1.atomic_reconcile_reservation(None, req_id, None, "AI_TUTOR", learner_id, "OpenAI", "gpt-4o-mini", 500, 250, 0.0054, "OpenAI", True)

        # Re-initialize DB manager (simulating container restart)
        db2 = AIDatabaseManager()
        records = db2.get_all_usage_records()
        matching = [r for r in records if r["request_id"] == req_id]
        self.assertEqual(len(matching), 1, "Usage record must survive container/process restart.")
        self.assertEqual(matching[0]["calculated_cost_zar"], 0.0054)

    def test_04_uncertain_outcome_reconciliation_exception(self):
        """Test 4: Uncertain outcome logging and reconciliation exception recording."""
        db = AIDatabaseManager()
        req_id = f"req_timeout_{int(time.time() * 1000)}"
        exc_id = db.record_reconciliation_exception(req_id, "learner_timeout_user", "gpt-4o", "HTTP Timeout after request transmission")

        records = db.get_all_usage_records()
        matching = [r for r in records if r["request_id"] == req_id]
        self.assertEqual(len(matching), 1)
        self.assertEqual(matching[0]["execution_state"], "UNKNOWN_OUTCOME")

if __name__ == "__main__":
    unittest.main()
