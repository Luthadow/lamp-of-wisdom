# Lamp of Wisdom™ — Question Validation and Duplicate Detection

## 1. Multi-Signal Duplicate Detection Strategy
Candidate questions are compared against existing assessment question pools using 6 distinct signal vectors:

1. **Exact Text Hash**: Normalized character sequence equality.
2. **Normalized String Match**: Lowercase alphanumeric filtering ignoring punctuation and spacing.
3. **Phrase Overlap**: Token n-gram overlap indexing (>85% similarity threshold).
4. **Mathematical Expression Structure**: Comparison of underlying algebraic variables, constants, and operators.
5. **Diagram Structure**: Visual SVG geometry and coordinate bounding comparison.
6. **Learning Outcome Signature**: Alignment with curriculum topic objectives.

## 2. Classification Hierarchy & Rules

| Classification | Action |
|---|---|
| `EXACT_DUPLICATE` | Automatically rejected by validation pipeline. |
| `NEAR_DUPLICATE` | Flagged with warning badge; requires teacher moderation. |
| `TEMPLATE_VARIATION` | Flagged for review if numerical substitution alone was used. |
| `SAME_OBJECTIVE_DIFFERENT_METHOD` | Accepted with informational log. |
| `RELATED_CONCEPT` | Accepted as original question. |
| `ORIGINAL_QUESTION` | Passed QA validation. |
