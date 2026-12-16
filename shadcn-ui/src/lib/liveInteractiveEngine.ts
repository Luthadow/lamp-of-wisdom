// Nkanyezi Lamp™ — Advanced Interactive Classroom & Collaborative Learning Engine (Phase 4)

export interface WhiteboardStroke {
  id: string;
  pageId: number;
  tool: 'pen' | 'highlighter' | 'eraser' | 'shape' | 'text' | 'equation';
  color: string;
  size: number;
  points: Array<{ x: number; y: number }>;
  textValue?: string;
  equationData?: string;
  authorId: string;
}

export interface ClassroomPoll {
  pollId: string;
  question: string;
  options: string[];
  active: boolean;
  responses: Record<string, number>; // optionIndex -> count
}

export interface ClassroomQuizQuestion {
  questionId: string;
  questionText: string;
  options: string[];
  correctOptionIndex: number;
  explanation: string;
}

export class LiveInteractiveEngine {
  private static instance: LiveInteractiveEngine;
  private whiteboardStrokes: Map<string, WhiteboardStroke[]> = new Map();
  private activePolls: Map<string, ClassroomPoll> = new Map();

  static getInstance(): LiveInteractiveEngine {
    if (!LiveInteractiveEngine.instance) {
      LiveInteractiveEngine.instance = new LiveInteractiveEngine();
    }
    return LiveInteractiveEngine.instance;
  }

  /**
   * Adds a collaborative whiteboard stroke or equation in real time
   */
  addWhiteboardStroke(sessionId: string, stroke: Omit<WhiteboardStroke, 'id'>): WhiteboardStroke {
    const strokes = this.whiteboardStrokes.get(sessionId) || [];
    const newStroke: WhiteboardStroke = {
      ...stroke,
      id: `stroke_${Date.now()}_${Math.random().toString(36).substr(2, 5)}`
    };
    strokes.push(newStroke);
    this.whiteboardStrokes.set(sessionId, strokes);
    return newStroke;
  }

  getWhiteboardStrokes(sessionId: string): WhiteboardStroke[] {
    return this.whiteboardStrokes.get(sessionId) || [];
  }

  clearWhiteboard(sessionId: string): void {
    this.whiteboardStrokes.set(sessionId, []);
  }

  /**
   * Creates and launches an interactive live poll
   */
  createPoll(sessionId: string, question: string, options: string[]): ClassroomPoll {
    const pollId = `poll_${Date.now()}`;
    const poll: ClassroomPoll = {
      pollId,
      question,
      options,
      active: true,
      responses: options.reduce((acc, _, idx) => ({ ...acc, [idx]: 0 }), {})
    };
    this.activePolls.set(sessionId, poll);
    return poll;
  }

  submitPollResponse(sessionId: string, optionIndex: number): boolean {
    const poll = this.activePolls.get(sessionId);
    if (!poll || !poll.active) return false;
    if (poll.responses[optionIndex] !== undefined) {
      poll.responses[optionIndex] += 1;
      return true;
    }
    return false;
  }
}

export const liveInteractiveEngine = LiveInteractiveEngine.getInstance();
