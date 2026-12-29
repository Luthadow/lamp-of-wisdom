import assert from 'node:assert/strict';
import test from 'node:test';
import { ApsRequestLifecycle } from '../src/lib/apsRequestLifecycle.ts';

test('a learner result is cleared on logout and cannot be shown to another learner', () => {
  const lifecycle = new ApsRequestLifecycle();
  lifecycle.setSession({ learnerId: 'learner-a', version: 1 });
  const request = lifecycle.begin();

  assert.ok(request);
  assert.equal(lifecycle.complete(request, { score: 36 }), true);
  assert.deepEqual(lifecycle.snapshot.result, { score: 36 });

  lifecycle.setSession(null);
  assert.equal(lifecycle.snapshot.result, null);
  assert.equal(lifecycle.snapshot.error, null);
  assert.equal(lifecycle.snapshot.isCalculating, false);

  lifecycle.setSession({ learnerId: 'learner-b', version: 3 });
  assert.equal(lifecycle.snapshot.result, null);
});

test('a delayed response after an account switch is rejected even if abort is ignored', () => {
  const lifecycle = new ApsRequestLifecycle();
  lifecycle.setSession({ learnerId: 'learner-a', version: 1 });
  const delayedRequest = lifecycle.begin();

  assert.ok(delayedRequest);
  lifecycle.setSession({ learnerId: 'learner-b', version: 2 });
  assert.equal(delayedRequest.signal.aborted, true);
  assert.equal(lifecycle.complete(delayedRequest, { score: 36 }), false);
  assert.equal(lifecycle.snapshot.result, null);
});

test('an obsolete calculation cannot overwrite a newer calculation', () => {
  const lifecycle = new ApsRequestLifecycle();
  lifecycle.setSession({ learnerId: 'learner-a', version: 1 });
  const olderRequest = lifecycle.begin();
  const newerRequest = lifecycle.begin();

  assert.ok(olderRequest);
  assert.ok(newerRequest);
  assert.notEqual(olderRequest.requestId, newerRequest.requestId);
  assert.equal(olderRequest.signal.aborted, true);
  assert.equal(lifecycle.complete(olderRequest, { score: 30 }), false);
  assert.equal(lifecycle.complete(newerRequest, { score: 36 }), true);
  assert.deepEqual(lifecycle.snapshot.result, { score: 36 });
});

test('logout during an active calculation clears loading and rejects its eventual failure', () => {
  const lifecycle = new ApsRequestLifecycle();
  lifecycle.setSession({ learnerId: 'learner-a', version: 1 });
  const request = lifecycle.begin();

  assert.ok(request);
  assert.equal(lifecycle.snapshot.isCalculating, true);

  lifecycle.setSession(null);
  assert.equal(lifecycle.snapshot.isCalculating, false);
  assert.equal(lifecycle.fail(request, 'late failure'), false);
  assert.equal(lifecycle.snapshot.error, null);
  assert.equal(lifecycle.snapshot.result, null);
});

test('a new auth session for the same learner invalidates the previous session request', () => {
  const lifecycle = new ApsRequestLifecycle();
  lifecycle.setSession({ learnerId: 'learner-a', version: 1 });
  const request = lifecycle.begin();

  assert.ok(request);
  lifecycle.setSession({ learnerId: 'learner-a', version: 2 });
  assert.equal(request.signal.aborted, true);
  assert.equal(lifecycle.complete(request, { score: 36 }), false);
  assert.equal(lifecycle.snapshot.isCalculating, false);
});
