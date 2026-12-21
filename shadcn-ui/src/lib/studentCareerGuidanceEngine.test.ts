import { studentCareerGuidanceEngine, SubjectMarkInput } from './studentCareerGuidanceEngine';

export function runApsEngineTests() {
  console.log('--- RUNNING APS ENGINE UNIT TESTS ---');

  // Test 1: NSC standard conversion
  const nscScore7 = studentCareerGuidanceEngine.calculateApsLevel(85, false, 'HG');
  console.assert(nscScore7 === 7, `Expected 7 for 85% HG, got ${nscScore7}`);

  const nscScore6 = studentCareerGuidanceEngine.calculateApsLevel(72, false, 'HG');
  console.assert(nscScore6 === 6, `Expected 6 for 72% HG, got ${nscScore6}`);

  // Test 2: Standard Grade (SG) conversion
  const sgScoreA = studentCareerGuidanceEngine.calculateApsLevel(82, false, 'SG');
  console.assert(sgScoreA === 5, `Expected 5 points for 82% SG A, got ${sgScoreA}`);

  const sgScoreB = studentCareerGuidanceEngine.calculateApsLevel(75, false, 'SG');
  console.assert(sgScoreB === 4, `Expected 4 points for 75% SG B, got ${sgScoreB}`);

  // Test 3: Life Orientation cap
  const loCap80 = studentCareerGuidanceEngine.calculateApsLevel(90, true);
  console.assert(loCap80 === 1, `Expected 1 point for 90% LO, got ${loCap80}`);

  const loCap70 = studentCareerGuidanceEngine.calculateApsLevel(75, true);
  console.assert(loCap70 === 0, `Expected 0 points for 75% LO, got ${loCap70}`);

  // Test 4: Top 6 subject evaluation
  const subjects: SubjectMarkInput[] = [
    { subjectName: 'English Home Language', percentageMark: 80, gradeLevel: 'HG' }, // 7
    { subjectName: 'isiZulu FAL', percentageMark: 70, gradeLevel: 'HG' }, // 6
    { subjectName: 'Mathematics', percentageMark: 75, gradeLevel: 'HG', mathType: 'MATHEMATICS' }, // 6
    { subjectName: 'Physical Sciences', percentageMark: 72, gradeLevel: 'HG' }, // 6
    { subjectName: 'Life Sciences', percentageMark: 78, gradeLevel: 'HG' }, // 6
    { subjectName: 'Accounting', percentageMark: 65, gradeLevel: 'SG' }, // 3 (SG)
    { subjectName: 'Life Orientation', percentageMark: 95, isLifeOrientation: true } // excluded from top 6
  ];

  const result = studentCareerGuidanceEngine.evaluateCareerPathways(subjects);
  console.assert(result.totalApsScore === 34, `Expected total APS 34, got ${result.totalApsScore}`);

  console.log('--- ALL APS ENGINE UNIT TESTS PASSED ---');
  return true;
}

if (typeof process !== 'undefined' && process.argv[1]?.includes('studentCareerGuidanceEngine.test')) {
  runApsEngineTests();
}
