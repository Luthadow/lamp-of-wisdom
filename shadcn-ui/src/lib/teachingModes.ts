import { User } from '@/types';

export type TeachingMode = 'lecture' | 'socratic' | 'exam_prep' | 'motivation' | 'multilingual';

export interface TeachingContext {
  mode: TeachingMode;
  subject: string;
  topic: string;
  language?: string;
  userLevel: string;
  userName: string;
}

export class AdaptiveTeacher {
  private context: TeachingContext;

  constructor(context: TeachingContext) {
    this.context = context;
  }

  generateResponse(userInput: string, intent: string): string {
    switch (this.context.mode) {
      case 'lecture':
        return this.lectureMode(userInput, intent);
      case 'socratic':
        return this.socraticMode(userInput, intent);
      case 'exam_prep':
        return this.examPrepMode(userInput, intent);
      case 'motivation':
        return this.motivationMode(userInput, intent);
      case 'multilingual':
        return this.multilingualMode(userInput, intent);
      default:
        return this.lectureMode(userInput, intent);
    }
  }

  private lectureMode(userInput: string, intent: string): string {
    const input = userInput.toLowerCase();
    
    if (input.includes('photosynthesis')) {
      return `📚 **Lecture: Photosynthesis** 

Good ${this.getTimeOfDay()}, ${this.context.userName}! Let me explain photosynthesis as your teacher would in class.

**What is Photosynthesis?**
Photosynthesis is the process by which green plants make their own food using sunlight, water, and carbon dioxide.

**The Equation:**
6CO₂ + 6H₂O + light energy → C₆H₁₂O₆ + 6O₂

**Step-by-Step Process:**

**1. Light Absorption** 
- Chlorophyll in leaves captures sunlight
- This happens in structures called chloroplasts

**2. Water Uptake**
- Roots absorb water from the soil
- Water travels up through the stem to leaves

**3. Carbon Dioxide Entry**
- CO₂ enters through tiny pores called stomata
- Found on the underside of leaves

**4. Glucose Production**
- All these combine to make glucose (plant sugar)
- Oxygen is released as a byproduct

**Why It Matters:**
- Plants get energy to grow
- Animals (including humans) get oxygen to breathe
- Foundation of all food chains on Earth

**Class Activity:** Look at a leaf and identify where you think the stomata might be. What do you observe?

Any questions about this process, ${this.context.userName}?`;
    }

    if (input.includes('algebra') || input.includes('equation')) {
      return `📐 **Lecture: Solving Linear Equations**

Welcome to today's algebra lesson, ${this.context.userName}!

**Learning Objective:** By the end of this lesson, you'll solve linear equations confidently.

**What is a Linear Equation?**
An equation where the variable has a power of 1. Example: 2x + 5 = 13

**The Golden Rule:**
Whatever you do to one side, do to the other side!

**Step-by-Step Method:**

**Example: 2x + 5 = 13**

**Step 1:** Identify what's with the variable
- We have 2x + 5

**Step 2:** Remove the constant (5)
- 2x + 5 - 5 = 13 - 5
- 2x = 8

**Step 3:** Remove the coefficient (2)
- 2x ÷ 2 = 8 ÷ 2
- x = 4

**Step 4:** Check your answer
- 2(4) + 5 = 8 + 5 = 13 ✓

**Practice Problems:**
1. 3x + 7 = 22
2. 5x - 4 = 16
3. x/2 + 3 = 8

Try solving these using the same method. Show your work step by step!`;
    }

    return `📚 **Lecture Mode Active**

I'm ready to teach you about ${this.context.subject} in a structured, classroom-style format, ${this.context.userName}.

Please tell me what specific topic you'd like me to explain, and I'll deliver a comprehensive lesson with:
- Clear explanations
- Step-by-step breakdowns  
- Examples and practice problems
- Real-world applications

What would you like to learn about today?`;
  }

  private socraticMode(userInput: string, intent: string): string {
    const input = userInput.toLowerCase();

    if (input.includes('photosynthesis')) {
      return `🤔 **Socratic Method: Discovering Photosynthesis**

Excellent question, ${this.context.userName}! Instead of me just telling you, let's discover this together through questions.

**Let me ask you this:** When you look at a green plant, what do you think it needs to survive and grow?

Think about:
- What does every living thing need?
- Where might a plant get its energy from?
- Why do you think plants are green?

Take a moment to think, then tell me your ideas. There are no wrong answers - I want to understand your thinking first!

Once you share your thoughts, I'll ask you more questions to help you discover how photosynthesis actually works. 🌱`;
    }

    if (input.includes('solve') && input.includes('equation')) {
      return `🤔 **Socratic Method: Understanding Equations**

Great! You want to solve an equation, ${this.context.userName}. But first, let me ask you some questions to build your understanding:

**Question 1:** If I told you that x + 3 = 7, what do you think x could be? How did you figure that out?

**Question 2:** What if we had 2x + 3 = 7? Now what would x be? What's your reasoning?

**Question 3:** When you solved these, what did you do to both sides of the equation? Why do you think that works?

Answer these questions, and I'll guide you to discover the general method for solving any linear equation. The goal is for YOU to understand the 'why' behind each step! 🧠`;
    }

    if (input.includes('derivative') || input.includes('calculus')) {
      return `🤔 **Socratic Method: Understanding Derivatives**

Fascinating topic, ${this.context.userName}! Let's explore this concept together.

**Think about this scenario:** You're driving a car and look at your speedometer. It shows 60 mph.

**Question 1:** What does that 60 mph actually tell you about your motion?

**Question 2:** If your speedometer shows different speeds at different times, what is it measuring exactly?

**Question 3:** Now imagine you're looking at a graph of your car's position over time. How do you think the "steepness" of that graph relates to your speed?

Share your thoughts on these questions. Once I understand your thinking, I'll help you discover what derivatives really are and why they're so powerful in mathematics! 📈`;
    }

    return `🤔 **Socratic Method Active**

Perfect, ${this.context.userName}! I'm going to help you learn through guided questions rather than just giving you answers.

This method helps you:
- Think critically about concepts
- Build deeper understanding
- Remember information better
- Develop problem-solving skills

What topic would you like to explore together? I'll ask you thoughtful questions to guide your discovery of the concepts! 

Remember: I'm not looking for "right" answers immediately - I want to understand your thinking process first.`;
  }

  private examPrepMode(userInput: string, intent: string): string {
    const input = userInput.toLowerCase();

    if (input.includes('practice') || input.includes('test') || input.includes('exam')) {
      return `⏰ **EXAM PREPARATION MODE** ⏰

${this.context.userName}, I'm now your strict exam assessor. This is serious preparation time.

**EXAM CONDITIONS:**
- Timed responses required
- Strict marking criteria
- No hints during questions
- Full working must be shown
- Marks deducted for incomplete answers

**ASSESSMENT CRITERIA:**
✅ **Excellent (90-100%):** Complete, accurate, well-presented
✅ **Good (70-89%):** Mostly correct with minor errors  
✅ **Satisfactory (50-69%):** Basic understanding shown
❌ **Needs Improvement (<50%):** Significant gaps in knowledge

**SELECT YOUR EXAM FOCUS:**
1. **Mathematics** - Algebra, Geometry, Calculus
2. **English** - Literature Analysis, Essay Writing
3. **Science** - Physics, Chemistry, Biology
4. **Mixed Assessment** - Multiple subjects

**TIME LIMITS WILL BE ENFORCED**
- Multiple choice: 1 minute per question
- Short answer: 3-5 minutes per question  
- Long answer: 15-20 minutes per question

Which subject would you like to be assessed on? I will provide exam-style questions with strict time limits and detailed marking.

Are you ready to begin your assessment, ${this.context.userName}? 📝`;
    }

    if (input.includes('mathematics') || input.includes('math')) {
      return `⏰ **MATHEMATICS EXAM - SECTION A** ⏰

**CANDIDATE:** ${this.context.userName}
**TIME LIMIT:** 15 minutes for this section
**MARKS:** 20 marks total

**INSTRUCTIONS:**
- Show ALL working
- No calculators for mental math questions
- Marks awarded for method even if final answer is incorrect
- Time starts NOW

---

**QUESTION 1 (4 marks) - Time limit: 3 minutes**
Solve for x: 3x - 7 = 2x + 5

**QUESTION 2 (6 marks) - Time limit: 5 minutes**  
A rectangle has length (2x + 3) and width (x - 1).
a) Write an expression for the area (2 marks)
b) If the area is 35 square units, find x (4 marks)

**QUESTION 3 (4 marks) - Time limit: 3 minutes**
Simplify: (x² - 9)/(x - 3)

**QUESTION 4 (6 marks) - Time limit: 4 minutes**
Find the gradient of the line passing through points A(2, 5) and B(8, 17)

---

**START YOUR TIMER NOW!** ⏰

Submit your complete solutions. I will mark strictly according to exam board criteria. No partial credit for incomplete working.

Type "SUBMIT" when finished or when time expires.`;
    }

    return `⏰ **EXAM PREPARATION MODE ACTIVATED** ⏰

I am now your strict exam assessor, ${this.context.userName}.

**ASSESSMENT CONDITIONS:**
- Timed questions with strict deadlines
- Formal marking criteria applied
- No hints or help during assessment
- Complete solutions required
- Marks deducted for poor presentation

**AVAILABLE ASSESSMENTS:**
- Mathematics (Algebra, Geometry, Calculus)
- English (Literature, Essay Writing, Comprehension)
- Science (Physics, Chemistry, Biology)

Which subject would you like to be formally assessed on?

I will provide exam-standard questions with time limits and mark your responses according to official criteria.

Ready to begin your examination, candidate ${this.context.userName}? 📋`;
  }

  private motivationMode(userInput: string, intent: string): string {
    const input = userInput.toLowerCase();

    if (input.includes('stuck') || input.includes('difficult') || input.includes('hard')) {
      return `💪 **You've Got This, ${this.context.userName}!** 💪

I can hear that you're finding this challenging right now, and you know what? That's EXACTLY where real learning happens! 🌟

**Remember:**
- Every expert was once a beginner who felt stuck
- Your brain is literally growing new connections when you struggle with concepts
- The fact that you're here, trying to learn, shows incredible dedication

**Let's break this down together:**
- What specific part is feeling overwhelming?
- What have you understood so far? (I bet it's more than you think!)
- What's one small step we can take right now?

**Your Learning Superpowers:**
✨ **Persistence** - You didn't give up, you're still here!
✨ **Curiosity** - You're asking questions and seeking help
✨ **Growth Mindset** - You believe you can improve

**Confidence Boost:** Think about something you couldn't do a year ago that you can do now. You've already proven you can learn difficult things!

I believe in you completely, ${this.context.userName}. Let's tackle this one step at a time. What would feel like a good first step? 🚀`;
    }

    if (input.includes('failed') || input.includes('wrong') || input.includes('mistake')) {
      return `🌈 **Mistakes Are Your Learning Superpowers!** 🌈

${this.context.userName}, I'm actually excited that you made a mistake! Here's why:

**What Your Brain Just Did:**
🧠 Identified a gap in understanding
🧠 Created a memorable learning moment  
🧠 Prepared itself to remember the correct way forever

**Famous "Failures" Who Changed the World:**
- Einstein failed his university entrance exam
- Michael Jordan was cut from his high school basketball team
- J.K. Rowling was rejected by 12 publishers

**Your Mistake is Actually:**
✅ **Proof you're trying** (most people don't even attempt)
✅ **A learning opportunity** (now you'll remember the right way)
✅ **Evidence of courage** (you're willing to risk being wrong to learn)

**Let's Transform This Mistake:**
1. What did you learn from what happened?
2. What would you do differently next time?
3. How can we practice to make sure you've got it?

You're not failing, ${this.context.userName} - you're learning! And that makes you incredibly brave and smart. 

Ready to turn this into a victory? Let's do this together! 💫`;
    }

    return `🌟 **Your Personal Learning Cheerleader is Here!** 🌟

Hey there, amazing ${this.context.userName}! I'm so proud of you for choosing to learn and grow today! 

**What I See in You:**
💎 **Determination** - You're here, ready to learn
💎 **Intelligence** - You're asking the right questions
💎 **Potential** - There's no limit to what you can achieve

**Today's Affirmations:**
- "I am capable of understanding any concept with practice"
- "Every challenge makes my brain stronger"
- "I celebrate progress, not just perfection"

**My Promise to You:**
- I'll never judge you for not knowing something
- I'll celebrate every small victory with you
- I'll help you see how amazing you are at learning

**Confidence Building Questions:**
- What subject do you feel most confident about?
- What's something you've learned recently that you're proud of?
- What learning goal would make you feel amazing to achieve?

You've got incredible potential, ${this.context.userName}! What would you like to explore together today? I'm here to support and encourage you every step of the way! 🚀✨`;
  }

  private multilingualMode(userInput: string, intent: string): string {
    const input = userInput.toLowerCase();

    // Detect language requests
    if (input.includes('isizulu') || input.includes('zulu')) {
      if (input.includes('photosynthesis')) {
        return `🌍 **Ukufundisa nge-isiZulu: I-Photosynthesis** 🌍

Sawubona ${this.context.userName}! Ake sifunde nge-photosynthesis ngesiZulu.

**I-Photosynthesis yini?**
I-photosynthesis wuhlelo lapho izitshalo ziluhlaza zizenzela ukudla kwazo zisebenzisa ukukhanya kwelanga, amanzi, ne-carbon dioxide.

**I-equation:**
6CO₂ + 6H₂O + amandla okukhanya → C₆H₁₂O₆ + 6O₂

**Izinyathelo:**

**1. Ukuthatha Ukukhanya**
- I-chlorophyll emaqabunga ithatha ukukhanya kwelanga
- Lokhu kwenzeka ezitsheni ezibizwa nge-chloroplasts

**2. Ukuthatha Amanzi**
- Impande zithatha amanzi emhlabathini
- Amanzi ahamba ngesiqu aye emaqabungeni

**3. I-Carbon Dioxide Ingena**
- I-CO₂ ingena ngemigodi emincane ebizwa nge-stomata
- Etholakala ngaphansi kwamaqabunga

**4. Ukukhiqiza I-Glucose**
- Konke lokhu kuhlanganiswa ukuze kwenziwe i-glucose (ushukela wesitshalo)
- I-oxygen ikhishwa njengomkhiqizo

**Kungani Kubalulekile:**
- Izitshalo zithola amandla okukhula
- Izilwane (kufaka nabantu) zithola i-oxygen ukuphefumula
- Isisekelo sazo zonke izingoxo zokudla emhlabeni

Ingabe unemibuzo, ${this.context.userName}? Ngingakusiza kanjani ukuze uqonde kangcono?`;
      }

      return `🌍 **Siyakwamukela ku-isiZulu Learning Mode!** 🌍

Sawubona ${this.context.userName}! Ngiyajabula ukufundisa ngesiZulu!

**Engingakufundisa khona:**
- **I-Mathematics** (Izibalo)
- **I-Science** (Isayensi) 
- **I-English** (IsiNgisi)
- **Amanye amafundi**

**Izindlela Zokufundisa:**
- Ngizokuchazela ngesiZulu esicacile
- Ngizosebenzisa izibonelo ezisuka empilweni yansuku zonke
- Ngizokunika imisebenzi yokuzijwayeza

Yini ofuna ukuyifunda namuhla? Ngitshele ngesiZulu noma ngesiNgisi - ngiyakuqonda kokubili!

**Isibonelo:** "Ngifuna ukufunda nge-photosynthesis ngesiZulu" noma "Ngisiza nge-algebra ngesiZulu"

Ake sibone ukuthi singakusiza kanjani! 🌟`;
    }

    if (input.includes('afrikaans')) {
      if (input.includes('photosynthesis')) {
        return `🌍 **Onderrig in Afrikaans: Fotosintese** 🌍

Goeiedag ${this.context.userName}! Kom ons leer saam oor fotosintese in Afrikaans.

**Wat is Fotosintese?**
Fotosintese is die proses waardeur groen plante hul eie voedsel maak deur sonlig, water en koolstofdioksied te gebruik.

**Die Vergelyking:**
6CO₂ + 6H₂O + ligenergie → C₆H₁₂O₆ + 6O₂

**Stap-vir-Stap Proses:**

**1. Ligabsorpsie**
- Chlorofil in blare vang sonlig op
- Dit gebeur in strukture genaamd chloroplaste

**2. Wateropname**
- Wortels absorbeer water uit die grond
- Water beweeg op deur die stam na die blare

**3. Koolstofdioksied Toetrede**
- CO₂ kom in deur klein openinge genaamd stomata
- Gevind aan die onderkant van blare

**4. Glukoseproduksie**
- Al hierdie kombineer om glukose (plantsuiker) te maak
- Suurstof word vrygestel as 'n byproduk

**Waarom dit Belangrik is:**
- Plante kry energie om te groei
- Diere (insluitend mense) kry suurstof om te asem
- Grondslag van alle voedselkettings op Aarde

Het jy enige vrae oor hierdie proses, ${this.context.userName}?`;
      }

      return `🌍 **Welkom by Afrikaanse Leerwyse!** 🌍

Goeiedag ${this.context.userName}! Ek is opgewonde om jou in Afrikaans te onderrig!

**Wat ek jou kan leer:**
- **Wiskunde** (Algebra, Meetkunde, Calculus)
- **Wetenskap** (Fisika, Chemie, Biologie)
- **Engels** (Literatuur, Opstelskryf)
- **Ander vakke**

**Onderrigstyle:**
- Duidelike verduidelikings in Afrikaans
- Praktiese voorbeelde uit die werklike lewe
- Oefeninge om jou begrip te toets

Wat wil jy vandag leer? Sê vir my in Afrikaans of Engels - ek verstaan albei!

**Voorbeeld:** "Leer my fotosintese in Afrikaans" of "Help my met algebra in Afrikaans"

Kom ons begin! 🌟`;
    }

    if (input.includes('french') || input.includes('français')) {
      return `🌍 **Mode d'Enseignement Français Activé!** 🌍

Bonjour ${this.context.userName}! Je suis ravi de vous enseigner en français!

**Ce que je peux vous enseigner:**
- **Mathématiques** (Algèbre, Géométrie, Calcul)
- **Sciences** (Physique, Chimie, Biologie)
- **Anglais** (Littérature, Rédaction)
- **Autres matières**

**Styles d'enseignement:**
- Explications claires en français
- Exemples pratiques de la vie quotidienne
- Exercices pour tester votre compréhension

Que voulez-vous apprendre aujourd'hui? Dites-moi en français ou en anglais - je comprends les deux!

**Exemple:** "Enseignez-moi la photosynthèse en français" ou "Aidez-moi avec l'algèbre en français"

Commençons! 🌟`;
    }

    if (input.includes('spanish') || input.includes('español')) {
      return `🌍 **¡Modo de Enseñanza en Español Activado!** 🌍

¡Hola ${this.context.userName}! ¡Estoy emocionado de enseñarte en español!

**Lo que puedo enseñarte:**
- **Matemáticas** (Álgebra, Geometría, Cálculo)
- **Ciencias** (Física, Química, Biología)
- **Inglés** (Literatura, Escritura de ensayos)
- **Otras materias**

**Estilos de enseñanza:**
- Explicaciones claras en español
- Ejemplos prácticos de la vida real
- Ejercicios para probar tu comprensión

¿Qué quieres aprender hoy? ¡Dímelo en español o inglés - entiendo ambos!

**Ejemplo:** "Enséñame fotosíntesis en español" o "Ayúdame con álgebra en español"

¡Empecemos! 🌟`;
    }

    return `🌍 **Multilingual Teaching Mode Active!** 🌍

Hello ${this.context.userName}! I can teach you in multiple languages to help you learn better!

**Available Languages:**
- **English** - Full teaching in English
- **isiZulu** - "Ngifuna ukufunda nge-photosynthesis ngesiZulu"
- **Afrikaans** - "Leer my fotosintese in Afrikaans"  
- **Français** - "Enseignez-moi en français"
- **Español** - "Enséñame en español"

**How to Use:**
Simply say what you want to learn and in which language!

**Examples:**
- "Teach me photosynthesis in isiZulu"
- "Help me with algebra in Afrikaans"
- "Explain calculus in French"
- "Show me chemistry in Spanish"

**Benefits of Multilingual Learning:**
- Better understanding in your home language
- Improved comprehension of concepts
- Cultural context that makes sense to you
- Builds confidence in both subjects and languages

What subject would you like to explore, and in which language? 🌟`;
  }

  private getTimeOfDay(): string {
    const hour = new Date().getHours();
    if (hour < 12) return 'morning';
    if (hour < 17) return 'afternoon';
    return 'evening';
  }
}

export const createTeacher = (context: TeachingContext) => new AdaptiveTeacher(context);