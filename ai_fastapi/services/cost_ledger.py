import time
from typing import Dict, Any, List, Optional
from pydantic import BaseModel

class AIModelPricing(BaseModel):
    provider: str
    model_id: str
    input_per_1k_tokens_zar: float
    output_per_1k_tokens_zar: float
    image_per_request_zar: float = 0.0
    audio_per_minute_zar: float = 0.0
    pricing_source: str = "OpenAI Official Pricing (ZAR 18.00/USD)"
    effective_date: str = "2026-01-01"

AI_MODEL_PRICING_CATALOGUE: Dict[str, AIModelPricing] = {
    "gpt-4o-mini": AIModelPricing(
        provider="OpenAI",
        model_id="gpt-4o-mini",
        input_per_1k_tokens_zar=0.0027,   # $0.15 per 1M input tokens
        output_per_1k_tokens_zar=0.0108,  # $0.60 per 1M output tokens
        pricing_source="OpenAI Official Pricing (ZAR 18.00/USD)"
    ),
    "gpt-4o": AIModelPricing(
        provider="OpenAI",
        model_id="gpt-4o",
        input_per_1k_tokens_zar=0.09,     # $5.00 per 1M input tokens
        output_per_1k_tokens_zar=0.36,    # $20.00 per 1M output tokens
        image_per_request_zar=0.18,
        pricing_source="OpenAI Official Pricing (ZAR 18.00/USD)"
    ),
    "whisper-tts": AIModelPricing(
        provider="OpenAI",
        model_id="whisper-tts",
        input_per_1k_tokens_zar=0.0,
        output_per_1k_tokens_zar=0.0,
        audio_per_minute_zar=0.11,
        pricing_source="OpenAI Official Pricing (ZAR 18.00/USD)"
    )
}

class AIUsageRecord(BaseModel):
    request_id: str
    service_name: str
    learner_id: str
    provider: str
    model_id: str
    input_tokens: int
    output_tokens: int
    calculated_cost_zar: float
    currency: str = "ZAR"
    pricing_source: str
    timestamp: str
    success: bool

class AIBudgetPolicy(BaseModel):
    tier: str
    allocated_budget_zar: float
    warning_threshold_70: float
    warning_threshold_85: float
    hard_limit_100: float

AI_BUDGET_POLICIES: Dict[str, AIBudgetPolicy] = {
    "essential": AIBudgetPolicy(tier="Essential", allocated_budget_zar=12.00, warning_threshold_70=8.40, warning_threshold_85=10.20, hard_limit_100=12.00),
    "plus": AIBudgetPolicy(tier="Plus", allocated_budget_zar=25.00, warning_threshold_70=17.50, warning_threshold_85=21.25, hard_limit_100=25.00),
    "premium": AIBudgetPolicy(tier="Premium", allocated_budget_zar=40.00, warning_threshold_70=28.00, warning_threshold_85=34.00, hard_limit_100=40.00)
}

class AICostLedger:
    def __init__(self):
        self.ledger: List[AIUsageRecord] = []

    def calculate_cost(self, model_id: str, input_tokens: int, output_tokens: int, audio_minutes: float = 0.0, image_requests: int = 0) -> Dict[str, Any]:
        pricing = AI_MODEL_PRICING_CATALOGUE.get(model_id, AI_MODEL_PRICING_CATALOGUE["gpt-4o-mini"])

        cost = (input_tokens / 1000.0) * pricing.input_per_1k_tokens_zar + \
               (output_tokens / 1000.0) * pricing.output_per_1k_tokens_zar + \
               (audio_minutes * pricing.audio_per_minute_zar) + \
               (image_requests * pricing.image_per_request_zar)

        return {
            "cost_zar": round(cost, 6),
            "pricing_source": pricing.pricing_source,
            "provider": pricing.provider
        }

    def record_usage(
        self,
        request_id: str,
        service_name: str,
        learner_id: str,
        model_id: str,
        input_tokens: int,
        output_tokens: int,
        success: bool = True,
        tier: str = "plus"
    ) -> Dict[str, Any]:

        calc = self.calculate_cost(model_id, input_tokens, output_tokens)
        record = AIUsageRecord(
            request_id=request_id,
            service_name=service_name,
            learner_id=learner_id,
            provider=calc["provider"],
            model_id=model_id,
            input_tokens=input_tokens,
            output_tokens=output_tokens,
            calculated_cost_zar=calc["cost_zar"],
            currency="ZAR",
            pricing_source=calc["pricing_source"],
            timestamp=time.strftime("%Y-%m-%dT%H:%M:%SZ", time.gmtime()),
            success=success
        )

        self.ledger.append(record)

        # Calculate learner total spend
        learner_spend = sum(r.calculated_cost_zar for r in self.ledger if r.learner_id == learner_id and r.success)
        policy = AI_BUDGET_POLICIES.get(tier.lower(), AI_BUDGET_POLICIES["plus"])

        budget_status = "NORMAL"
        if learner_spend >= policy.hard_limit_100:
            budget_status = "EXCEEDED_100"
        elif learner_spend >= policy.warning_threshold_85:
            budget_status = "WARNING_85"
        elif learner_spend >= policy.warning_threshold_70:
            budget_status = "WARNING_70"

        return {
            "record": record.model_dump(),
            "learner_total_spend_zar": round(learner_spend, 4),
            "budget_status": budget_status,
            "is_blocked": budget_status == "EXCEEDED_100"
        }

    def get_ledger_records(self) -> List[Dict[str, Any]]:
        return [r.model_dump() for r in self.ledger]

cost_ledger = AICostLedger()
