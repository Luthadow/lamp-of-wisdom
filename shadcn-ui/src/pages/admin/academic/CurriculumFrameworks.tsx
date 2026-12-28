import { useCallback, useEffect, useState } from 'react';
import { AlertCircle, CheckCircle2, GraduationCap, Loader2, Pencil, Send, ShieldCheck, XCircle } from 'lucide-react';
import { toast } from 'sonner';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { apiFetch, apiUrl } from '@/lib/api';

type MapSummary = {
  learningMapId: string;
  subjectId: string;
  subjectName: string;
  grade: number;
  curriculumVersion: string;
  title: string;
  status: string;
  sourceDocument: string;
  sourceUrl: string;
  topicCount: number;
  outcomeCount: number;
  createdAtUtc: string;
};

type SubjectOption = {
  subjectId: string;
  subjectName: string;
  grade: number;
  curriculumVersion: string;
};

type CoverageSummary = {
  subjectId: string;
  subjectName: string;
  grade: number;
  curriculumVersion: string;
  coverageStatus: string;
  learningMapId: string | null;
  topicCount: number;
  outcomeCount: number;
  evidenceBackedOutcomeCount: number;
};

type MapDetail = {
  learningMapId: string;
  subjectId: string;
  subjectName: string;
  grade: number;
  curriculumVersion: string;
  policyVersion: string;
  title: string;
  status: string;
  sourceAuthority: string;
  sourceDocument: string;
  sourceUrl: string;
  sourceDocumentVersion: string;
  rightsBasis: string;
  sourceContentSha256: string;
  extractionProvider: string;
  extractionModel: string;
  extractedAtUtc: string | null;
  effectiveFrom: string | null;
  effectiveTo: string | null;
  createdAtUtc: string;
  contentFingerprint: string;
  topics: Array<{
    parentTopicId: string;
    title: string;
    description: string | null;
    sortOrder: number;
    outcomes: Array<{
      outcomeCode: string;
      description: string;
      cognitiveLevel: string;
      sortOrder: number;
      evidenceReference: string;
      extractionConfidence: number | null;
    }>;
  }>;
};

type ImportDraft = {
  subjectId: string;
  title: string;
  sourceDocument: string;
  sourceUrl: string;
  sourceDocumentVersion: string;
  rightsBasis: string;
  effectiveFrom?: string | null;
  effectiveTo?: string | null;
  topics: MapDetail['topics'];
};

const API_PATH = '/api/v1/admin/curriculum/maps';
const EMPTY_DRAFT: ImportDraft = {
  subjectId: '',
  title: '',
  sourceDocument: '',
  sourceUrl: '',
  sourceDocumentVersion: '',
  rightsBasis: '',
  effectiveFrom: null,
  effectiveTo: null,
  topics: []
};

async function responseError(response: Response): Promise<string> {
  const body: unknown = await response.json().catch(() => null);
  if (body && typeof body === 'object' && 'message' in body && typeof body.message === 'string') {
    return body.message;
  }
  return `Request failed (HTTP ${response.status}).`;
}

export default function CurriculumFrameworks() {
  const [maps, setMaps] = useState<MapSummary[]>([]);
  const [subjects, setSubjects] = useState<SubjectOption[]>([]);
  const [coverage, setCoverage] = useState<CoverageSummary[]>([]);
  const [draftJson, setDraftJson] = useState(JSON.stringify(EMPTY_DRAFT, null, 2));
  const [extractionSubjectId, setExtractionSubjectId] = useState('');
  const [sourceTitle, setSourceTitle] = useState('');
  const [sourceDocument, setSourceDocument] = useState('');
  const [sourceVersion, setSourceVersion] = useState('');
  const [sourceUrl, setSourceUrl] = useState('');
  const [rightsBasis, setRightsBasis] = useState('');
  const [sourceText, setSourceText] = useState('');
  const [rightsConfirmed, setRightsConfirmed] = useState(false);
  const [editingMapId, setEditingMapId] = useState<string | null>(null);
  const [inspectedMap, setInspectedMap] = useState<MapDetail | null>(null);
  const [selectedSubjectId, setSelectedSubjectId] = useState('');
  const [reviewNotes, setReviewNotes] = useState('');
  const [sourceVerified, setSourceVerified] = useState(false);
  const [contentVerified, setContentVerified] = useState(false);
  const [loading, setLoading] = useState(true);
  const [coverageLoading, setCoverageLoading] = useState(true);
  const [subjectsLoading, setSubjectsLoading] = useState(true);
  const [busy, setBusy] = useState(false);
  const [mapError, setMapError] = useState<string | null>(null);
  const [subjectsError, setSubjectsError] = useState<string | null>(null);
  const [coverageError, setCoverageError] = useState<string | null>(null);

  const loadMaps = useCallback(async () => {
    setLoading(true);
    setMapError(null);
    try {
      const response = await apiFetch(apiUrl(API_PATH));
      if (!response.ok) throw new Error(await responseError(response));
      setMaps(await response.json() as MapSummary[]);
    } catch (loadError) {
      const message = loadError instanceof Error ? loadError.message : 'Could not load curriculum maps.';
      setMapError(message);
    } finally {
      setLoading(false);
    }
  }, []);

  const loadSubjects = useCallback(async () => {
    setSubjectsLoading(true);
    setSubjectsError(null);
    try {
      const response = await apiFetch(apiUrl(`${API_PATH}/subjects`));
      if (!response.ok) throw new Error(await responseError(response));
      setSubjects(await response.json() as SubjectOption[]);
    } catch (loadError) {
      const message = loadError instanceof Error ? loadError.message : 'Could not load approved CAPS subjects.';
      setSubjectsError(message);
    } finally {
      setSubjectsLoading(false);
    }
  }, []);

  const loadCoverage = useCallback(async () => {
    setCoverageLoading(true);
    setCoverageError(null);
    try {
      const response = await apiFetch(apiUrl(`${API_PATH}/coverage`));
      if (!response.ok) throw new Error(await responseError(response));
      setCoverage(await response.json() as CoverageSummary[]);
    } catch (loadError) {
      const message = loadError instanceof Error ? loadError.message : 'Could not load curriculum coverage.';
      setCoverageError(message);
    } finally {
      setCoverageLoading(false);
    }
  }, []);

  useEffect(() => {
    void loadMaps();
    void loadSubjects();
    void loadCoverage();
  }, [loadCoverage, loadMaps, loadSubjects]);

  const saveDraft = async () => {
    setBusy(true);
    try {
      const parsed = JSON.parse(draftJson) as ImportDraft;
      parsed.subjectId = selectedSubjectId || parsed.subjectId;
      if (!parsed.subjectId) throw new Error('Choose an approved CAPS subject before importing a map.');
      const response = await apiFetch(apiUrl(editingMapId ? `${API_PATH}/${editingMapId}` : API_PATH), {
        method: editingMapId ? 'PUT' : 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(parsed)
      });
      if (!response.ok) throw new Error(await responseError(response));
      toast.success(editingMapId ? 'Map draft updated.' : 'Map imported as a draft.');
      setDraftJson(JSON.stringify(EMPTY_DRAFT, null, 2));
      setEditingMapId(null);
      setSelectedSubjectId('');
      await Promise.all([loadMaps(), loadCoverage()]);
    } catch (saveError) {
      const message = saveError instanceof Error ? saveError.message : 'Could not save this map.';
      toast.error(message);
    } finally {
      setBusy(false);
    }
  };

  const extractCandidate = async () => {
    setBusy(true);
    try {
      if (sourceText.length > 100_000) {
        throw new Error('Source text must not exceed 100,000 characters.');
      }
      const response = await apiFetch(apiUrl(`${API_PATH}/extract`), {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          subjectId: extractionSubjectId,
          title: sourceTitle,
          sourceDocument,
          sourceDocumentVersion: sourceVersion,
          sourceUrl,
          rightsBasis,
          rightsConfirmed,
          sourceText
        })
      });
      if (!response.ok) throw new Error(await responseError(response));
      const candidate = await response.json() as MapDetail;
      setInspectedMap(candidate);
      setReviewNotes('');
      setSourceVerified(false);
      setContentVerified(false);
      toast.success('Extraction saved as a candidate. Verify its source and content before approval.');
      await Promise.all([loadMaps(), loadCoverage()]);
    } catch (extractError) {
      toast.error(extractError instanceof Error ? extractError.message : 'Could not extract a curriculum candidate.');
    } finally {
      setBusy(false);
    }
  };

  const editDraft = async (mapId: string) => {
    setBusy(true);
    try {
      const response = await apiFetch(apiUrl(`${API_PATH}/${mapId}`));
      if (!response.ok) throw new Error(await responseError(response));
      const map = await response.json() as MapDetail;
      const editable: ImportDraft = {
        subjectId: map.subjectId,
        title: map.title,
        sourceDocument: map.sourceDocument,
        sourceUrl: map.sourceUrl,
        sourceDocumentVersion: map.sourceDocumentVersion,
        rightsBasis: map.rightsBasis,
        effectiveFrom: map.effectiveFrom,
        effectiveTo: map.effectiveTo,
        topics: map.topics
      };
      setDraftJson(JSON.stringify(editable, null, 2));
      setEditingMapId(mapId);
      setSelectedSubjectId(map.subjectId);
      setInspectedMap(null);
      window.scrollTo({ top: 0, behavior: 'smooth' });
    } catch (editError) {
      toast.error(editError instanceof Error ? editError.message : 'Could not load map draft.');
    } finally {
      setBusy(false);
    }
  };

  const inspectMap = async (mapId: string) => {
    setBusy(true);
    try {
      const response = await apiFetch(apiUrl(`${API_PATH}/${mapId}`));
      if (!response.ok) throw new Error(await responseError(response));
      setInspectedMap(await response.json() as MapDetail);
      setReviewNotes('');
      setSourceVerified(false);
      setContentVerified(false);
    } catch (inspectError) {
      toast.error(inspectError instanceof Error ? inspectError.message : 'Could not load map content.');
    } finally {
      setBusy(false);
    }
  };

  const runMapAction = async (
    mapId: string,
    action: 'submit' | 'review',
    body?: { decision: string; notes: string; sourceVerified: boolean; contentVerified: boolean; contentFingerprint: string }
  ) => {
    setBusy(true);
    try {
      const response = await apiFetch(apiUrl(`${API_PATH}/${mapId}/${action}`), {
        method: 'POST',
        ...(body ? {
          headers: { 'Content-Type': 'application/json' },
          body: JSON.stringify(body)
        } : {})
      });
      if (!response.ok) throw new Error(await responseError(response));
      toast.success(action === 'submit' ? 'Map submitted for independent review.' : `Map ${body?.decision === 'APPROVE' ? 'approved' : 'rejected'}.`);
      if (action === 'review') {
        setInspectedMap(null);
        setReviewNotes('');
        setSourceVerified(false);
        setContentVerified(false);
      }
      await Promise.all([loadMaps(), loadCoverage()]);
    } catch (actionError) {
      toast.error(actionError instanceof Error ? actionError.message : 'Could not update map status.');
    } finally {
      setBusy(false);
    }
  };

  const review = (mapId: string, decision: 'APPROVE' | 'REJECT') => {
    if (inspectedMap?.learningMapId !== mapId) {
      toast.error('Inspect the current map content before reviewing it.');
      return;
    }
    if (decision === 'APPROVE' && (!sourceVerified || !contentVerified)) {
      toast.error('Confirm that both the official source and its topic/outcome content were checked.');
      return;
    }
    void runMapAction(mapId, 'review', {
      decision,
      notes: reviewNotes,
      sourceVerified,
      contentVerified,
      contentFingerprint: inspectedMap.contentFingerprint
    });
  };

  return (
    <div className="space-y-6">
      <header>
        <h2 className="text-2xl font-bold tracking-tight text-[#11152B]">CAPS Learning Map Governance</h2>
        <p className="mt-1 text-sm text-slate-600">
          Import DBE-sourced maps as drafts, submit them for independent review, and approve only verified topics and outcomes.
        </p>
      </header>

      <Card>
        <CardHeader>
          <CardTitle>{editingMapId ? 'Edit map draft' : 'Import a map draft'}</CardTitle>
          <CardDescription>
            The subject must already be an approved CAPS subject. Sources must use HTTPS on education.gov.za.
            Imports stay unavailable to learner workflows until approved by a different administrator.
          </CardDescription>
        </CardHeader>
        <CardContent className="space-y-4">
          <div className="space-y-2">
            <Label htmlFor="curriculum-map-subject">Approved CAPS subject</Label>
            <select
              id="curriculum-map-subject"
              value={selectedSubjectId}
              disabled={busy || subjectsLoading || Boolean(editingMapId)}
              onChange={(event) => setSelectedSubjectId(event.target.value)}
              className="h-10 w-full rounded-md border border-slate-300 bg-white px-3 text-sm"
            >
              <option value="">{subjectsLoading ? 'Loading approved subjects…' : 'Choose grade and subject'}</option>
              {subjects.map((subject) => (
                <option key={subject.subjectId} value={subject.subjectId}>
                  Grade {subject.grade} · {subject.subjectName} · {subject.curriculumVersion}
                </option>
              ))}
            </select>
            {subjects.length === 0 && !subjectsLoading && (
              <p className="text-xs text-amber-700">No approved CAPS subjects are available to map.</p>
            )}
            {subjectsError && <p role="alert" className="text-xs text-red-700">{subjectsError}</p>}
          </div>
          <div className="space-y-2">
            <Label htmlFor="curriculum-map-json">Map JSON</Label>
            <textarea
              id="curriculum-map-json"
              value={draftJson}
              onChange={(event) => setDraftJson(event.target.value)}
              spellCheck={false}
              className="min-h-72 w-full rounded-md border border-slate-300 bg-white p-3 font-mono text-xs"
              aria-describedby="curriculum-map-json-help"
            />
            <p id="curriculum-map-json-help" className="text-xs text-slate-500">
              Each topic must include at least one outcome with a unique outcomeCode and a cognitiveLevel
              (REMEMBER, UNDERSTANDING, APPLYING, ANALYSING, EVALUATING, or CREATING). Include sourceDocumentVersion
              and rightsBasis metadata; evidence is required before approval.
            </p>
          </div>
          <div className="flex flex-wrap gap-2">
            <Button disabled={busy} onClick={() => void saveDraft()}>
              {busy && <Loader2 className="mr-2 h-4 w-4 animate-spin" />}
              {editingMapId ? 'Save draft changes' : 'Import as draft'}
            </Button>
            {editingMapId && (
              <Button
                type="button"
                variant="outline"
                disabled={busy}
                onClick={() => {
                  setEditingMapId(null);
                  setSelectedSubjectId('');
                  setDraftJson(JSON.stringify(EMPTY_DRAFT, null, 2));
                }}
              >
                Cancel edit
              </Button>
            )}
          </div>
        </CardContent>
      </Card>

      <Card>
        <CardHeader>
          <CardTitle>Extract a source-backed candidate</CardTitle>
          <CardDescription>
            Supply text from an official DBE source. AI output is an unapproved candidate; educators must verify its evidence and content independently.
          </CardDescription>
        </CardHeader>
        <CardContent className="space-y-4">
          <div className="space-y-2">
            <Label htmlFor="extraction-subject">Approved CAPS subject</Label>
            <select
              id="extraction-subject"
              value={extractionSubjectId}
              disabled={busy || subjectsLoading}
              onChange={(event) => setExtractionSubjectId(event.target.value)}
              className="h-10 w-full rounded-md border border-slate-300 bg-white px-3 text-sm"
            >
              <option value="">{subjectsLoading ? 'Loading approved subjects…' : 'Choose grade and subject'}</option>
              {subjects.map((subject) => (
                <option key={subject.subjectId} value={subject.subjectId}>
                  Grade {subject.grade} · {subject.subjectName} · {subject.curriculumVersion}
                </option>
              ))}
            </select>
          </div>
          <div className="grid gap-4 md:grid-cols-2">
            <div className="space-y-2">
              <Label htmlFor="source-title">Candidate map title</Label>
              <Input id="source-title" maxLength={180} value={sourceTitle} onChange={(event) => setSourceTitle(event.target.value)} />
            </div>
            <div className="space-y-2">
              <Label htmlFor="source-document">Source document name</Label>
              <Input id="source-document" maxLength={300} value={sourceDocument} onChange={(event) => setSourceDocument(event.target.value)} />
            </div>
            <div className="space-y-2">
              <Label htmlFor="source-version">Document version or publication date</Label>
              <Input id="source-version" maxLength={80} value={sourceVersion} onChange={(event) => setSourceVersion(event.target.value)} />
            </div>
            <div className="space-y-2">
              <Label htmlFor="source-url">Official DBE HTTPS source URL</Label>
              <Input id="source-url" type="url" value={sourceUrl} onChange={(event) => setSourceUrl(event.target.value)} />
            </div>
            <div className="space-y-2 md:col-span-2">
              <Label htmlFor="rights-basis">Rights basis for processing</Label>
              <Input id="rights-basis" maxLength={64} value={rightsBasis} onChange={(event) => setRightsBasis(event.target.value)} />
            </div>
          </div>
          <div className="space-y-2">
            <Label htmlFor="source-text">Source text with page or section headings</Label>
            <textarea
              id="source-text"
              value={sourceText}
              maxLength={100_000}
              onChange={(event) => setSourceText(event.target.value)}
              className="min-h-48 w-full rounded-md border border-slate-300 bg-white p-3 text-sm"
              aria-describedby="source-text-help"
            />
            <p id="source-text-help" className="text-xs text-slate-500">
              Text only, up to 100,000 characters. Include page/section markers so candidate outcomes can cite source evidence. No PDF is uploaded by this form.
            </p>
          </div>
          <div className="flex items-start gap-2">
            <input id="rights-confirmed" type="checkbox" checked={rightsConfirmed} onChange={(event) => setRightsConfirmed(event.target.checked)} />
            <Label htmlFor="rights-confirmed">I am authorised to provide this source text for processing.</Label>
          </div>
          <Button
            disabled={busy || subjectsLoading || !extractionSubjectId || !sourceTitle.trim() || !sourceDocument.trim() || !sourceVersion.trim() || !sourceUrl.trim() || !rightsBasis.trim() || !sourceText.trim() || !rightsConfirmed}
            onClick={() => void extractCandidate()}
          >
            {busy && <Loader2 className="mr-2 h-4 w-4 animate-spin" />}
            Extract candidate for review
          </Button>
        </CardContent>
      </Card>

      <section className="space-y-3" aria-labelledby="coverage-heading">
        <div className="flex items-center justify-between gap-3">
          <div>
            <h3 id="coverage-heading" className="text-lg font-semibold">CAPS map coverage</h3>
            <p className="text-sm text-slate-600">Coverage status is based on the current subject catalogue and stored map evidence; it does not imply that missing topics were inferred.</p>
          </div>
          <Button variant="outline" disabled={busy} onClick={() => void loadCoverage()}>Refresh coverage</Button>
        </div>
        {coverageError && <p role="alert" className="text-sm text-red-700">{coverageError}</p>}
        {coverageLoading && <p role="status" className="text-sm text-slate-500">Loading coverage…</p>}
        {coverage.length > 0 && (
          <>
            <p className="text-sm text-slate-600">
              {coverage.filter((item) => item.coverageStatus === 'VERIFIED').length} verified ·{' '}
              {coverage.filter((item) => item.coverageStatus === 'MISSING_MAP').length} missing maps ·{' '}
              {coverage.filter((item) => item.coverageStatus !== 'VERIFIED' && item.coverageStatus !== 'MISSING_MAP').length} requiring review or evidence
            </p>
            <div className="overflow-x-auto rounded-md border">
              <table className="w-full min-w-[700px] text-left text-sm">
                <thead className="bg-slate-50 text-xs uppercase text-slate-600">
                  <tr>
                    <th className="p-3">Grade / subject</th>
                    <th className="p-3">Curriculum version</th>
                    <th className="p-3">Status</th>
                    <th className="p-3">Topics</th>
                    <th className="p-3">Outcomes with evidence</th>
                  </tr>
                </thead>
                <tbody>
                  {coverage.map((item) => (
                    <tr key={`${item.subjectId}-${item.grade}-${item.curriculumVersion}`} className="border-t">
                      <td className="p-3">Grade {item.grade} · {item.subjectName}</td>
                      <td className="p-3">{item.curriculumVersion}</td>
                      <td className="p-3"><Badge variant={item.coverageStatus === 'VERIFIED' ? 'default' : 'outline'}>{item.coverageStatus.replaceAll('_', ' ')}</Badge></td>
                      <td className="p-3">{item.topicCount}</td>
                      <td className="p-3">{item.evidenceBackedOutcomeCount} / {item.outcomeCount}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </>
        )}
      </section>

      <Card>
        <CardHeader>
          <CardTitle className="flex items-center gap-2"><ShieldCheck className="h-5 w-5" />Review controls</CardTitle>
          <CardDescription>
            Approval is recorded in the security audit log. The submitter cannot approve their own submission.
          </CardDescription>
        </CardHeader>
        <CardContent className="space-y-3">
          <div className="flex items-start gap-2">
            <input id="source-verified" type="checkbox" disabled={!inspectedMap} checked={sourceVerified} onChange={(event) => setSourceVerified(event.target.checked)} />
            <Label htmlFor="source-verified">I checked the cited document against the official DBE source.</Label>
          </div>
          <div className="flex items-start gap-2">
            <input id="content-verified" type="checkbox" disabled={!inspectedMap} checked={contentVerified} onChange={(event) => setContentVerified(event.target.checked)} />
            <Label htmlFor="content-verified">I checked the map’s topics, outcomes, and cognitive levels against that source.</Label>
          </div>
          <div className="space-y-2">
            <Label htmlFor="review-notes">Review notes</Label>
            <Input
              id="review-notes"
              maxLength={800}
              disabled={!inspectedMap}
              value={reviewNotes}
              onChange={(event) => setReviewNotes(event.target.value)}
              placeholder="Record what was checked or what needs correction"
            />
          </div>
        </CardContent>
      </Card>

      <section className="space-y-3" aria-labelledby="maps-heading">
        <div className="flex items-center justify-between gap-3">
          <h3 id="maps-heading" className="text-lg font-semibold">Map records</h3>
          <Button variant="outline" disabled={loading || busy} onClick={() => void loadMaps()}>Refresh</Button>
        </div>
        {mapError && (
          <div role="alert" className="flex items-center gap-2 rounded-md border border-red-200 bg-red-50 p-3 text-sm text-red-800">
            <AlertCircle className="h-4 w-4 shrink-0" />{mapError}
          </div>
        )}
        {loading ? (
          <p role="status" className="text-sm text-slate-500">Loading curriculum maps…</p>
        ) : maps.length === 0 ? (
          <p className="rounded-md border border-dashed p-6 text-center text-sm text-slate-500">No map records have been imported.</p>
        ) : (
          <div className="space-y-3">
            {maps.map((map) => (
              <Card key={map.learningMapId}>
                <CardContent className="flex flex-col gap-4 p-4 md:flex-row md:items-center md:justify-between">
                  <div className="space-y-1">
                    <div className="flex flex-wrap items-center gap-2">
                      <GraduationCap className="h-4 w-4 text-violet-700" />
                      <strong>{map.subjectName} · Grade {map.grade}</strong>
                      <Badge variant={map.status === 'APPROVED_FOR_USE' ? 'default' : 'outline'}>{map.status}</Badge>
                    </div>
                    <p className="text-sm">{map.title} · {map.curriculumVersion}</p>
                    <p className="text-xs text-slate-500">
                      {map.topicCount} topics · {map.outcomeCount} outcomes · {map.sourceDocument}
                    </p>
                  </div>
                  <div className="flex flex-wrap gap-2">
                    {(map.status === 'DRAFT' || map.status === 'REJECTED') && (
                      <>
                        <Button size="sm" variant="outline" disabled={busy} onClick={() => void editDraft(map.learningMapId)}>
                          <Pencil className="mr-1 h-4 w-4" />Edit
                        </Button>
                        <Button size="sm" disabled={busy} onClick={() => void runMapAction(map.learningMapId, 'submit')}>
                          <Send className="mr-1 h-4 w-4" />Submit
                        </Button>
                      </>
                    )}
                    {map.status === 'PENDING_VERIFICATION' && (
                      <Button size="sm" variant="outline" disabled={busy} onClick={() => void inspectMap(map.learningMapId)}>
                        <ShieldCheck className="mr-1 h-4 w-4" />
                        {inspectedMap?.learningMapId === map.learningMapId ? 'Reload inspected map' : 'Inspect for review'}
                      </Button>
                    )}
                    {map.status === 'PENDING_VERIFICATION' && inspectedMap?.learningMapId === map.learningMapId && (
                      <>
                        <Button size="sm" disabled={busy || !reviewNotes.trim()} onClick={() => review(map.learningMapId, 'APPROVE')}>
                          <CheckCircle2 className="mr-1 h-4 w-4" />Approve
                        </Button>
                        <Button size="sm" variant="destructive" disabled={busy || !reviewNotes.trim()} onClick={() => review(map.learningMapId, 'REJECT')}>
                          <XCircle className="mr-1 h-4 w-4" />Reject
                        </Button>
                      </>
                    )}
                  </div>
                </CardContent>
              </Card>
            ))}
          </div>
        )}
        {inspectedMap && (
          <Card>
            <CardHeader>
              <CardTitle>{inspectedMap.subjectName} · Grade {inspectedMap.grade} — {inspectedMap.title}</CardTitle>
              <CardDescription>
                Source: {inspectedMap.sourceAuthority} · {inspectedMap.sourceDocument} ·{' '}
                <a className="underline" href={inspectedMap.sourceUrl} target="_blank" rel="noopener noreferrer">Open cited source</a>
                <br />Version: {inspectedMap.sourceDocumentVersion} · Rights basis: {inspectedMap.rightsBasis}
                <br />Extracted: {inspectedMap.extractionProvider} / {inspectedMap.extractionModel} · {inspectedMap.extractedAtUtc ?? 'not extracted'}
              </CardDescription>
            </CardHeader>
            <CardContent className="space-y-4">
              {inspectedMap.topics.map((topic, index) => (
                <article key={`${topic.sortOrder}-${topic.title}`} className="rounded-md border p-3">
                  <h4 className="font-semibold">{topic.sortOrder}. {topic.title}</h4>
                  {topic.description && <p className="mt-1 text-sm text-slate-600">{topic.description}</p>}
                  <ul className="mt-3 space-y-2">
                    {topic.outcomes.map((outcome) => (
                      <li key={`${outcome.outcomeCode}-${outcome.sortOrder}`} className="text-sm">
                        <span className="font-medium">{outcome.outcomeCode} · {outcome.cognitiveLevel}:</span> {outcome.description}
                        <p className="text-xs text-slate-500">
                          Evidence: {outcome.evidenceReference || 'not recorded'}
                          {outcome.extractionConfidence !== null && ` · Extraction confidence: ${Math.round(outcome.extractionConfidence * 100)}%`}
                        </p>
                      </li>
                    ))}
                  </ul>
                  {index === inspectedMap.topics.length - 1 && <span className="sr-only">End of map content</span>}
                </article>
              ))}
              <p className="break-all font-mono text-xs text-slate-500">
                Review fingerprint: {inspectedMap.contentFingerprint}
              </p>
              <p className="break-all font-mono text-xs text-slate-500">
                Source SHA-256: {inspectedMap.sourceContentSha256}
              </p>
            </CardContent>
          </Card>
        )}
      </section>
    </div>
  );
}
