from fastapi import APIRouter, HTTPException, Depends
from pydantic import BaseModel, Field
from typing import Optional, List, Dict, Any
from db.database import db_manager

router = APIRouter(prefix="/api/v1", tags=["Four-Dashboard Ecosystem"])

class LearnerRegisterRequest(BaseModel):
    user_id: str
    full_name: str
    grade: str
    school_id: Optional[str] = None

class TeacherRegisterRequest(BaseModel):
    user_id: str
    full_name: str
    highest_qualification: str
    school_id: Optional[str] = None

class ParentLinkRequest(BaseModel):
    parent_id: str
    learner_code: str

@router.post("/learners/register")
def register_learner(req: LearnerRegisterRequest):
    try:
        res = db_manager.register_learner(req.user_id, req.full_name, req.grade, req.school_id)
        return {"success": True, "data": res}
    except Exception as e:
        raise HTTPException(status_code=400, detail=str(e))

@router.post("/teachers/register")
def register_teacher(req: TeacherRegisterRequest):
    try:
        res = db_manager.register_teacher(req.user_id, req.full_name, req.highest_qualification, req.school_id)
        return {"success": True, "data": res}
    except Exception as e:
        raise HTTPException(status_code=400, detail=str(e))

@router.post("/parents/link-learner")
def link_learner_to_parent(req: ParentLinkRequest):
    try:
        res = db_manager.link_parent_to_learner(req.parent_id, req.learner_code)
        return {"success": True, "data": res}
    except Exception as e:
        raise HTTPException(status_code=400, detail=str(e))

@router.get("/parents/{parent_id}/children")
def get_parent_children(parent_id: str):
    conn = db_manager.get_connection()
    try:
        cursor = conn.cursor()
        cursor.execute("""
            SELECT l.learner_id, l.full_name, l.grade, l.learner_code, l.created_stubs AS created_at
            FROM parent_learner_relationships r
            JOIN learner_profiles l ON r.learner_id = l.learner_id
            WHERE r.parent_id = ? AND r.status = 'ACTIVE'
        """, (parent_id,))
        rows = cursor.fetchall()
        return {"success": True, "children": [dict(r) for r in rows]}
    except Exception as e:
        # Fallback if created_stubs column alias differs
        cursor.execute("""
            SELECT l.learner_id, l.full_name, l.grade, l.learner_code, l.created_at
            FROM parent_learner_relationships r
            JOIN learner_profiles l ON r.learner_id = l.learner_id
            WHERE r.parent_id = ? AND r.status = 'ACTIVE'
        """, (parent_id,))
        rows = cursor.fetchall()
        return {"success": True, "children": [dict(r) for r in rows]}
    finally:
        conn.close()
