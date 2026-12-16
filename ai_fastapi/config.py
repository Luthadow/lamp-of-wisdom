import os
from typing import Dict, Any
from dotenv import load_dotenv

# Load local .env file if present
load_dotenv()

class Settings:
    def __init__(self):
        self.openai_api_key: str = os.getenv("OPENAI_API_KEY", "").strip()
        self.openai_org_id: str = os.getenv("OPENAI_ORGANIZATION_ID", "").strip()
        self.openai_model_default: str = os.getenv("OPENAI_MODEL_DEFAULT", "gpt-4o-mini").strip()
        self.openai_timeout_seconds: float = float(os.getenv("OPENAI_TIMEOUT_SECONDS", "30.0"))
        self.openai_max_retries: int = int(os.getenv("OPENAI_MAX_RETRIES", "3"))

    def is_valid(self) -> bool:
        return bool(self.openai_api_key and not self.openai_api_key.startswith("sk-proj-placeholder"))

    def get_redacted_key(self) -> str:
        key = self.openai_api_key
        if not key:
            return "[EMPTY]"
        if len(key) <= 8:
            return "***REDACTED***"
        prefix = key[:7]
        suffix = key[-4:]
        return f"{prefix}****{suffix}"

    def get_sanitized_summary(self) -> Dict[str, Any]:
        return {
            "openai_api_key_redacted": self.get_redacted_key(),
            "openai_model_default": self.openai_model_default,
            "openai_timeout_seconds": self.openai_timeout_seconds,
            "openai_max_retries": self.openai_max_retries,
            "is_valid": self.is_valid(),
            "environment": os.getenv("ENVIRONMENT", "development")
        }

settings = Settings()
