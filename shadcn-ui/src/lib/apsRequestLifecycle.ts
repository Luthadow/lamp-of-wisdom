export interface ApsRequestSession {
  learnerId: string;
  version: number;
}

export interface ApsRequestHandle extends ApsRequestSession {
  requestId: number;
  controller: AbortController;
  signal: AbortSignal;
}

export interface ApsRequestSnapshot<TResult> {
  session: ApsRequestSession | null;
  isCalculating: boolean;
  result: TResult | null;
  error: string | null;
}

function sameSession(
  left: ApsRequestSession | null,
  right: ApsRequestSession | null
): boolean {
  return left?.learnerId === right?.learnerId && left?.version === right?.version;
}

export class ApsRequestLifecycle<TResult> {
  private currentSession: ApsRequestSession | null = null;
  private requestSequence = 0;
  private activeRequest: ApsRequestHandle | null = null;
  private result: { request: ApsRequestHandle; value: TResult } | null = null;
  private error: { request: ApsRequestHandle; message: string } | null = null;

  get snapshot(): ApsRequestSnapshot<TResult> {
    const request = this.activeRequest;
    return {
      session: this.currentSession,
      isCalculating: request !== null,
      result: this.result && sameSession(this.currentSession, this.result.request)
        ? this.result.value
        : null,
      error: this.error && sameSession(this.currentSession, this.error.request)
        ? this.error.message
        : null
    };
  }

  setSession(session: ApsRequestSession | null): void {
    if (sameSession(this.currentSession, session)) {
      return;
    }

    this.invalidate();
    this.currentSession = session;
  }

  begin(): ApsRequestHandle | null {
    if (!this.currentSession) {
      return null;
    }

    this.activeRequest?.controller.abort();
    const controller = new AbortController();
    const request: ApsRequestHandle = {
      ...this.currentSession,
      requestId: ++this.requestSequence,
      controller,
      signal: controller.signal
    };
    this.activeRequest = request;
    this.result = null;
    this.error = null;
    return request;
  }

  isCurrent(request: ApsRequestHandle): boolean {
    return this.activeRequest === request &&
      !request.signal.aborted &&
      sameSession(this.currentSession, request);
  }

  complete(request: ApsRequestHandle, result: TResult): boolean {
    if (!this.isCurrent(request)) {
      return false;
    }

    this.activeRequest = null;
    this.result = { request, value: result };
    this.error = null;
    return true;
  }

  fail(request: ApsRequestHandle, message: string): boolean {
    if (!this.isCurrent(request)) {
      return false;
    }

    this.activeRequest = null;
    this.result = null;
    this.error = { request, message };
    return true;
  }

  invalidate(): void {
    this.requestSequence += 1;
    this.activeRequest?.controller.abort();
    this.activeRequest = null;
    this.result = null;
    this.error = null;
  }
}
