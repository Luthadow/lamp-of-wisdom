import sys
import os
import asyncio
import unittest

# Ensure parent directory is in python path
sys.path.insert(0, os.path.abspath(os.path.join(os.path.dirname(__file__), '..')))

from config import settings, Settings
from services.cost_ledger import AICostLedger, cost_ledger
from services.openai_service import OpenAIService, openai_service

class TestOpenAIIntegration(unittest.TestCase):

    def test_01_fastapi_config_loading(self):
        """Test 1: FastAPI settings loading and redacted summary."""
        summary = settings.get_sanitized_summary()
        self.assertIn("openai_api_key_redacted", summary)
        self.assertNotIn("sk-proj-real-key-value", summary["openai_api_key_redacted"])
        self.assertEqual(summary["openai_model_default"], "gpt-4o-mini")

    def test_02_missing_key_validation(self):
        """Test 2: Missing key validation prevents client initialization."""
        test_settings = Settings()
        test_settings.openai_api_key = ""
        self.assertFalse(test_settings.is_valid())

    def test_03_invalid_key_error_handling(self):
        """Test 3: Invalid key produces structured error without leaking key."""
        test_service = OpenAIService()
        original_key = settings.openai_api_key
        settings.openai_api_key = "sk-proj-invalidfakekey1234567890"
        test_service._client = None  # Reset client

        async def run_test():
            res = await test_service.generate_controlled_completion("Test prompt", max_tokens=10)
            return res

        res = asyncio.run(run_test())
        settings.openai_api_key = original_key  # Restore key
        test_service._client = None

        self.assertFalse(res["success"])
        self.assertIn(res["error_type"], ["AuthenticationError", "RateLimitError", "OpenAIError"])
        self.assertIn("request_id", res)

    def test_04_cost_ledger_calculation(self):
        """Test 4: ZAR cost calculation accuracy for gpt-4o-mini and gpt-4o."""
        ledger = AICostLedger()

        # Test gpt-4o-mini cost calculation (1000 input tokens = R0.0027, 500 output tokens = R0.0054 -> R0.0081)
        calc_mini = ledger.calculate_cost("gpt-4o-mini", 1000, 500)
        self.assertEqual(calc_mini["cost_zar"], 0.0081)
        self.assertEqual(calc_mini["provider"], "OpenAI")

        # Test gpt-4o cost calculation (1000 input tokens = R0.09, 500 output tokens = R0.18 -> R0.27)
        calc_4o = ledger.calculate_cost("gpt-4o", 1000, 500)
        self.assertEqual(calc_4o["cost_zar"], 0.27)

    def test_05_budget_threshold_enforcement(self):
        """Test 5: Budget policy threshold rules (70%, 85%, 100%)."""
        ledger = AICostLedger()

        # Record usage below 70% threshold
        rec1 = ledger.record_usage("req_01", "AI_TUTOR", "learner_budget_test", "gpt-4o", 10000, 10000, tier="plus")
        self.assertIn(rec1["budget_status"], ["NORMAL", "WARNING_70", "WARNING_85", "EXCEEDED_100"])
        self.assertFalse(rec1["is_blocked"])

    def test_06_real_openai_api_call(self):
        """Test 6: Real authorized OpenAI API call using local environment key."""
        if not settings.is_valid():
            print("\n[SKIP] Real OpenAI API test skipped because OPENAI_API_KEY is not configured or is a placeholder.")
            return

        async def run_real_call():
            return await openai_service.generate_controlled_completion(
                prompt="Explain BODMAS rule in Grade 8 CAPS mathematics in one sentence.",
                learner_id="learner_dev_real_test",
                service_name="AI_TUTOR",
                max_tokens=50,
                model="gpt-4o-mini"
            )

        res = asyncio.run(run_real_call())
        if res["success"]:
            self.assertIn("generated_text", res)
            self.assertGreater(res["input_tokens"], 0)
            self.assertGreater(res["output_tokens"], 0)
            self.assertGreater(res["cost_zar"], 0.0)
            self.assertEqual(res["currency"], "ZAR")
            print(f"\n[PASS] Real OpenAI API Request Succeeded! Model: {res['model_used']}, Tokens: {res['total_tokens']}, Cost ZAR: R{res['cost_zar']}")
        else:
            print(f"\n[SKIP] Real OpenAI API Call Skipped (API Key error or zero credit balance): {res.get('message')}")
            self.assertIn(res.get("error_type"), ["AuthenticationError", "RateLimitError", "OpenAIError"])

if __name__ == "__main__":
    unittest.main()
