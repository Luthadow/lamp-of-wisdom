# LAMP OF WISDOM™ — INTELLIGENT VISUAL QUESTION PAPER GENERATION ENGINE

> Adapted from the Nkanyezi Lamp™ specification. Product identity now refers to
> **Lamp Of Wisdom™**.

## 1. OBJECTIVE

Upgrade the existing Lamp Of Wisdom Assessment and Examination Engine so that it generates intelligent, curriculum-aligned, professionally structured examination papers containing contextually relevant visual material.

The system must not simply generate text-based questions and randomly insert images.

It must understand the educational objective, question context, subject, grade, cognitive level and assessment requirements before determining whether a visual is necessary.

The engine must intelligently decide whether each question requires:

- A photograph.
- An educational illustration.
- A technical or scientific diagram.
- A mathematical sketch.
- A graph or chart.
- A map.
- A labelled or unlabelled diagram.
- A sequence of pictures.
- A table or data visualization.
- A source image that learners must interpret.
- No visual at all.

**The objective is intelligent assessment generation, not decorative image insertion.**

## 2. INTELLIGENT VISUAL DECISION ENGINE

Before generating a question, analyse:

1. Curriculum and learning outcome.
2. Subject and topic.
3. Grade and learner level.
4. Assessment type.
5. Cognitive demand and difficulty.
6. Question wording and context.
7. Whether a visual would improve assessment validity.
8. Whether the learner must interpret, calculate, identify, compare, label or analyse visual information.

Assign each question a visual requirement classification:

- REQUIRED: The question cannot properly assess its intended skill without a visual.
- BENEFICIAL: A visual improves understanding or assessment quality.
- OPTIONAL: A visual is possible but not necessary.
- NOT_REQUIRED: A visual would add unnecessary information or distract the learner.

Never force an image into every question.

## 3. VISUAL GENERATION AND RETRIEVAL

Build a dedicated Visual Intelligence Service.

It must support:

A. AI-generated educational illustrations.
B. Mathematically constructed diagrams.
C. Scientifically accurate diagrams.
D. Graph and chart generation from structured data.
E. Maps and geographical illustrations.
F. Contextual photographs and approved image retrieval.
G. Existing uploaded examination images and source materials.
H. Reusable, quality-controlled educational visual assets.

Use the most appropriate generation method for each visual.

For example:
- Use deterministic SVG or plotting tools for graphs, geometry and coordinate systems.
- Use structured diagram generation for labelled scientific diagrams.
- Use AI image generation for suitable contextual illustrations.
- Use verified image retrieval where a genuine photograph or real-world source image is required.

Do not use AI-generated artistic images for technical diagrams requiring precise measurements, scientific labels or mathematical correctness unless those properties can be independently verified.

## 4. IMAGE-BASED QUESTION GENERATION

The system must be able to generate questions where the visual itself is the source of information.

Examples:

MATHEMATICS:
Display a geometric shape and ask learners to calculate angles, perimeter or area.

NATURAL SCIENCES:
Display an unlabelled plant-cell diagram and ask learners to identify its structures.

GEOGRAPHY:
Display a map and ask learners to interpret locations, direction, distance or geographical features.

ENGLISH:
Display a picture sequence and ask learners to construct a story or explain events.

ECONOMICS:
Display a graph and ask learners to interpret trends and calculate changes.

PHYSICAL SCIENCES:
Display a circuit diagram and ask learners to analyse the circuit.

The question generator must understand the relationship between the visual and the question. It must not generate questions that cannot be answered using the supplied information unless additional knowledge is explicitly being assessed.

## 5. VISUAL AND QUESTION CONSISTENCY VALIDATION

Every generated visual must be linked to its question through a structured record.

Store:

- Visual ID.
- Question ID.
- Subject.
- Topic.
- Grade.
- Visual type.
- Generation or retrieval method.
- Original source or generation metadata.
- Labels and annotations.
- Relevant measurements and values.
- Accessibility description.
- Validation status.
- Version and timestamp.

Implement automated validation to detect:

- Missing images.
- Incorrect labels.
- Incorrect mathematical values.
- Inconsistent question wording.
- Diagrams that do not support the question.
- Contradictions between diagrams and answer memoranda.
- Unreadable or distorted visuals.
- Duplicate or irrelevant images.
- Copyright and source-attribution problems.

A question must not be published if its required visual fails validation.

## 6. ANSWER MEMORANDUM INTEGRATION

The answer memorandum must understand the visual used in the question.

For every image-based question, the memorandum should include:

- Correct answer.
- Explanation of the visual.
- Relevant labels or features.
- Calculation steps where applicable.
- Mark allocation.
- Acceptable alternative answers.
- Marking guidance.

For diagrams requiring learner annotation, provide a separate teacher memorandum containing the correctly labelled reference diagram.

Never expose the answer diagram in the learner's question paper.

## 7. EXAMINATION PAPER LAYOUT ENGINE

Generate professional examination papers with:

- Institution and examination details.
- Subject, grade and duration.
- Total marks.
- Clear instructions.
- Numbered questions.
- Consistent mark allocations.
- Properly positioned visuals.
- Adequate answer spaces.
- Page numbering.
- Appropriate typography and spacing.
- Consistent headers and footers.

Visuals must remain correctly positioned when exporting to PDF and Word.

Prevent:
- Images covering text.
- Questions splitting incorrectly across pages.
- Unreadable labels.
- Missing diagrams.
- Cropped photographs.
- Distorted image proportions.
- Answer spaces being pushed off the page.

Support A4 print-ready layouts and editable Word exports.

## 8. CURRICULUM AND COGNITIVE INTELLIGENCE

Visual question generation must be aligned with the selected curriculum, including CAPS and other supported curriculum frameworks.

The engine must balance:

- Knowledge and recall.
- Understanding.
- Application.
- Analysis.
- Evaluation.
- Problem-solving.
- Creative thinking.

It must also control the difficulty and complexity of visuals according to grade level.

A Grade 4 diagram must not unintentionally require Grade 10 knowledge.

## 9. INTEGRATION WITH THE LAMP OF WISDOM ECOSYSTEM

Integrate the Visual Intelligence Service with:

- Assessment and Examination Engine.
- Curriculum Intelligence Engine.
- AI Tutor.
- Question Extraction Engine.
- Answer and Memorandum Engine.
- SymPy mathematical verification.
- OCR and Photo Solver.
- Learning Intelligence Engine.
- Teacher Studio.
- Content Manager.

Maintain the existing central ASP.NET Core backend as the authoritative system API and database authority.

Use the Python FastAPI service for specialised AI, visual analysis and generation orchestration where appropriate.

All visual-generation operations must be authenticated, permission-controlled, auditable and cost-managed.

Do not introduce a competing identity system or duplicate examination records.

## 10. TEACHER CONTROLS

Teachers must be able to:

- Request a fully illustrated examination.
- Allow the engine to choose visuals intelligently.
- Request a specific type of visual.
- Upload their own diagrams or photographs.
- Replace an unsuitable visual.
- Edit labels and annotations.
- Preview the final paper.
- Regenerate an individual question or visual.
- Lock approved questions and visuals.
- Generate a separate answer memorandum.

Teacher approval must remain available before publishing an examination.

## 11. QUALITY ASSURANCE

Build automated tests covering:

- Mathematics diagrams and graphs.
- Science diagrams.
- Geography maps.
- Language comprehension pictures.
- Image-based questions.
- Label accuracy.
- Marking memorandum consistency.
- Curriculum alignment.
- PDF rendering.
- Word export.
- Accessibility.
- Missing and corrupted image handling.

Include visual regression testing for exported examination documents.

Measure visual accuracy, question relevance, curriculum alignment, mathematical correctness, layout quality and teacher acceptance.

## 12. IMPLEMENTATION RULES

Before coding:

1. Inspect the existing question-paper generator.
2. Inspect the current examination and memorandum data models.
3. Inspect existing image generation, OCR, diagram and export services.
4. Identify reusable components.
5. Document architectural gaps.
6. Propose additive implementation changes.

Do not rewrite working examination functionality without evidence.

Do not delete existing examination records or schemas.

Do not create fake image assets, placeholder diagrams or simulated validation results.

Do not mark a capability complete until it has been implemented, integrated and tested.

## DEFINITION OF DONE

The system must be capable of generating a complete examination paper in which:

- Every question is curriculum-aware.
- Visual requirements are intelligently determined.
- Necessary diagrams and images are present.
- Image-based questions are genuinely answerable.
- Technical diagrams are accurate.
- Answer memoranda correspond to the actual visuals.
- PDF and Word exports preserve the layout.
- Teachers can review and approve the final paper.

The final product must behave like an intelligent examination authoring system, not a basic question generator with pictures attached.
