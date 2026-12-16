# LAMP OF WISDOM™ — COMPLETE TUTOR & LIVE LEARNING ECOSYSTEM
## Tutor Registration | AI Lesson Generation | Tutor Studio | Live Classroom | Learner Universe | Learning Analytics

> Adapted from the Nkanyezi Lamp™ specification. Product identity now refers to
> **Lamp Of Wisdom™**.

## ROLE

Act as a principal software architect, senior full-stack engineer, AI education systems engineer, real-time communication architect, database engineer, cybersecurity specialist and educational technology product designer.

Your responsibility is to inspect, design, implement, integrate and test a complete tutoring and live learning ecosystem within Lamp Of Wisdom.

Do not build an isolated tutoring website.

Build a connected educational ecosystem in which tutors, learners, administrators, AI teaching services, curriculum intelligence, assessments, classroom infrastructure and academic analytics communicate through the existing unified Lamp Of Wisdom architecture.

The platform must support high-quality one-to-many tutoring sessions with a strict maximum of 400 enrolled learners per session and a standard session duration of 60 minutes.

---

# PART A — TUTOR REGISTRATION AND PLATFORM GOVERNANCE

## 1. Central Tutor Registration

Tutors must register through the central Lamp Account System.

Every tutor must have:

- One central Lamp Account Number.
- One permanent internal user UUID.
- A platform-managed user identity.
- A tutor profile.
- Appropriate tutor permissions.
- Verification status.
- Teaching subject assignments.
- Teaching grade assignments.
- A tutor dashboard.

Tutor accounts are platform-owned, not school-owned.

A tutor may serve learners from multiple institutions where authorised.

Do not create an independent tutor authentication system.

## 2. Tutor Registration Workflow

Build a guided registration process.

Collect:

PERSONAL PROFILE:
- Full legal name.
- Preferred display name.
- Contact details.
- Location.
- Profile photograph.
- Preferred communication language.

ACADEMIC AND PROFESSIONAL PROFILE:
- Highest qualification.
- Academic institution.
- Teaching qualifications.
- Professional registration where applicable.
- Relevant certificates.
- Teaching experience.
- Areas of specialisation.
- Subjects the tutor can teach.
- Grades the tutor can teach.
- Curriculum expertise.
- Languages of instruction.

TEACHING PROFILE:
- Teaching biography.
- Teaching philosophy.
- Preferred teaching methods.
- Availability.
- Preferred session times.
- Online teaching experience.
- Relevant supporting documents.

Do not expose sensitive identity documents publicly.

## 3. Tutor Verification

Build a tutor verification workflow.

Statuses:

- Draft.
- Submitted.
- Under review.
- Additional information required.
- Approved.
- Rejected.
- Suspended.
- Expired or requiring re-verification.

Platform administrators must be able to review submitted documents, qualifications and supporting information.

Provide audit trails for every approval and rejection.

Where appropriate, verify professional registrations and teaching credentials against authorised official sources.

For tutors working with minors, introduce appropriate safeguarding policies, consent procedures and lawful background-screening processes.

Do not permit unapproved tutors to publish public lessons or host live teaching sessions.

## 4. Tutor Public Profile

Approved tutors should have professional profiles showing:

- Profile photograph.
- Display name.
- Biography.
- Subjects.
- Grades.
- Curriculum specialisations.
- Languages.
- Qualifications where verified.
- Teaching experience.
- Upcoming classes.
- Published learning resources.
- Learner feedback, subject to moderation.
- Verification indicators.

Clearly distinguish verified qualifications from self-reported information.

Do not publish private documents, personal contact details or sensitive information.

## 5. Tutor Assignment and Access

Support:

- Platform-assigned tutors.
- Learner-selected tutors where the product rules permit.
- Institution-recommended tutors.
- Group tutoring.
- Individual tutoring as a separate supported service.

Tutor access must be limited to assigned or authorised learners, classes, academic information and records.

Financial wallets, tutor payouts and subscription billing remain deferred until the wider platform consolidation and financial architecture are approved.

---

# PART B — AI LESSON AUTHORING ENGINE

## 6. Intelligent Lesson Generation

Build an advanced AI-powered Lesson Authoring Engine.

The engine must not generate generic lesson text.

It must understand the curriculum, grade, subject, topic, learning objectives, learner ability, lesson duration and teaching context.

Inputs:

- Curriculum framework.
- Institution where relevant.
- Grade.
- Subject.
- Topic.
- Subtopic.
- Lesson duration.
- Learning objectives.
- Learner knowledge level.
- Number of learners.
- Language of instruction.
- Teaching style.
- Required assessment type.
- Available learning materials.

Use existing Curriculum Intelligence Engine data.

## 7. Generated Lesson Package

Generate a complete teaching package containing:

1. Lesson title and description.
2. Curriculum alignment.
3. Learning objectives.
4. Prerequisite knowledge.
5. Required materials.
6. Timed lesson plan.
7. Tutor teaching guide.
8. Natural teaching explanations.
9. Presentation slides.
10. Relevant educational visuals.
11. Worked examples.
12. Interactive exercises.
13. Learner participation activities.
14. Formative assessment.
15. Quiz questions.
16. Answer memorandum.
17. Homework.
18. Differentiated activities.
19. Additional learning resources.
20. Post-lesson reflection questions.

Every generated lesson must be appropriate to the selected grade and curriculum.

## 8. Sixty-Minute Lesson Planning

Provide an intelligent timed lesson structure.

The AI may suggest a flexible structure such as:

- 0–5 minutes: Welcome and learning objectives.
- 5–15 minutes: Introduction and prerequisite knowledge.
- 15–30 minutes: Core teaching and demonstration.
- 30–40 minutes: Guided learner practice.
- 40–50 minutes: Participation and assessment.
- 50–55 minutes: Knowledge consolidation.
- 55–60 minutes: Exit quiz and summary.

This must be configurable rather than a rigid template.

The tutor can adjust timings and teaching approaches.

## 9. Curriculum Alignment and Accuracy

Every lesson must be connected to the relevant curriculum outcomes and grade requirements.

Validate:

- Topic alignment.
- Learning objective alignment.
- Grade suitability.
- Difficulty.
- Question correctness.
- Mathematical accuracy.
- Scientific accuracy.
- Visual correctness.
- Memorandum consistency.

Use SymPy for applicable deterministic mathematical verification.

Do not present AI-generated educational content as officially verified curriculum material unless its source and verification status support that claim.

## 10. Educational Visual Intelligence

Integrate the existing Educational Visual Intelligence Engine.

Generate or retrieve visuals when educationally necessary:

- Diagrams.
- Maps.
- Graphs.
- Scientific illustrations.
- Photographs.
- Mathematical sketches.
- Tables.
- Charts.
- Picture sequences.

Visuals must be contextually related to the lesson.

Support accessible descriptions, image attribution and technical accuracy.

## 11. Tutor Lesson Editing and Approval

Tutors must be able to:

- Edit generated lesson text.
- Rearrange lesson sections.
- Edit slides.
- Add their own material.
- Upload PDFs and documents.
- Upload photographs and diagrams.
- Replace AI-generated visuals.
- Add examples.
- Create questions.
- Adjust lesson duration.
- Regenerate individual sections.
- Preview the learner experience.
- Save drafts.
- Duplicate lessons.
- Publish approved lessons.
- Archive outdated lessons.

Maintain versions.

Do not overwrite approved or delivered lesson content without preserving its historical version.

---

# PART C — TUTOR CLASS PREPARATION STUDIO

## 12. Tutor Studio Dashboard

Create a professional Tutor Studio dashboard.

Include:

- Tutor profile completion.
- Verification status.
- Upcoming lessons.
- Live classes.
- Draft lesson plans.
- Published lessons.
- Total enrolled learners.
- Attendance statistics.
- Participation statistics.
- Assessment performance.
- Learner progress.
- Teaching hours.
- Class feedback.
- Notifications.
- Required actions.

Provide useful filters by subject, grade, date and class.

## 13. Class Creation

Tutors must be able to create a class by selecting:

- Existing lesson or newly generated lesson.
- Subject.
- Grade.
- Topic.
- Curriculum.
- Session date.
- Start time.
- Duration.
- Maximum learner capacity.
- Language.
- Teaching mode.
- Required materials.
- Participation settings.
- Assessment settings.

Standard session duration is 60 minutes.

The platform must enforce a maximum of 400 enrolled learners.

The capacity must be enforced server-side and at database transaction level.

Do not allow two simultaneous registration requests to exceed the limit.

A reconnecting learner must retain the same enrolment and must not consume an additional seat.

Tutors, moderators and platform administrators do not consume learner seats.

Support an optional waitlist when the class is full.

## 14. Class Preparation Checklist

Before publishing, show the tutor:

- Lesson plan ready.
- Presentation ready.
- Visual materials checked.
- Questions prepared.
- Answer memorandum prepared.
- Activities configured.
- Audio tested.
- Camera tested.
- Internet connection tested.
- Learner access settings checked.
- Class scheduled.

Allow the tutor to publish once required checks are complete.

---

# PART D — LIVE CLASSROOM INFRASTRUCTURE

## 15. Live Classroom Architecture

Build a scalable live teaching architecture supporting up to 400 enrolled learners in one session.

Do not implement a naive video meeting where every learner sends video to every other learner.

Use a broadcast-first architecture.

Recommended infrastructure:

- WebRTC media delivery.
- Selective Forwarding Unit (SFU) for interactive media.
- Adaptive bitrate and simulcast where appropriate.
- One-to-many tutor video and audio delivery.
- Real-time chat and classroom events.
- Secure WebSocket or SignalR channels.
- Background job processing.
- Session monitoring.
- Reconnection handling.
- Scalable media infrastructure.

Inspect and reuse the existing WebRTC SFU and classroom implementation where it is reliable.

Do not replace existing working infrastructure without a documented technical reason.

Use an abstraction layer for media infrastructure to allow future scaling and provider changes.

## 16. The 400-Learner Capacity Rule

The hard maximum is 400 enrolled learners per live session.

Enforce this through:

- Transaction-safe enrolment.
- Server-side capacity checks.
- Database constraints or equivalent concurrency-safe reservation logic.
- Duplicate enrolment prevention.
- Reconnection-safe identity.
- Waitlist management.
- Real-time remaining-seat updates.

A browser-side counter is not sufficient.

The system must reject enrolment number 401.

Capacity must remain correct under concurrent registration requests.

## 17. Tutor Live Teaching Console

Provide the tutor with:

LIVE CONTROLS:
- Start class.
- End class.
- Pause class.
- Mute and unmute tutor.
- Enable and disable tutor camera.
- Share screen.
- Share presentation.
- Open digital whiteboard.
- Change presentation slide.
- Display learning material.
- Spotlight a learner.
- Invite learner to speak.
- Manage breakout groups.

CLASSROOM MANAGEMENT:
- Attendance.
- Participant list.
- Learner questions.
- Raised hands.
- Moderated chat.
- Polls.
- Quizzes.
- Announcements.
- Participation monitoring.
- Session timer.
- Technical health indicators.

The tutor must be able to continue teaching without being overwhelmed by hundreds of incoming messages.

Provide question queues, moderation and prioritisation.

## 18. Learner Microphone and Camera Management

Learner microphones must be muted by default.

Learners may request permission to speak.

The tutor or moderator can approve speaking privileges.

Limit simultaneous learner audio and video publishing to a configurable small number.

Do not require learners to turn on cameras to attend.

Provide text-based participation alternatives for learners with limited bandwidth or accessibility needs.

## 19. Digital Whiteboard

Integrate a shared real-time whiteboard.

Support:

- Drawing.
- Shapes.
- Text.
- Mathematical notation.
- Annotations.
- Images.
- Erasing.
- Multiple pages.
- Tutor-controlled permissions.
- Learner collaboration where enabled.
- Whiteboard history.
- Export where authorised.

The whiteboard must support educational activities and mathematical explanations.

## 20. Interactive Classroom

Support:

- Live polls.
- Multiple-choice questions.
- Short-answer questions.
- Live quizzes.
- Raised hands.
- Moderated Q&A.
- Collaborative activities.
- Breakout rooms.
- Group assignments.
- Quick knowledge checks.
- Reactions.
- Classroom announcements.

Allow the tutor to see aggregated response patterns and identify misconceptions.

## 21. Breakout Rooms

Allow the tutor to split a large class into smaller groups.

Support:

- Configurable group sizes.
- Automatic group assignment.
- Manual group assignment.
- Group instructions.
- Group discussion.
- Shared whiteboard.
- Group submissions.
- Return-to-main-class controls.

Breakout room capacity must be configurable according to media infrastructure limits.

Do not create 400 simultaneous independent video rooms without assessing infrastructure capacity.

---

# PART E — LEARNER UNIVERSE INTEGRATION

## 22. Learner Tutoring Dashboard

Build a dedicated tutoring section inside Learner Universe.

Display:

- Recommended tutors.
- Tutor profiles.
- Recommended classes.
- Upcoming classes.
- Enrolled classes.
- Live sessions.
- Completed sessions.
- Attendance history.
- Saved lessons.
- Learning notes.
- Homework.
- Assessments.
- Results.
- Learning progress.
- Notifications.

Recommendations must use authorised learner academic and interest data.

## 23. Discover and Enrol in Classes

Learners should be able to:

- Browse classes.
- Search by subject.
- Filter by grade.
- Filter by curriculum.
- Filter by topic.
- Filter by tutor.
- View lesson objectives.
- View tutor profiles.
- View scheduled times.
- View available seats.
- Enrol.
- Cancel enrolment under applicable rules.
- Join the waitlist.

Prevent unauthorised enrolment.

Do not disclose private learner information to other participants.

## 24. Learner Live Classroom

Provide a dedicated learner classroom interface.

Include:

- Tutor video and audio.
- Lesson presentation.
- Digital whiteboard.
- Class chat.
- Raise hand.
- Ask a question.
- Answer polls.
- Complete quizzes.
- Participate in activities.
- Access resources.
- Take private notes.
- View lesson progress.
- View class timer.

Design for desktop, tablet and mobile.

## 25. Learner Note-Taking System

Build a dedicated note-taking service.

Support:

- Private personal notes.
- Notes linked to a particular class.
- Timestamped notes.
- Text formatting.
- Mathematical notation.
- Embedded diagrams where supported.
- Saved highlights.
- Bookmarks.
- Attachments where authorised.
- Autosave.
- Search.
- Offline drafting and safe synchronisation.

When a learner adds a note at a particular lesson timestamp, allow them to return to that point in an available recording.

Learner notes must remain private by default.

The learner may explicitly share selected notes with a tutor or teacher.

## 26. Participation and Engagement

Record meaningful participation events:

- Joining the class.
- Answering a poll.
- Completing a quiz.
- Asking a question.
- Responding to an activity.
- Participating in a breakout task.
- Submitting work.
- Contributing to a whiteboard activity.

Do not equate camera usage or message quantity with learning quality.

Provide accessible alternatives for learners who cannot use audio or video.

---

# PART F — ATTENDANCE AND CLASS RECORDS

## 27. Attendance Intelligence

Attendance must be recorded individually.

Possible states:

- Enrolled.
- Present.
- Late.
- Temporarily disconnected.
- Reconnected.
- Left early.
- Completed.
- Absent.
- Excused.

Record:

- Learner ID.
- Session ID.
- First join timestamp.
- Reconnection timestamps.
- Last leave timestamp.
- Cumulative connected duration.
- Attendance status.
- Attendance calculation version.
- Relevant audit events.

Do not mark someone present simply because they clicked the join link.

Create configurable attendance policies that consider actual connection duration and class activity.

Clearly distinguish attendance from participation.

Allow authorised tutor corrections with an audit trail.

---

# PART G — RECORDINGS AND LEARNING RESOURCES

## 28. Lesson Recordings

Support optional session recording subject to:

- Appropriate consent.
- Safeguarding requirements.
- Institutional policies.
- Applicable privacy and retention requirements.

Recordings must:

- Be securely stored.
- Have access controls.
- Be linked to the correct session.
- Be available only to authorised users.
- Support expiration and retention policies.
- Have auditable access.

Do not record learner microphones, cameras or private discussions by default.

## 29. Post-Class Resources

After a class, make available authorised:

- Presentation slides.
- Lesson notes.
- Worksheets.
- Exercises.
- Memoranda where appropriate.
- Recordings.
- Homework.
- Additional resources.
- AI-generated lesson summaries.

AI summaries must distinguish actual classroom content from generated supplementary explanations.

---

# PART H — ASSESSMENT AND LEARNING INTELLIGENCE

## 30. In-Class Assessment

Tutors can create and administer:

- Diagnostic quizzes.
- Formative assessments.
- Polls.
- Exit tickets.
- Short exercises.
- Knowledge checks.
- Practical activities.

Automatically mark objective questions.

Use teacher or tutor review for subjective responses where necessary.

Do not silently alter official school assessment records.

## 31. Learner Progress Tracking

Connect the tutoring ecosystem with the Learning Intelligence Engine.

Track:

- Attendance.
- Participation.
- Lesson completion.
- Assessment performance.
- Knowledge mastery.
- Misconceptions.
- Improvement over time.
- Areas requiring support.

Use evidence from actual learner activities.

Do not manufacture engagement scores or academic progress.

## 32. Tutor Performance Dashboard

Show tutors:

- Total learners taught.
- Classes delivered.
- Attendance rates.
- Learner participation.
- Assessment outcomes.
- Learning improvements.
- Class feedback.
- Subject performance patterns.
- Lesson effectiveness.

Use transparent, explainable metrics.

Do not rank tutors solely on attendance or learner ratings.

---

# PART I — NOTIFICATIONS AND COMMUNICATION

## 33. Class Notifications

Support:

- Enrolment confirmation.
- Class reminders.
- Schedule changes.
- Class cancellation.
- Waitlist availability.
- Class starting notifications.
- Homework notifications.
- Assessment results.
- Post-class resource availability.

Use in-app notifications and supported email or push channels.

Respect user preferences and notification permissions.

---

# PART J — DATA ARCHITECTURE AND INTEGRATION

## 34. Core Data Domains

Inspect existing schemas before introducing new entities.

The logical model must support:

- TutorProfiles.
- TutorQualifications.
- TutorVerificationRecords.
- TutorSubjectAssignments.
- TutorGradeAssignments.
- TutorAvailability.
- LessonTemplates.
- LessonPlans.
- LessonVersions.
- LessonObjectives.
- LessonResources.
- LessonVisuals.
- LessonSlides.
- TutoringClasses.
- ClassEnrolments.
- ClassWaitlists.
- LiveSessions.
- SessionParticipants.
- AttendanceRecords.
- ClassroomEvents.
- ClassroomMessages.
- ClassroomQuestions.
- Polls.
- PollResponses.
- BreakoutRooms.
- BreakoutParticipants.
- LearnerNotes.
- LessonBookmarks.
- SessionRecordings.
- LearningActivities.
- HomeworkAssignments.
- AssessmentAttempts.
- TutorFeedback.
- AuditLogs.

Preserve existing user UUIDs and the central Lamp Account Number.

Use foreign keys, indexes, tenant constraints, retention policies and appropriate uniqueness constraints.

## 35. Backend Architecture

Preserve the existing ASP.NET Core 8 backend as the central identity, authorisation and business-data authority.

Use Python FastAPI for specialised services such as:

- AI lesson generation.
- Educational content analysis.
- Visual intelligence.
- Learning recommendations.
- AI lesson summaries.
- Specialised assessment generation.

Use secure internal service-to-service communication.

Do not allow the Python service to become a competing identity authority.

## 36. Communication Architecture

Use synchronous APIs for operations requiring immediate confirmation.

Use asynchronous events and background processing for:

- Lesson generation jobs.
- Notification delivery.
- Recording processing.
- Transcript generation.
- Analytics aggregation.
- Post-class summaries.
- Progress recalculation.

Use an outbox pattern where reliable event delivery is required.

Use SignalR or equivalent real-time channels for classroom messaging, presence and state updates.

Do not make every classroom event a database write if it creates unnecessary load. Define retention and aggregation rules for high-volume transient events.

---

# PART K — SECURITY AND SAFEGUARDING

## 37. Access Control

Implement role-specific access for:

- Tutor.
- Learner.
- Parent or guardian.
- School teacher.
- Principal.
- Platform administrator.
- Classroom moderator.

A tutor must only access authorised classes and learner information.

A learner must only access their own records and authorised class resources.

Parents must only access records for learners to whom they have verified and authorised relationships.

Use server-side authorisation on every protected API.

## 38. Child Safety and Privacy

Apply POPIA-aligned safeguards.

Include:

- Appropriate guardian consent.
- Age-appropriate experiences.
- Secure private messaging rules.
- Moderated classroom communication.
- Reporting and escalation mechanisms.
- Recording consent.
- Data minimisation.
- Retention and deletion policies.
- Access auditing.
- Protection of learner identity and documents.

Do not expose learners to unmoderated private contact from tutors.

---

# PART L — RELIABILITY AND PERFORMANCE

## 39. Scalability Testing

Create load tests for:

- 400 enrolled learners in one session.
- 400 simultaneous class joins.
- Concurrent enrolment at the 400-seat boundary.
- Classroom chat.
- Poll responses.
- Quiz submissions.
- Reconnection after network interruption.
- Tutor disconnection and recovery.
- Classroom event delivery.
- Database concurrency.
- Multiple concurrent live sessions.

Test with realistic media and network conditions.

Do not claim 400-person support merely because 400 database records can be inserted.

Measure:

- Join success rate.
- Join latency.
- Audio/video latency.
- Message delivery latency.
- Reconnection success.
- Server resource utilisation.
- Packet loss.
- Media quality.
- Database response time.
- Event-processing delays.

Define service-level objectives before production release.

Test multiple concurrent 400-person sessions separately. A 400-person single-session limit does not automatically prove that the infrastructure can support many such sessions simultaneously.

## 40. Failure Handling

Support:

- Weak internet.
- Lost connectivity.
- Media server failure.
- Tutor disconnection.
- Learner reconnection.
- Duplicate requests.
- Delayed notifications.
- Failed lesson generation.
- Interrupted assessments.
- Recording failure.

Provide text-based fallback participation wherever possible.

Do not lose learner notes or completed assessment submissions when a connection fails.

---

# PART M — IMPLEMENTATION PHASES

Before coding, inspect the existing repositories and produce an audit.

Do not assume existing modules work merely because they have interfaces.

Identify reusable systems, incomplete features, duplicated logic and missing integrations.

Implement in phases:

PHASE 1: Tutor identity, registration, verification and profiles.

PHASE 2: AI lesson authoring, editing and publishing.

PHASE 3: Tutor class creation, scheduling and 400-seat enrolment.

PHASE 4: Live classroom and media infrastructure.

PHASE 5: Learner classroom, participation and note-taking.

PHASE 6: Attendance, assessment and post-class resources.

PHASE 7: Tutor and learner analytics dashboards.

PHASE 8: Security, safeguarding, performance and production acceptance.

For each phase:

- Write architecture documentation.
- Implement backend APIs.
- Implement database changes.
- Implement frontend experiences.
- Implement Android integration where applicable.
- Write automated tests.
- Perform security tests.
- Perform integration tests.
- Update technical documentation.
- Provide evidence of completion.

Use additive and controlled database migrations.

Do not wipe databases, recreate identities or remove existing functionality.

Do not activate subscriptions, tutor wallets or payouts as part of this work.

---

# PART N — ACCEPTANCE CRITERIA

The system is not complete until the following can be demonstrated:

1. A tutor can register using the central Lamp account.
2. A tutor can submit qualifications and complete verification.
3. An administrator can approve the tutor.
4. The approved tutor can create a professional profile.
5. The tutor can generate a curriculum-aligned lesson using AI.
6. The tutor can edit and approve the lesson.
7. The tutor can prepare presentations, visuals, activities and assessments.
8. The tutor can schedule a 60-minute class.
9. The system can enrol a maximum of 400 learners.
10. The 401st enrolment is rejected safely.
11. All 400 learners can access the same live lesson.
12. The tutor can teach and moderate the class.
13. Learners can ask questions and participate.
14. Learners can take private timestamped notes.
15. Attendance is individually recorded.
16. Reconnection does not duplicate enrolment or attendance.
17. Assessments can be completed and recorded.
18. Learners can access authorised post-class materials.
19. Tutor and learner dashboards display actual data.
20. Learning Intelligence receives valid lesson and assessment events.
21. Parent and school access respects verified permissions.
22. Privacy and safeguarding controls are enforced.
23. Load tests demonstrate the 400-person capacity under documented conditions.

## FINAL PRODUCT OBJECTIVE

Lamp Of Wisdom must deliver a complete tutoring environment where a verified tutor can prepare and deliver an intelligent lesson to up to 400 learners in a one-hour session.

The learner must experience a complete learning journey before, during and after the lesson.

The tutor must have the tools to teach effectively, and the platform must measure genuine learning activity rather than merely counting video connections.

Build this as an integrated part of Lamp Of Wisdom, not as a disconnected video conferencing product.
