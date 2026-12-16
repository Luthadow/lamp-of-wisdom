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

@router.get("/config")
def get_ai_config():
    """Returns sanitized configuration summary (No raw API key exposed)."""
    return settings.get_sanitized_summary()

@router.post("/completion")
async def generate_completion(req: CompletionRequest):
    """Executes controlled OpenAI completion with ZAR cost ledger tracking and budget safeguards."""
    # Check if learner has exceeded budget limit (100%)
    learner_spend = cost_ledger.get_learner_total_cost(req.learner_id)
    if learner_spend >= 25.00:  # Hard budget limit for Plus tier
        raise HTTPException(
            status_code=status.HTTP_429_TOO_MANY_REQUESTS,
            detail="AI Budget Cap Exceeded (100% hard limit reached). Request blocked by AI Cost Governance policy."
        )

    res = await openai_service.generate_controlled_completion(
        prompt=req.prompt,
        learner_id=req.learner_id,
        service_name=req.service_name,
        max_tokens=req.max_tokens,
        model=req.model
    )

    if not res.get("success"):
        raise HTTPException(
            status_code=status.HTTP_400_BAD_REQUEST if res.get("error_type") == "AuthenticationError" else status.HTTP_500_INTERNAL_SERVER_ERROR,
            detail=res.get("message")
        )

    return res

@router.get("/usage")
def get_usage_ledger():
    """Queries recorded AI usage ledger."""
    return {
        "total_records": len(cost_ledger.ledger),
        "records": cost_ledger.get_ledger_records()
    }
