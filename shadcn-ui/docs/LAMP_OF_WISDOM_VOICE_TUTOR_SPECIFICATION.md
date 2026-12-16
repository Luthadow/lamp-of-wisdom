# LAMP OF WISDOM™ — ADVANCED CONVERSATIONAL AI VOICE TUTOR

> Adapted from the Nkanyezi Lamp™ specification. Product identity now refers to
> **Lamp Of Wisdom™**.

## MANDATORY PRODUCT REQUIREMENT

Develop an advanced AI-powered conversational Voice Tutor as a core capability of the Lamp Of Wisdom Learning Intelligence Engine.

This must NOT be a Siri-style command-and-response assistant.

It must NOT rely on predefined voice commands, fixed conversational scripts, keyword matching, prerecorded answers or rigid decision trees as its primary intelligence.

The system must use advanced AI models capable of natural language understanding, contextual reasoning, conversation management, adaptive teaching and natural speech generation.

The AI must respond according to the user's actual request, context and preferred teaching approach rather than forcing every interaction into predefined programming responses.

## 1. INTELLIGENCE ARCHITECTURE

Implement a dedicated conversational AI orchestration service.

It must support:

- Advanced language-model reasoning.
- Natural speech understanding.
- Context-aware conversation.
- Dynamic response generation.
- Natural voice synthesis.
- Multilingual conversation.
- Curriculum-aware academic support.
- Personalised learning.
- Follow-up questions.
- Context retention.
- Appropriate tool invocation.
- Conversation interruption and recovery.

Do not hardcode conversational answers.

Use configurable AI model providers through a secure provider abstraction so the platform can support different advanced AI models without rebuilding the Android applications.

Evaluate suitable real-time voice models and speech services based on conversational quality, latency, language coverage, reliability, cost and data protection.

Do not assume that ordinary speech-to-text combined with prerecorded or template-based responses satisfies this requirement.

## 2. NATURAL CONVERSATION

The tutor must:

- Understand natural spoken language.
- Interpret questions even when phrased informally.
- Understand follow-up questions.
- Remember the current conversation context.
- Recognise when a user changes topics.
- Ask clarifying questions when necessary.
- Provide relevant explanations.
- Handle interruptions.
- Allow users to correct themselves.
- Adapt its response length and complexity.
- Avoid repeating unnecessary introductory statements.

The conversation must feel natural rather than like operating a telephone menu.

## 3. USER-DIRECTED RESPONSE BEHAVIOUR

The AI must prioritise the user's explicit request.

Examples:

User: "Explain this in simple language."
Expected: Simplify the explanation.

User: "Give me a university-level explanation."
Expected: Increase technical depth.

User: "Do not give me the answer. Guide me."
Expected: Use guided questioning and hints.

User: "Just give me the answer."
Expected: Give a direct answer when appropriate.

User: "Teach me in Setswana."
Expected: Respond in Setswana when the selected model supports the language adequately.

User: "Give me a challenging test."
Expected: Generate an appropriately difficult assessment.

These are examples of natural language requests, not a list of hardcoded commands.

The AI must infer the desired response behaviour dynamically.

## 4. ADAPTIVE TEACHING INTELLIGENCE

Develop teaching intelligence that can:

- Explain concepts at different educational levels.
- Provide step-by-step demonstrations.
- Use real-life examples.
- Compare alternative methods.
- Identify misconceptions from learner responses.
- Change teaching strategies when the learner struggles.
- Generate practice exercises.
- Provide hints.
- Evaluate learner understanding.
- Ask questions to test comprehension.
- Summarise lessons.
- Continue from previous learning sessions.

Do not assume that a learner understands something merely because the AI has explained it.

Use evidence from responses, exercises and interactions to estimate understanding.

## 5. ADVANCED VOICE EXPERIENCE

Implement a natural voice conversation interface.

Required capabilities:

- Real-time or near-real-time speech interaction.
- Natural-sounding speech.
- Low-latency responses.
- Voice activity detection.
- Streaming responses where supported.
- Barge-in and interruption support.
- Conversation continuation.
- Microphone permission handling.
- Clear listening, thinking and speaking states.
- Text transcript alongside voice.
- Optional text-only mode.
- Voice and language preferences.
- Graceful fallback when connectivity or voice services fail.

Do not use robotic system voices as the default experience.

Provide configurable voice options where the chosen provider permits them.

Do not clone real people's voices without appropriate explicit authorisation.

## 6. MULTILINGUAL INTELLIGENCE

Design multilingual support for:

- English.
- Setswana.
- isiZulu.
- isiXhosa.
- Sesotho.
- Sepedi.
- Xitsonga.
- siSwati.
- Tshivenda.
- Afrikaans.
- Additional languages through the model-provider architecture.

Do not claim full language support until speech recognition, reasoning and speech synthesis have been tested for that language.

Support natural language switching within a conversation where technically supported.

## 7. ACADEMIC INTELLIGENCE INTEGRATION

Integrate the Voice Tutor with:

- Global Curriculum Intelligence Engine.
- Learner academic profile.
- Grade and subject information.
- Learning objectives.
- Learning Intelligence Engine.
- SymPy mathematical verification.
- Question Generator.
- Photo Solver.
- Examination Engine.
- Teaching Strategy Engine.
- Learning activity records.

The AI should use authorised curriculum and learner context to provide relevant academic explanations.

It must distinguish between:
- AI-generated explanations.
- Retrieved curriculum information.
- Mathematically verified results.
- Official teacher-approved academic results.

Never fabricate curriculum references, marks or verified answers.

## 8. VISUAL AND MULTIMODAL INTELLIGENCE

Allow users to combine voice with:

- Uploaded photographs.
- Mathematical problems.
- Diagrams.
- Charts.
- Examination papers.
- Documents.
- Learning resources.

Example:

Learner uploads a photograph and asks:

"Can you explain how to solve question three?"

The AI must analyse the relevant image, identify the question, explain the solution and respond naturally through voice and text.

## 9. CONVERSATION MEMORY

Support:
- Current conversation context.
- Relevant previous learning sessions.
- Learner learning preferences.
- Completed lessons.
- Areas requiring further practice.
- Relevant misconceptions.
- Learning objectives.

Apply privacy, retention and consent controls.

Do not retain every voice recording indefinitely.

Provide appropriate controls for conversation history and personalisation.

## 10. VOICE TUTOR USER INTERFACE

Create a premium conversational learning interface.

Include:
- Central animated voice activity visualisation.
- Listening indicator.
- Thinking indicator.
- Speaking indicator.
- Live transcript.
- Text input.
- Microphone control.
- Conversation history.
- Interrupt button.
- End session control.
- Language selection.
- Voice selection.
- Learning context indicator.

The visual experience must feel like interacting with an advanced AI tutor, not a basic voice-command application.

## 11. TECHNICAL INTEGRATION

Android:
- Kotlin.
- Jetpack Compose.
- Secure microphone permission management.
- Streaming audio support.
- Network interruption recovery.
- Background and lifecycle management.
- Appropriate audio session handling.

Backend:
- ASP.NET Core remains the authoritative authentication and permission gateway.
- FastAPI provides specialised AI orchestration and academic processing.
- AI provider credentials remain server-side.
- Secure service-to-service authentication.
- Usage monitoring and cost controls.
- Conversation and processing observability.

Do not expose model-provider API keys in Android or React applications.

## 12. QUALITY AND ACCEPTANCE TESTS

Test:

- Open-ended conversation.
- Unscripted questions.
- Follow-up questions.
- Context retention.
- Topic changes.
- User interruptions.
- Direct-answer requests.
- Guided-teaching requests.
- Multilingual conversations.
- Mathematical reasoning.
- Incorrect learner assumptions.
- Uploaded image questions.
- Slow network connections.
- Audio service failures.
- Conversation recovery.
- Privacy and access controls.

A scripted demonstration alone is not sufficient.

Use unseen questions and varied natural speech to evaluate genuine conversational ability.

Measure:
- Response latency.
- Speech recognition accuracy.
- Answer relevance.
- Context consistency.
- Mathematical correctness.
- Language quality.
- Interruption handling.
- User satisfaction.
- Operational cost.

## 13. DEFINITION OF DONE

The Voice Tutor is complete only when a learner can start a conversation, ask an unrestricted question, receive a contextually appropriate AI-generated response, interrupt the AI, change their preferred explanation style, continue the discussion and receive a natural spoken response.

It must behave as an advanced AI tutor rather than a programmed voice-command assistant.

This requirement is mandatory across the Lamp Of Wisdom ecosystem.
