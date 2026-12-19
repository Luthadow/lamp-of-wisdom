import os
import sqlite3
import time
import json
import threading
import secrets
import uuid
from typing import Dict, Any, List, Optional

# Database path for local persistent storage / PostgreSQL fallback
DB_PATH = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "..", "lamp_wisdom_ai_accounting.db"))

class AIDatabaseManager:
    def __init__(self, db_path: str = DB_PATH):
        self.db_path = db_path
        self._lock = threading.Lock()
        self.init_db()

    def get_connection(self) -> sqlite3.Connection:
        conn = sqlite3.connect(self.db_path, timeout=30.0)
        conn.row_factory = sqlite3.Row
        return conn

    def init_db(self) -> None:
        with self._lock:
            conn = self.get_connection()
            cursor = conn.cursor()

            # 1. AI Usage Ledger (Immutable Historical Transactions)
            cursor.execute("""
            CREATE TABLE IF NOT EXISTS ai_usage_records (
                request_id TEXT PRIMARY KEY,
                idempotency_key TEXT,
                service_name TEXT NOT NULL,
                learner_id TEXT NOT NULL,
                provider TEXT NOT NULL,
                model_id TEXT NOT NULL,
                input_tokens INTEGER NOT NULL,
                output_tokens INTEGER NOT NULL,
                calculated_cost_zar REAL NOT NULL,
                currency TEXT DEFAULT 'ZAR',
                pricing_source TEXT NOT NULL,
                timestamp TEXT NOT NULL,
                success INTEGER NOT NULL,
                is_retry INTEGER DEFAULT 0,
                execution_state TEXT NOT NULL
            );
            """)

            # 2. AI Budget Reservations (Durable & Transactional)
            cursor.execute("""
            CREATE TABLE IF NOT EXISTS ai_budget_reservations (
                reservation_id TEXT PRIMARY KEY,
                learner_id TEXT NOT NULL,
                model_id TEXT NOT NULL,
                estimated_cost_zar REAL NOT NULL,
                tier TEXT NOT NULL,
                status TEXT NOT NULL,
                created_at TEXT NOT NULL,
                updated_at TEXT NOT NULL
            );
            """)

            # 3. AI Idempotency Records (Cross-Process & Durable Cache)
            cursor.execute("""
            CREATE TABLE IF NOT EXISTS ai_idempotency_records (
                idempotency_key TEXT PRIMARY KEY,
                learner_id TEXT NOT NULL,
                request_payload_hash TEXT NOT NULL,
                response_body_json TEXT NOT NULL,
                status TEXT NOT NULL,
                created_at TEXT NOT NULL,
                expires_at TEXT NOT NULL
            );
            """)

            # 4. AI Reconciliation Exceptions (Uncertain Outcomes & Network Timeouts)
            cursor.execute("""
            CREATE TABLE IF NOT EXISTS ai_reconciliation_exceptions (
                exception_id TEXT PRIMARY KEY,
                request_id TEXT NOT NULL,
                learner_id TEXT NOT NULL,
                model_id TEXT NOT NULL,
                error_message TEXT NOT NULL,
                status TEXT NOT NULL,
                created_at TEXT NOT NULL
            );
            """)

            # 5. Schools Table
            cursor.execute("""
            CREATE TABLE IF NOT EXISTS schools (
                school_id TEXT PRIMARY KEY,
                name TEXT NOT NULL,
                principal_id TEXT,
                created_at TEXT NOT NULL
            );
            """)

            # 6. Learner Profiles & Automatic Code Generation (`LW-LRN-XXXXXXXXXXXX`)
            cursor.execute("""
            CREATE TABLE IF NOT EXISTS learner_profiles (
                learner_id TEXT PRIMARY KEY,
                user_id TEXT NOT NULL,
                full_name TEXT NOT NULL,
                grade TEXT NOT NULL,
                school_id TEXT,
                learner_code TEXT UNIQUE NOT NULL,
                created_at TEXT NOT NULL
            );
            """)

            # 7. Teacher Profiles & Automatic Code Generation (`LW-TCH-XXXXXXXXXXXX`)
            cursor.execute("""
            CREATE TABLE IF NOT EXISTS teacher_profiles (
                teacher_id TEXT PRIMARY KEY,
                user_id TEXT NOT NULL,
                full_name TEXT NOT NULL,
                highest_qualification TEXT,
                school_id TEXT,
                teacher_code TEXT UNIQUE NOT NULL,
                verification_status TEXT DEFAULT 'PENDING_VERIFICATION',
                created_at TEXT NOT NULL
            );
            """)

            # 8. Parent Profiles
            cursor.execute("""
            CREATE TABLE IF NOT EXISTS parent_profiles (
                parent_id TEXT PRIMARY KEY,
                user_id TEXT NOT NULL,
                full_name TEXT NOT NULL,
                created_at TEXT NOT NULL
            );
            """)

            # 9. Principal Profiles
            cursor.execute("""
            CREATE TABLE IF NOT EXISTS principal_profiles (
                principal_id TEXT PRIMARY KEY,
                user_id TEXT NOT NULL,
                full_name TEXT NOT NULL,
                school_id TEXT NOT NULL,
                created_at TEXT NOT NULL
            );
            """)

            # 10. Parent-Learner Relationships
            cursor.execute("""
            CREATE TABLE IF NOT EXISTS parent_learner_relationships (
                relationship_id TEXT PRIMARY KEY,
                parent_id TEXT NOT NULL,
                learner_id TEXT NOT NULL,
                status TEXT DEFAULT 'ACTIVE',
                created_at TEXT NOT NULL
            );
            """)

            # 11. School-Teacher Relationships
            cursor.execute("""
            CREATE TABLE IF NOT EXISTS school_teacher_relationships (
                relationship_id TEXT PRIMARY KEY,
                school_id TEXT NOT NULL,
                teacher_id TEXT NOT NULL,
                status TEXT DEFAULT 'ACTIVE',
                created_at TEXT NOT NULL
            );
            """)

            # 12. School-Learner Enrolments
            cursor.execute("""
            CREATE TABLE IF NOT EXISTS school_learner_enrolments (
                enrolment_id TEXT PRIMARY KEY,
                school_id TEXT NOT NULL,
                learner_id TEXT NOT NULL,
                grade TEXT NOT NULL,
                class_name TEXT,
                status TEXT DEFAULT 'ACTIVE',
                created_at TEXT NOT NULL
            );
            """)

            # 13. Classes & Memberships
            cursor.execute("""
            CREATE TABLE IF NOT EXISTS classes (
                class_id TEXT PRIMARY KEY,
                school_id TEXT NOT NULL,
                teacher_id TEXT NOT NULL,
                subject TEXT NOT NULL,
                grade TEXT NOT NULL,
                class_name TEXT NOT NULL,
                created_at TEXT NOT NULL
            );
            """)

            cursor.execute("""
            CREATE TABLE IF NOT EXISTS class_memberships (
                membership_id TEXT PRIMARY KEY,
                class_id TEXT NOT NULL,
                learner_id TEXT NOT NULL,
                created_at TEXT NOT NULL
            );
            """)

            # 14. Audit Logs
            cursor.execute("""
            CREATE TABLE IF NOT EXISTS audit_logs (
                log_id TEXT PRIMARY KEY,
                actor_id TEXT NOT NULL,
                action TEXT NOT NULL,
                target_type TEXT NOT NULL,
                target_id TEXT NOT NULL,
                timestamp TEXT NOT NULL,
                details TEXT
            );
            """)

            # 15. Live Tutoring Sessions (400 Capacity Limit)
            cursor.execute("""
            CREATE TABLE IF NOT EXISTS live_sessions (
                session_id TEXT PRIMARY KEY,
                title TEXT NOT NULL,
                subject TEXT NOT NULL,
                tutor_id TEXT NOT NULL,
                tutor_name TEXT NOT NULL,
                status TEXT DEFAULT 'scheduled',
                max_capacity INTEGER DEFAULT 400,
                room_name TEXT NOT NULL,
                started_at TEXT,
                ended_at TEXT,
                created_at TEXT NOT NULL
            );
            """)

            # 16. Live Participants
            cursor.execute("""
            CREATE TABLE IF NOT EXISTS live_participants (
                participant_id TEXT PRIMARY KEY,
                session_id TEXT NOT NULL,
                user_id TEXT NOT NULL,
                user_name TEXT NOT NULL,
                role TEXT NOT NULL,
                can_publish_audio INTEGER DEFAULT 0,
                can_publish_video INTEGER DEFAULT 0,
                hand_raised INTEGER DEFAULT 0,
                joined_at TEXT NOT NULL
            );
            """)

            # 17. Admission Reservations (Atomic Capacity Control)
            cursor.execute("""
            CREATE TABLE IF NOT EXISTS admission_reservations (
                reservation_id TEXT PRIMARY KEY,
                session_id TEXT NOT NULL,
                user_id TEXT NOT NULL,
                status TEXT DEFAULT 'ACTIVE',
                expires_at TEXT NOT NULL,
                created_at TEXT NOT NULL
            );
            """)

            # 18. Attendance Records
            cursor.execute("""
            CREATE TABLE IF NOT EXISTS attendance_records (
                attendance_id TEXT PRIMARY KEY,
                session_id TEXT NOT NULL,
                learner_id TEXT NOT NULL,
                join_timestamp TEXT NOT NULL,
                disconnect_timestamp TEXT,
                cumulative_minutes REAL DEFAULT 0.0,
                eligible INTEGER DEFAULT 0,
                created_at TEXT NOT NULL
            );
            """)

            # 19. Whiteboard Operations
            cursor.execute("""
            CREATE TABLE IF NOT EXISTS whiteboard_operations (
                op_id TEXT PRIMARY KEY,
                session_id TEXT NOT NULL,
                page_id INTEGER NOT NULL,
                tool TEXT NOT NULL,
                color TEXT NOT NULL,
                size REAL NOT NULL,
                points_json TEXT NOT NULL,
                author_id TEXT NOT NULL,
                timestamp TEXT NOT NULL
            );
            """)

            # 20. Tutor Compensation Ledger
            cursor.execute("""
            CREATE TABLE IF NOT EXISTS tutor_compensation_ledger (
                entry_id TEXT PRIMARY KEY,
                tutor_id TEXT NOT NULL,
                session_id TEXT NOT NULL,
                rating REAL NOT NULL,
                verified_reviews INTEGER NOT NULL,
                eligible_attendees INTEGER NOT NULL,
                rate_zar REAL NOT NULL,
                gross_earnings_zar REAL NOT NULL,
                timestamp TEXT NOT NULL
            );
            """)

            # 21. Book Assistance Requests (Intelligent Book-Linked Tutoring)
            cursor.execute("""
            CREATE TABLE IF NOT EXISTS book_assistance_requests (
                request_id TEXT PRIMARY KEY,
                session_id TEXT NOT NULL,
                learner_id TEXT NOT NULL,
                tutor_id TEXT NOT NULL,
                book_id TEXT NOT NULL,
                edition_id TEXT,
                chapter_reference TEXT,
                page_reference TEXT,
                selection_payload TEXT,
                learner_question TEXT NOT NULL,
                status TEXT DEFAULT 'SUBMITTED',
                created_at TEXT NOT NULL
            );
            """)

            # 22. Book Assistance Responses
            cursor.execute("""
            CREATE TABLE IF NOT EXISTS book_assistance_responses (
                response_id TEXT PRIMARY KEY,
                request_id TEXT NOT NULL,
                tutor_id TEXT NOT NULL,
                response_content TEXT NOT NULL,
                status TEXT DEFAULT 'ANSWERED',
                created_at TEXT NOT NULL
            );
            """)

            # 23. Lesson Notes (AI Lesson Intelligence)
            cursor.execute("""
            CREATE TABLE IF NOT EXISTS lesson_notes (
                notes_id TEXT PRIMARY KEY,
                session_id TEXT NOT NULL,
                title TEXT NOT NULL,
                subject TEXT NOT NULL,
                grade TEXT NOT NULL,
                topic TEXT NOT NULL,
                structured_content TEXT NOT NULL,
                approval_status TEXT DEFAULT 'PENDING_REVIEW',
                created_at TEXT NOT NULL
            );
            """)

            # 24. Lesson Attendance Eligibility
            cursor.execute("""
            CREATE TABLE IF NOT EXISTS lesson_attendance_eligibility (
                eligibility_id TEXT PRIMARY KEY,
                session_id TEXT NOT NULL,
                learner_id TEXT NOT NULL,
                cumulative_minutes REAL DEFAULT 0.0,
                eligible INTEGER DEFAULT 0,
                created_at TEXT NOT NULL
            );
            """)

            # 25. Lesson PDF Documents
            cursor.execute("""
            CREATE TABLE IF NOT EXISTS lesson_pdf_documents (
                document_id TEXT PRIMARY KEY,
                notes_id TEXT NOT NULL,
                session_id TEXT NOT NULL,
                storage_key TEXT NOT NULL,
                checksum TEXT NOT NULL,
                file_size INTEGER NOT NULL,
                generated_at TEXT NOT NULL
            );
            """)

            # Indexes
            cursor.execute("CREATE INDEX IF NOT EXISTS idx_usage_learner_ts ON ai_usage_records (learner_id, timestamp);")
            cursor.execute("CREATE INDEX IF NOT EXISTS idx_res_learner_status ON ai_budget_reservations (learner_id, status);")
            cursor.execute("CREATE INDEX IF NOT EXISTS idx_learner_code ON learner_profiles (learner_code);")
            cursor.execute("CREATE INDEX IF NOT EXISTS idx_teacher_code ON teacher_profiles (teacher_code);")

            conn.commit()
            conn.close()

    def atomic_reserve_budget(
        self,
        learner_id: str,
        model_id: str,
        estimated_cost_zar: float,
        tier_cap: float = 25.00,
        tier: str = "plus"
    ) -> Dict[str, Any]:
        """
        ATOMIC TRANSACTIONAL BUDGET RESERVATION:
        Uses SQLite/PostgreSQL immediate transaction to calculate settled spend + pending reservations.
        If projected spend exceeds tier hard cap, rolls back atomically across all processes.
        """
        conn = self.get_connection()
        try:
            conn.execute("BEGIN IMMEDIATE")
            cursor = conn.cursor()

            # 1. Sum settled successful spend for learner
            cursor.execute("""
                SELECT COALESCE(SUM(calculated_cost_zar), 0.0) FROM ai_usage_records
                WHERE learner_id = ? AND success = 1
            """, (learner_id,))
            settled_spend = cursor.fetchone()[0]

            # 2. Sum active pending reservations for learner
            cursor.execute("""
                SELECT COALESCE(SUM(estimated_cost_zar), 0.0) FROM ai_budget_reservations
                WHERE learner_id = ? AND status = 'PENDING'
            """, (learner_id,))
            pending_spend = cursor.fetchone()[0]

            total_projected = settled_spend + pending_spend + estimated_cost_zar

            if total_projected > tier_cap:
                conn.rollback()
                return {
                    "allowed": False,
                    "reservation_id": None,
                    "budget_status": "EXCEEDED_100",
                    "reason": f"AI Budget Cap Exceeded (100% hard limit reached: R{settled_spend:.2f} settled + R{pending_spend:.2f} reserved + R{estimated_cost_zar:.4f} requested > R{tier_cap:.2f} cap)."
                }

            reservation_id = f"res_db_{int(time.time() * 1000)}_{os.getpid()}"
            now_str = time.strftime("%Y-%m-%dT%H:%M:%SZ", time.gmtime())

            cursor.execute("""
                INSERT INTO ai_budget_reservations (reservation_id, learner_id, model_id, estimated_cost_zar, tier, status, created_at, updated_at)
                VALUES (?, ?, ?, ?, ?, 'PENDING', ?, ?)
            """, (reservation_id, learner_id, model_id, estimated_cost_zar, tier, now_str, now_str))

            conn.commit()

            budget_status = "NORMAL"
            if total_projected >= (tier_cap * 0.85):
                budget_status = "WARNING_85"
            elif total_projected >= (tier_cap * 0.70):
                budget_status = "WARNING_70"

            return {
                "allowed": True,
                "reservation_id": reservation_id,
                "estimated_cost_zar": estimated_cost_zar,
                "budget_status": budget_status,
                "reason": "Durable budget reserved successfully in database."
            }
        except Exception as e:
            conn.rollback()
            raise e
        finally:
            conn.close()

    def atomic_reconcile_reservation(
        self,
        reservation_id: Optional[str],
        request_id: str,
        idempotency_key: Optional[str],
        service_name: str,
        learner_id: str,
        provider: str,
        model_id: str,
        input_tokens: int,
        output_tokens: int,
        calculated_cost_zar: float,
        pricing_source: str,
        success: bool,
        execution_state: str = "SUCCEEDED"
    ) -> Dict[str, Any]:
        """
        ATOMIC TRANSACTIONAL RECONCILIATION:
        Marks pending reservation RECONCILED and persists immutable usage record into database.
        """
        conn = self.get_connection()
        try:
            conn.execute("BEGIN IMMEDIATE")
            cursor = conn.cursor()
            now_str = time.strftime("%Y-%m-%dT%H:%M:%SZ", time.gmtime())

            if reservation_id:
                cursor.execute("""
                    UPDATE ai_budget_reservations
                    SET status = 'RECONCILED', updated_at = ?
                    WHERE reservation_id = ?
                """, (now_str, reservation_id))

            cursor.execute("""
                INSERT OR REPLACE INTO ai_usage_records (request_id, idempotency_key, service_name, learner_id, provider, model_id, input_tokens, output_tokens, calculated_cost_zar, currency, pricing_source, timestamp, success, is_retry, execution_state)
                VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, 'ZAR', ?, ?, ?, 0, ?)
            """, (request_id, idempotency_key, service_name, learner_id, provider, model_id, input_tokens, output_tokens, calculated_cost_zar, pricing_source, now_str, 1 if success else 0, execution_state))

            conn.commit()

            # Query updated total spend
            cursor.execute("SELECT COALESCE(SUM(calculated_cost_zar), 0.0) FROM ai_usage_records WHERE learner_id = ? AND success = 1", (learner_id,))
            total_spend = cursor.fetchone()[0]

            return {
                "request_id": request_id,
                "learner_id": learner_id,
                "calculated_cost_zar": calculated_cost_zar,
                "total_spend_zar": total_spend,
                "execution_state": execution_state
            }
        except Exception as e:
            conn.rollback()
            raise e
        finally:
            conn.close()

    def get_idempotent_record(self, idempotency_key: str) -> Optional[Dict[str, Any]]:
        if not idempotency_key:
            return None
        conn = self.get_connection()
        try:
            cursor = conn.cursor()
            cursor.execute("SELECT response_body_json, status FROM ai_idempotency_records WHERE idempotency_key = ?", (idempotency_key,))
            row = cursor.fetchone()
            if row and row["status"] == "COMPLETED":
                return json.loads(row["response_body_json"])
            return None
        finally:
            conn.close()

    def save_idempotent_record(self, idempotency_key: str, learner_id: str, payload_hash: str, response_dict: Dict[str, Any]) -> None:
        if not idempotency_key:
            return
        conn = self.get_connection()
        try:
            conn.execute("BEGIN IMMEDIATE")
            cursor = conn.cursor()
            now_str = time.strftime("%Y-%m-%dT%H:%M:%SZ", time.gmtime())
            expires_str = time.strftime("%Y-%m-%dT%H:%M:%SZ", time.gmtime(time.time() + 86400)) # 24 hours expiry
            resp_json = json.dumps(response_dict)

            cursor.execute("""
                INSERT OR REPLACE INTO ai_idempotency_records (idempotency_key, learner_id, request_payload_hash, response_body_json, status, created_at, expires_at)
                VALUES (?, ?, ?, ?, 'COMPLETED', ?, ?)
            """, (idempotency_key, learner_id, payload_hash, resp_json, now_str, expires_str))
            conn.commit()
        finally:
            conn.close()

    def record_reconciliation_exception(self, request_id: str, learner_id: str, model_id: str, error_message: str) -> str:
        conn = self.get_connection()
        try:
            conn.execute("BEGIN IMMEDIATE")
            cursor = conn.cursor()
            exception_id = f"exc_{int(time.time() * 1000)}_{os.getpid()}"
            now_str = time.strftime("%Y-%m-%dT%H:%M:%SZ", time.gmtime())

            cursor.execute("""
                INSERT INTO ai_reconciliation_exceptions (exception_id, request_id, learner_id, model_id, error_message, status, created_at)
                VALUES (?, ?, ?, ?, ?, 'RECONCILIATION_REQUIRED', ?)
            """, (exception_id, request_id, learner_id, model_id, error_message, now_str))

            # Also record in ai_usage_records with state UNKNOWN_OUTCOME
            cursor.execute("""
                INSERT INTO ai_usage_records (request_id, idempotency_key, service_name, learner_id, provider, model_id, input_tokens, output_tokens, calculated_cost_zar, currency, pricing_source, timestamp, success, is_retry, execution_state)
                VALUES (?, NULL, 'AI_ORCHESTRATOR', ?, 'OpenAI', ?, 0, 0, 0.0, 'ZAR', 'Uncertain Outcome Exception', ?, 0, 0, 'UNKNOWN_OUTCOME')
            """, (request_id, learner_id, model_id, now_str))

            conn.commit()
            return exception_id
        finally:
            conn.close()

    def get_all_usage_records(self) -> List[Dict[str, Any]]:
        conn = self.get_connection()
        try:
            cursor = conn.cursor()
            cursor.execute("SELECT * FROM ai_usage_records ORDER BY timestamp DESC")
            rows = cursor.fetchall()
            return [dict(r) for r in rows]
        finally:
            conn.close()

    def generate_learner_code(self) -> str:
        return f"LW-LRN-{secrets.token_hex(6).upper()}"

    def generate_teacher_code(self) -> str:
        return f"LW-TCH-{secrets.token_hex(6).upper()}"

    def register_learner(self, user_id: str, full_name: str, grade: str, school_id: Optional[str] = None) -> Dict[str, Any]:
        conn = self.get_connection()
        try:
            conn.execute("BEGIN IMMEDIATE")
            cursor = conn.cursor()
            learner_id = f"lrn_{uuid.uuid4().hex[:12]}"
            learner_code = self.generate_learner_code()
            now_str = time.strftime("%Y-%m-%dT%H:%M:%SZ", time.gmtime())

            cursor.execute("""
                INSERT INTO learner_profiles (learner_id, user_id, full_name, grade, school_id, learner_code, created_at)
                VALUES (?, ?, ?, ?, ?, ?, ?)
            """, (learner_id, user_id, full_name, grade, school_id, learner_code, now_str))

            conn.commit()
            return {
                "learner_id": learner_id,
                "user_id": user_id,
                "full_name": full_name,
                "grade": grade,
                "learner_code": learner_code,
                "created_at": now_str
            }
        except Exception as e:
            conn.rollback()
            raise e
        finally:
            conn.close()

    def register_teacher(self, user_id: str, full_name: str, highest_qualification: str, school_id: Optional[str] = None) -> Dict[str, Any]:
        conn = self.get_connection()
        try:
            conn.execute("BEGIN IMMEDIATE")
            cursor = conn.cursor()
            teacher_id = f"tch_{uuid.uuid4().hex[:12]}"
            teacher_code = self.generate_teacher_code()
            now_str = time.strftime("%Y-%m-%dT%H:%M:%SZ", time.gmtime())

            cursor.execute("""
                INSERT INTO teacher_profiles (teacher_id, user_id, full_name, highest_qualification, school_id, teacher_code, verification_status, created_at)
                VALUES (?, ?, ?, ?, ?, ?, 'PENDING_VERIFICATION', ?)
            """, (teacher_id, user_id, full_name, highest_qualification, school_id, teacher_code, now_str))

            conn.commit()
            return {
                "teacher_id": teacher_id,
                "user_id": user_id,
                "full_name": full_name,
                "teacher_code": teacher_code,
                "verification_status": "PENDING_VERIFICATION",
                "created_at": now_str
            }
        except Exception as e:
            conn.rollback()
            raise e
        finally:
            conn.close()

    def link_parent_to_learner(self, parent_id: str, learner_code: str) -> Dict[str, Any]:
        conn = self.get_connection()
        try:
            conn.execute("BEGIN IMMEDIATE")
            cursor = conn.cursor()
            cursor.execute("SELECT learner_id, full_name, grade FROM learner_profiles WHERE learner_code = ?", (learner_code.strip().upper(),))
            learner = cursor.fetchone()
            if not learner:
                raise ValueError(f"Learner code '{learner_code}' not found.")

            learner_id = learner["learner_id"]
            relationship_id = f"rel_{uuid.uuid4().hex[:12]}"
            now_str = time.strftime("%Y-%m-%dT%H:%M:%SZ", time.gmtime())

            cursor.execute("""
                INSERT OR IGNORE INTO parent_learner_relationships (relationship_id, parent_id, learner_id, status, created_at)
                VALUES (?, ?, ?, 'ACTIVE', ?)
            """, (relationship_id, parent_id, learner_id, now_str))

            conn.commit()
            return {
                "relationship_id": relationship_id,
                "parent_id": parent_id,
                "learner_id": learner_id,
                "learner_name": learner["full_name"],
                "grade": learner["grade"],
                "status": "ACTIVE"
            }
        except Exception as e:
            conn.rollback()
            raise e
        finally:
            conn.close()

db_manager = AIDatabaseManager()
