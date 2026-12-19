from fastapi import FastAPI
from config import settings
from routers.ai_router import router as ai_router
from routers.four_dashboard_router import router as four_dashboard_router
from routers.live_classroom_router import router as live_classroom_router
from routers.book_linked_tutoring_router import router as book_linked_tutoring_router

app = FastAPI(
    title="Lamp of Wisdom™ Python FastAPI AI & Intelligent Book-Linked Tutoring Microservice",
    version="1.0.0",
    description="Specialist Educational Microservice providing Book-Linked Tutoring, AI Lesson Intelligence, PDF Generation, and Live Classroom Orchestration."
)

app.include_router(ai_router)
app.include_router(four_dashboard_router)
app.include_router(live_classroom_router)
app.include_router(book_linked_tutoring_router)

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
