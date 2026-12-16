import time
import threading
from typing import Dict, Any, List, Optional
from pydantic import BaseModel, Field

class AIModelPricing(BaseModel):
    provider: str
    model_id: str
    input_usd_per_1m: float
    output_usd_per_1m: float
    image_usd_per_request: float = 0.0
    audio_usd_per_minute: float = 0.0
    input_per_1k_tokens_zar: float
    output_per_1k_tokens_zar: float
    image_per_request_zar: float = 0.0
    audio_per_minute_zar: float = 0.0
    pricing_source: str = "OpenAI Official Pricing"
    effective_date: str = "2026-01-01"

class AIUsageRecord(BaseModel):
    request_id: str
    idempotency_key: Optional[str] = None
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
    is_retry: bool = False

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
    def __init__(self, zar_per_usd: float = 18.00):
        self.lock = threading.Lock()
        self.zar_per_usd: float = zar_per_usd
        self.ledger: List[AIUsageRecord] = []
        self.pending_reservations: Dict[str, float] = {} # reservation_id -> estimated_cost_zar
        self.learner_reservations: Dict[str, List[str]] = {} # learner_id -> list of reservation_ids
        self.idempotency_cache: Dict[str, Dict[str, Any]] = {} # idempotency_key -> cached_response

        self.pricing_catalogue: Dict[str, AIModelPricing] = {}
        self.update_exchange_rate(zar_per_usd)

    def update_exchange_rate(self, new_rate: float) -> None:
        with self.lock:
            self.zar_per_usd = new_rate
            self.pricing_catalogue = {
                "gpt-4o-mini": AIModelPricing(
                    provider="OpenAI",
                    model_id="gpt-4o-mini",
                    input_usd_per_1m=0.15,
                    output_usd_per_1m=0.60,
                    input_per_1k_tokens_zar=round((0.15 / 1000.0) * new_rate, 6),   # R0.0027 @ R18
                    output_per_1k_tokens_zar=round((0.60 / 1000.0) * new_rate, 6),  # R0.0108 @ R18
                    pricing_source=f"OpenAI Official Pricing (ZAR {new_rate:.2f}/USD)"
                ),
                "gpt-4o": AIModelPricing(
                    provider="OpenAI",
                    model_id="gpt-4o",
                    input_usd_per_1m=5.00,
                    output_usd_per_1m=20.00,
                    image_usd_per_request=0.01,
                    input_per_1k_tokens_zar=round((5.00 / 1000.0) * new_rate, 6),   # R0.09 @ R18
                    output_per_1k_tokens_zar=round((20.00 / 1000.0) * new_rate, 6), # R0.36 @ R18
                    image_per_request_zar=round(0.01 * new_rate, 6),
                    pricing_source=f"OpenAI Official Pricing (ZAR {new_rate:.2f}/USD)"
                ),
                "whisper-tts": AIModelPricing(
                    provider="OpenAI",
                    model_id="whisper-tts",
                    input_usd_per_1m=0.0,
                    output_usd_per_1m=0.0,
                    audio_usd_per_minute=0.006,
                    input_per_1k_tokens_zar=0.0,
                    output_per_1k_tokens_zar=0.0,
                    audio_per_minute_zar=round(0.006 * new_rate, 6),
                    pricing_source=f"OpenAI Official Pricing (ZAR {new_rate:.2f}/USD)"
                )
            }

    def calculate_cost(self, model_id: str, input_tokens: int, output_tokens: int, audio_minutes: float = 0.0, image_requests: int = 0) -> Dict[str, Any]:
        pricing = self.pricing_catalogue.get(model_id, self.pricing_catalogue.get("gpt-4o-mini"))
        if not pricing:
            pricing = self.pricing_catalogue["gpt-4o-mini"]

        cost = (input_tokens / 1000.0) * pricing.input_per_1k_tokens_zar + \
               (output_tokens / 1000.0) * pricing.output_per_1k_tokens_zar + \
               (audio_minutes * pricing.audio_per_minute_zar) + \
               (image_requests * pricing.image_per_request_zar)

        return {
            "cost_zar": round(cost, 6),
            "pricing_source": pricing.pricing_source,
            "provider": pricing.provider
        }

    def reserve_budget(
        self,
        learner_id: str,
        model_id: str,
        estimated_input_tokens: int = 200,
        estimated_max_output_tokens: int = 150,
        tier: str = "plus"
    ) -> Dict[str, Any]:
        """
        ATOMIC UPFRONT BUDGET RESERVATION:
        Prevents concurrency race conditions by pre-reserving estimated ZAR cost prior to issuing LLM API call.
        """
        with self.lock:
            calc = self.calculate_cost(model_id, estimated_input_tokens, estimated_max_output_tokens)
            estimated_cost = calc["cost_zar"]

            # Calculate current spend + active reservations for learner
            learner_settled_spend = sum(r.calculated_cost_zar for r in self.ledger if r.learner_id == learner_id and r.success)
            active_res_ids = self.learner_reservations.get(learner_id, [])
            learner_pending_spend = sum(self.pending_reservations.get(res_id, 0.0) for res_id in active_res_ids)

            total_projected_spend = learner_settled_spend + learner_pending_spend + estimated_cost
            policy = AI_BUDGET_POLICIES.get(tier.lower(), AI_BUDGET_POLICIES["plus"])

            if total_projected_spend > policy.hard_limit_100:
                return {
                    "allowed": False,
                    "reservation_id": None,
                    "budget_status": "EXCEEDED_100",
                    "reason": f"AI Budget Cap Exceeded (100% hard limit reached: R{learner_settled_spend:.2f} settled + R{learner_pending_spend:.2f} reserved + R{estimated_cost:.4f} requested > R{policy.hard_limit_100:.2f} cap)."
                }

            reservation_id = f"res_{int(time.time() * 1000)}_{len(self.pending_reservations) + 1}"
            self.pending_reservations[reservation_id] = estimated_cost
            if learner_id not in self.learner_reservations:
                self.learner_reservations[learner_id] = []
            self.learner_reservations[learner_id].append(reservation_id)

            budget_status = "NORMAL"
            if total_projected_spend >= policy.warning_threshold_85:
                budget_status = "WARNING_85"
            elif total_projected_spend >= policy.warning_threshold_70:
                budget_status = "WARNING_70"

            return {
                "allowed": True,
                "reservation_id": reservation_id,
                "estimated_cost_zar": estimated_cost,
                "budget_status": budget_status,
                "reason": "Budget reserved successfully."
            }

    def reconcile_reservation(
        self,
        reservation_id: Optional[str],
        request_id: str,
        idempotency_key: Optional[str],
        service_name: str,
        learner_id: str,
        model_id: str,
        input_tokens: int,
        output_tokens: int,
        success: bool = True,
        is_retry: bool = False,
        tier: str = "plus"
    ) -> Dict[str, Any]:
        """
        POST-RESPONSE RECONCILIATION:
        Replaces pending reservation with actual recorded token expenditure.
        """
        with self.lock:
            # Clear pending reservation if present
            if reservation_id and reservation_id in self.pending_reservations:
                del self.pending_reservations[reservation_id]
                if learner_id in self.learner_reservations:
                    if reservation_id in self.learner_reservations[learner_id]:
                        self.learner_reservations[learner_id].remove(reservation_id)

            calc = self.calculate_cost(model_id, input_tokens, output_tokens)
            record = AIUsageRecord(
                request_id=request_id,
                idempotency_key=idempotency_key,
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
                success=success,
                is_retry=is_retry
            )

            self.ledger.append(record)

            # Recalculate settled spend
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

    def check_idempotency(self, idempotency_key: Optional[str]) -> Optional[Dict[str, Any]]:
        """
        CLIENT IDEMPOTENCY CHECK:
        Returns cached response if same idempotency key was submitted previously.
        """
        if not idempotency_key:
            return None
        with self.lock:
            return self.idempotency_cache.get(idempotency_key)

    def cache_idempotent_response(self, idempotency_key: Optional[str], response: Dict[str, Any]) -> None:
        if not idempotency_key:
            return
        with self.lock:
            self.idempotency_cache[idempotency_key] = response

    def record_usage(
        self,
        request_id: str,
        service_name: str,
        learner_id: str,
        model_id: str,
        input_tokens: int,
        output_tokens: int,
        success: bool = True,
        tier: str = "plus",
        idempotency_key: Optional[str] = None
    ) -> Dict[str, Any]:
        return self.reconcile_reservation(
            reservation_id=None,
            request_id=request_id,
            idempotency_key=idempotency_key,
            service_name=service_name,
            learner_id=learner_id,
            model_id=model_id,
            input_tokens=input_tokens,
            output_tokens=output_tokens,
            success=success,
            tier=tier
        )

    def get_learner_total_cost(self, learner_id: str) -> float:
        with self.lock:
            return sum(r.calculated_cost_zar for r in self.ledger if r.learner_id == learner_id and r.success)

    def get_ledger_records(self) -> List[Dict[str, Any]]:
        with self.lock:
            return [r.model_dump() for r in self.ledger]

cost_ledger = AICostLedger()
