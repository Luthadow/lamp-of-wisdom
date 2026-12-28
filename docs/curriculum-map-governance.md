# CAPS learning-map governance

The admin page at `/admin/academic/frameworks` manages South African CAPS learning maps. All endpoints require the `platform_owner` role.

## Workflow

1. Import a map draft for an already-approved CAPS subject.
2. Submit the draft for verification.
3. A different platform owner inspects the full map and cited DBE source, then approves or rejects it with review notes.
4. Only approved maps, topics, and outcomes are returned by the learner learning-map endpoint.

Every action is recorded in `security_audit_events`. Review requests must include the SHA-256 content fingerprint returned by the map detail endpoint, so a map changed after inspection cannot be approved using stale review data.

## Import payload

`POST /api/v1/admin/curriculum/maps` accepts a JSON body with this structure. The subject ID and curriculum content must come from the authoritative catalogue and an official DBE source; the example values below are placeholders, not CAPS content.

```json
{
  "subjectId": "<approved-caps-subject-id>",
  "title": "<map title>",
  "sourceDocument": "<official DBE document title>",
  "sourceUrl": "https://www.education.gov.za/<document-path>",
  "sourceDocumentVersion": "<publication version or date>",
  "rightsBasis": "<authorised processing basis, maximum 64 characters>",
  "effectiveFrom": null,
  "effectiveTo": null,
  "topics": [
    {
      "parentTopicId": "",
      "title": "<verified topic title>",
      "description": "<paraphrased description>",
      "sortOrder": 1,
      "outcomes": [
        {
          "outcomeCode": "<official outcome code>",
          "description": "<verified or paraphrased outcome>",
          "cognitiveLevel": "UNDERSTANDING",
          "sortOrder": 1
        }
      ]
    }
  ]
}
```

Sources must use HTTPS on `education.gov.za` or one of its subdomains. A map can contain up to 200 topics and 1,000 outcomes; every topic needs at least one outcome. Recognised cognitive levels are `REMEMBER`, `UNDERSTANDING`, `APPLYING`, `ANALYSING`, `EVALUATING`, and `CREATING`.

## Endpoints

- `GET /api/v1/admin/curriculum/maps[?status=DRAFT]` lists map records.
- `GET /api/v1/admin/curriculum/maps/subjects` lists selectable, approved CAPS subjects for the import form.
- `GET /api/v1/admin/curriculum/maps/coverage` reports catalogue coverage as `MISSING_MAP`, `DRAFT`, `CANDIDATE_REVIEW`, `PENDING_REVIEW`, `REJECTED`, `INCOMPLETE_MAP`, `MISSING_EVIDENCE`, or `VERIFIED`.
- `GET /api/v1/admin/curriculum/maps/{id}` returns the map, topics, outcomes, and review fingerprint.
- `POST /api/v1/admin/curriculum/maps/extract` sends supplied, rights-cleared source text to the configured OpenAI provider and creates only `CANDIDATE` content with evidence references and provenance.
- `PUT /api/v1/admin/curriculum/maps/{id}` replaces a draft or rejected map's content.
- `POST /api/v1/admin/curriculum/maps/{id}/submit` submits a draft for review.
- `POST /api/v1/admin/curriculum/maps/{id}/review` approves or rejects a pending map.

Approval requires review notes (up to 800 characters), the current content fingerprint, and explicit source/content verification confirmations. Map generation and learner assessment access remain blocked until approved map content is loaded; importing a map does not itself verify its accuracy.

Coverage is measured against the subject records currently present in the CAPS catalogue; it is not proof that the catalogue itself contains every official Grade 4-12 subject or every required topic. No missing syllabus content is inferred. `VERIFIED` requires an approved map with topic/outcome content and evidence references for each outcome. Authorized platform owners can supply additional source text through the extraction endpoint; AI output stays a candidate until the independent map-review workflow approves it.

The admin page provides a coverage table and a text-only extraction form. Supply page/section markers in source text for provenance. PDF upload/parsing and durable asynchronous extraction-job tracking are not implemented; extraction is a synchronous request and must not be described as document-ingestion completion.
