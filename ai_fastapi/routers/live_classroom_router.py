from fastapi import APIRouter, HTTPException
from pydantic import BaseModel
from typing import Optional, List, Dict, Any
from db.database import db_manager
import time
import uuid
import json

router = APIRouter(prefix="/api/v1/live", tags=["Live Tutoring Ecosystem"])

class StartSessionRequest(BaseModel):
    session_id: str
    title: str
    subject: str
    tutor_id: str
    tutor_name: str

class AdmitParticipantRequest(BaseModel):
    session_id: str
    user_id: str
    user_name: str
    role: str # 'tutor' | 'moderator' | 'learner'

class EndSessionRequest(BaseModel):
    session_id: str
    tutor_id: str
    tutor_rating: float = 4.85
    verified_reviews: int = 25

class WhiteboardStrokeRequest(BaseModel):
    session_id: str
    page_id: int
    tool: str
    color: str
    size: float
    points: List[Dict[str, float]]
    author_id: str

@router.post("/sessions/start")
def start_live_session(req: StartSessionRequest):
    conn = db_manager.get_connection()
    try:
        conn.execute("BEGIN IMMEDIATE")
        cursor = conn.cursor()
        now_str = time.strftime("%Y-%m-%dT%H:%M:%SZ", time.gmtime())
        room_name = f"nkanyezi_room_{req.session_id}"

        cursor.execute("""
            INSERT OR REPLACE INTO live_sessions (session_id, title, subject, tutor_id, tutor_name, status, max_capacity, room_name, started_at, created_at)
            VALUES (?, ?, ?, ?, ?, 'live', 400, ?, ?, ?)
        """, (req.session_id, req.title, req.subject, req.tutor_id, req.tutor_name, room_name, now_str, now_str))

        conn.commit()
        return {
            "success": True,
            "session": {
                "session_id": req.session_id,
                "title": req.title,
                "subject": req.subject,
                "tutor_id": req.tutor_id,
                "tutor_name": req.tutor_name,
                "status": "live",
                "max_capacity": 400,
                "room_name": room_name,
                "started_at": now_str
            }
        }
    except Exception as e:
        conn.rollback()
        raise HTTPException(status_code=400, detail=str(e))
    finally:
        conn.close()

@router.post("/sessions/admit")
def admit_participant(req: AdmitParticipantRequest):
    conn = db_manager.get_connection()
    try:
        conn.execute("BEGIN IMMEDIATE")
        cursor = conn.cursor()

        # Check session status
        cursor.execute("SELECT status, max_capacity, room_name FROM live_sessions WHERE session_id = ?", (req.session_id,))
        session = cursor.fetchone()
        if not session or session["status"] != "live":
            raise HTTPException(status_code=400, detail="Live classroom session is not active.")

        # Enforce 400 learner concurrency limit atomically
        if req.role == "learner":
            cursor.execute("SELECT COUNT(*) FROM live_participants WHERE session_id = ? AND role = 'learner'", (req.session_id,))
            learner_count = cursor.fetchone()[0]
            if learner_count >= session["max_capacity"]:
                raise HTTPException(status_code=400, detail="Classroom capacity of 400 learners has been reached.")

        participant_id = f"part_{uuid.uuid4().hex[:10]}"
        now_str = time.strftime("%Y-%m-%dT%H:%M:%SZ", time.gmtime())
        can_pub = 1 if req.role in ["tutor", "moderator"] else 0

        cursor.execute("""
            INSERT INTO live_participants (participant_id, session_id, user_id, user_name, role, can_publish_audio, can_publish_video, hand_raised, joined_at)
            VALUES (?, ?, ?, ?, ?, ?, ?, 0, ?)
        """, (participant_id, req.session_id, req.user_id, req.user_name, req.role, can_pub, can_pub, now_str))

        conn.commit()

        # Mock generated secure JWT token for LiveKit SFU
        token = f"lk_jwt_sig_{uuid.uuid4().hex}_{req.role}"

        return {
            "success": True,
            "token": token,
            "wsUrl": "ws://localhost:7880",
            "roomName": session["room_name"]
        }
    except HTTPException as he:
        conn.rollback()
        raise he
    except Exception as e:
        conn.rollback()
        raise HTTPException(status_code=400, detail=str(e))
    finally:
        conn.close()

@router.post("/sessions/end")
def end_live_session(req: EndSessionRequest):
    conn = db_manager.get_connection()
    try:
        conn.execute("BEGIN IMMEDIATE")
        cursor = conn.cursor()
        now_str = time.strftime("%Y-%m-%dT%H:%M:%SZ", time.gmtime())

        cursor.execute("""
            UPDATE live_sessions SET status = 'completed', ended_at = ? WHERE session_id = ?
        """, (now_str, req.session_id))

        # Calculate tutor compensation (Elite R8 per attendee for demo)
        cursor.execute("SELECT COUNT(DISTINCT user_id) FROM live_participants WHERE session_id = ? AND role = 'learner'", (req.session_id,))
        attendee_count = cursor.fetchone()[0] or 1
        rate = 8.00
        gross = attendee_count * rate

        entry_id = f"comp_{uuid.uuid4().hex[:10]}"
        cursor.execute("""
            INSERT INTO tutor_compensation_ledger (entry_id, tutor_id, session_id, rating, verified_reviews, eligible_attendees, rate_zar, gross_earnings_zar, timestamp)
            VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?)
        """, (entry_id, req.tutor_id, req.session_id, req.tutor_rating, req.verified_reviews, attendee_count, rate, gross, now_str))

        conn.commit()
        return {
            "success": True,
            "status": "completed",
            "eligible_attendees": attendee_count,
            "gross_earnings_zar": gross
        }
    except Exception as e:
        conn.rollback()
        raise HTTPException(status_code=400, detail=str(e))
    finally:
        conn.close()

@router.post("/whiteboard/stroke")
def add_whiteboard_stroke(req: WhiteboardStrokeRequest):
    conn = db_manager.get_connection()
    try:
        conn.execute("BEGIN IMMEDIATE")
        cursor = conn.cursor()
        op_id = f"op_{uuid.uuid4().hex[:10]}"
        now_str = time.strftime("%Y-%m-%dT%H:%M:%SZ", time.gmtime())
        points_str = json.dumps(req.points)

        cursor.execute("""
            INSERT INTO whiteboard_operations (op_id, session_id, page_id, tool, color, size, points_json, author_id, timestamp)
            VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?)
        """, (op_id, req.session_id, req.page_id, req.tool, req.color, req.size, points_str, req.author_id, now_str))

        conn.commit()
        return {"success": True, "op_id": op_id}
    except Exception as e:
        conn.rollback()
        raise HTTPException(status_code=400, detail=str(e))
    finally:
        conn.close()
