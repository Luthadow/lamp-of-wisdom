from fastapi import FastAPI
from config import settings
from routers.ai_router import router as ai_router

app = FastAPI(
    title="Lamp of Wisdom™ Python FastAPI AI Orchestration Microservice",
    version="1.0.0",
    description="Specialist AI Processing Microservice providing OpenAI LLM Orchestration, SymPy Verification, and AI Cost Governance."
)

app.include_router(ai_router)

@app.get("/api/v1/health")
def health_check():
    return {
        "status": "OPERATIONAL",
        "service": "Python FastAPI AI Orchestration",
        "version": "1.0.0",
        "openai_configured": settings.is_valid(),
        "openai_key_redacted": settings.get_redacted_key()
    }

if __name__ == "__main__":
    import uvicorn
    uvicorn.run("main:app", host="0.0.0.0", port=8000, reload=True)
