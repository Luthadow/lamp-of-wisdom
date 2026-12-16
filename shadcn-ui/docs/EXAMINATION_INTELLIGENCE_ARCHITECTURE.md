# Nkanyezi Lamp Examination Intelligence™ — Architecture Specification

## 1. System Overview
Nkanyezi Lamp Examination Intelligence™ is an advanced AI-powered educational assessment and examination management subsystem designed for South African (CAPS/IEB) and international curricula (Cambridge, IB, AP). It provides intelligent learner practice generation and professional teacher assessment design.

## 2. Layered Architecture
- **Frontend Layer**: React 18, TypeScript, Tailwind CSS, shadcn-ui components (`QuestionPaperGenerator.tsx`, `StudyRoom.tsx`, `Dashboard.tsx`).
- **Backend Layer**: ASP.NET Core 8 Web API for secure multi-tenant identity, role-based authorization, examination ownership, publication, and official assessment records.
- **AI Processing Layer**: Python FastAPI microservice orchestrating specialized assessment pipelines (Blueprint generation, Question generation, Semantic similarity, Mark allocation, Visual generation, and Academic validation).
- **Persistence Layer**: PostgreSQL canonical database with relational entity versioning and immutable snapshots for published exams.

## 3. Core Processing Pipeline
1. **Request Intake & Curriculum Intelligence**: Maps subject, grade, and topic to curriculum learning outcomes.
2. **Assessment Blueprint Generation**: Establishes mathematical consistency for 50, 100, or 150-mark papers.
3. **Question Generation & Uniqueness Verification**: Evaluates novelty against central question banks and learner history.
4. **Mark Intelligence & Memorandum Creation**: Allocates defensible marks based on cognitive effort and generates step-by-step rubrics.
5. **Independent Academic Validation**: Executes multi-validator quality checks before teacher approval and publication.
