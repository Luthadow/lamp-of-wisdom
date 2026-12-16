from typing import Optional
from fastapi import APIRouter, HTTPException, status
from pydantic import BaseModel, Field
from config import settings
from services.openai_service import openai_service
from services.cost_ledger import cost_ledger

router = APIRouter(prefix="/api/v1/ai", tags=["AI Orchestration & OpenAI Gateway"])

class CompletionRequest(BaseModel):
    prompt: str = Field(..., min_length=1, max_length=2000, example="Explain how quadratic equations work in Grade 11 CAPS math.")
    learner_id: str = Field(default="learner_dev_01", example="learner_001")
    service_name: str = Field(default="AI_TUTOR", example="AI_TUTOR")
    max_tokens: int = Field(default=100, ge=10, le=1000)
    model: Optional[str] = Field(default=None, example="gpt-4o-mini")
    idempotency_key: Optional[str] = Field(default=None, example="idemp_req_99812")

@router.get("/config")
def get_ai_config():
    """Returns sanitized configuration summary (No raw API key exposed)."""
    return settings.get_sanitized_summary()

@router.post("/completion")
async def generate_completion(req: CompletionRequest):
    """Executes controlled OpenAI completion with ZAR cost ledger tracking, idempotency, and budget safeguards."""
    # 1. Client Idempotency Cache Check
    cached = cost_ledger.check_idempotency(req.idempotency_key)
    if cached:
        response_copy = dict(cached)
        response_copy["is_duplicate"] = True
        return response_copy

    # 2. Atomic Upfront Budget Reservation
    target_model = req.model or settings.openai_model_default
    reservation = cost_ledger.reserve_budget(
        learner_id=req.learner_id,
        model_id=target_model,
        estimated_input_tokens=len(req.prompt.split()) * 2,
        estimated_max_output_tokens=req.max_tokens,
        tier="plus"
    )

    if not reservation["allowed"]:
        raise HTTPException(
            status_code=status.HTTP_429_TOO_MANY_REQUESTS,
            detail=reservation["reason"]
        )

    # 3. LLM API Execution & Post-Response Reconciliation
    res = await openai_service.generate_controlled_completion(
        prompt=req.prompt,
        learner_id=req.learner_id,
        service_name=req.service_name,
        max_tokens=req.max_tokens,
        model=req.model,
        reservation_id=reservation["reservation_id"],
        idempotency_key=req.idempotency_key
    )

    if not res.get("success"):
        raise HTTPException(
            status_code=status.HTTP_400_BAD_REQUEST if res.get("error_type") == "AuthenticationError" else status.HTTP_500_INTERNAL_SERVER_ERROR,
            detail=res.get("message")
        )

    # Cache response for idempotency
    cost_ledger.cache_idempotent_response(req.idempotency_key, req.learner_id, res)
    return res

@router.get("/usage")
def get_usage_ledger():
    """Queries recorded AI usage ledger."""
    return {
        "total_records": len(cost_ledger.ledger),
        "records": cost_ledger.get_ledger_records()
    }
