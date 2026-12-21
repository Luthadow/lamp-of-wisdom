export interface TestRoleAccount {
  role: 'learner' | 'parent' | 'teacher' | 'principal' | 'tutor' | 'admin';
  name: string;
  email: string;
  password: string;
  expectedDashboardRoute: string;
}

export const TEST_ROLES: Record<string, TestRoleAccount> = {
  learner: {
    role: 'learner',
    name: 'Lamp Demo Learner',
    email: 'demo.learner@lampofwisdom.com',
    password: 'Rluthando@1234',
    expectedDashboardRoute: '/learner/dashboard'
  },
  parent: {
    role: 'parent',
    name: 'Lamp Demo Parent',
    email: 'demo.parent@lampofwisdom.com',
    password: 'Rluthando@1234',
    expectedDashboardRoute: '/parent-connect'
  },
  teacher: {
    role: 'teacher',
    name: 'Lamp Demo Teacher',
    email: 'demo.teacher@lampofwisdom.com',
    password: 'Rluthando@1234',
    expectedDashboardRoute: '/teacher/dashboard'
  },
  principal: {
    role: 'principal',
    name: 'Lamp Demo Principal',
    email: 'demo.principal@lampofwisdom.com',
    password: 'Rluthando@1234',
    expectedDashboardRoute: '/principal/dashboard'
  },
  tutor: {
    role: 'tutor',
    name: 'Lamp Demo Tutor',
    email: 'demo.tutor@lampofwisdom.com',
    password: 'Rluthando@1234',
    expectedDashboardRoute: '/study-room'
  },
  admin: {
    role: 'admin',
    name: 'Lamp Demo Owner',
    email: 'owner@lampofwisdom.com',
    password: 'Rluthando@1234',
    expectedDashboardRoute: '/admin'
  }
};
