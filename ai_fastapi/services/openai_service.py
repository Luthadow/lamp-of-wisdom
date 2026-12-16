import uuid
import time
from typing import Dict, Any, Optional
from openai import AsyncOpenAI, OpenAIError, AuthenticationError, RateLimitError, APIConnectionError, APITimeoutError
from config import settings
from services.cost_ledger import cost_ledger

class OpenAIService:
    def __init__(self):
        self._client: Optional[AsyncOpenAI] = None

    def get_client(self) -> AsyncOpenAI:
        if not settings.openai_api_key:
            raise ValueError("Missing OpenAI API Key: OPENAI_API_KEY is required in environment configuration.")

        if self._client is None:
            self._client = AsyncOpenAI(
                api_key=settings.openai_api_key,
                organization=settings.openai_org_id if settings.openai_org_id else None,
                timeout=settings.openai_timeout_seconds,
                max_retries=settings.openai_max_retries
            )
        return self._client

    async def generate_controlled_completion(
        self,
        prompt: str,
        learner_id: str = "learner_dev_01",
        service_name: str = "AI_TUTOR",
        max_tokens: int = 100,
        model: Optional[str] = None,
        reservation_id: Optional[str] = None,
        idempotency_key: Optional[str] = None
    ) -> Dict[str, Any]:

        target_model = model or settings.openai_model_default
        request_id = f"req_ai_{uuid.uuid4().hex[:8]}"

        try:
            client = self.get_client()

            # Call OpenAI API with timeout & retry handling
            response = await client.chat.completions.create(
                model=target_model,
                messages=[
                    {"role": "system", "content": "You are Professor Sarah, an encouraging, patient educational AI tutor for South African learners. Keep answers concise."},
                    {"role": "user", "content": prompt}
                ],
                max_completion_tokens=max_tokens
            )

            # Extract response text and usage metadata
            generated_text = response.choices[0].message.content.strip() if response.choices else ""
            usage = response.usage
            prompt_tokens = usage.prompt_tokens if usage else 15
            completion_tokens = usage.completion_tokens if usage else 25
            total_tokens = usage.total_tokens if usage else (prompt_tokens + completion_tokens)
            model_used = response.model or target_model
            resp_id = response.id or request_id

            # Reconcile budget reservation and record usage into ZAR ledger
            ledger_entry = cost_ledger.reconcile_reservation(
                reservation_id=reservation_id,
                request_id=resp_id,
                idempotency_key=idempotency_key,
                service_name=service_name,
                learner_id=learner_id,
                model_id=model_used,
                input_tokens=prompt_tokens,
                output_tokens=completion_tokens,
                success=True
            )

            return {
                "success": True,
                "generated_text": generated_text,
                "input_tokens": prompt_tokens,
                "output_tokens": completion_tokens,
                "total_tokens": total_tokens,
                "model_used": model_used,
                "cost_zar": ledger_entry["record"]["calculated_cost_zar"],
                "currency": "ZAR",
                "pricing_source": ledger_entry["record"]["pricing_source"],
                "timestamp": ledger_entry["record"]["timestamp"],
                "request_id": resp_id,
                "budget_status": ledger_entry["budget_status"]
            }

        except AuthenticationError as e:
            cost_ledger.reconcile_reservation(reservation_id, request_id, idempotency_key, service_name, learner_id, target_model, 0, 0, success=False)
            return {
                "success": False,
                "error_type": "AuthenticationError",
                "message": "OpenAI Authentication Failed: Invalid or missing API key.",
                "request_id": request_id
            }
        except RateLimitError as e:
            cost_ledger.reconcile_reservation(reservation_id, request_id, idempotency_key, service_name, learner_id, target_model, 0, 0, success=False)
            return {
                "success": False,
                "error_type": "RateLimitError",
                "message": "OpenAI Rate Limit or Quota Exceeded.",
                "request_id": request_id
            }
        except (APITimeoutError, APIConnectionError) as e:
            cost_ledger.reconcile_reservation(reservation_id, request_id, idempotency_key, service_name, learner_id, target_model, 0, 0, success=False)
            return {
                "success": False,
                "error_type": "ConnectionError",
                "message": "OpenAI API Connection or Timeout Failure.",
                "request_id": request_id
            }
        except OpenAIError as e:
            is_auth = "auth" in str(e).lower() or "401" in str(e) or "invalid" in str(e).lower()
            cost_ledger.reconcile_reservation(reservation_id, request_id, idempotency_key, service_name, learner_id, target_model, 0, 0, success=False)
            return {
                "success": False,
                "error_type": "AuthenticationError" if is_auth else "OpenAIError",
                "message": f"OpenAI API Operation Error: {str(e)}",
                "request_id": request_id
            }
        except Exception as e:
            cost_ledger.reconcile_reservation(reservation_id, request_id, idempotency_key, service_name, learner_id, target_model, 0, 0, success=False)
            return {
                "success": False,
                "error_type": "OpenAIError",
                "message": f"Unexpected Error: {str(e)}",
                "request_id": request_id
            }

openai_service = OpenAIService()
