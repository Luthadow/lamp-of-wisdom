const fs = require('fs');
let code = fs.readFileSync('C:/Users/User/Downloads/nkanyezi/shadcn-ui/src/App.tsx', 'utf8');

// Import AdminLayout
code = code.replace(
  /import SuperAdminDashboard from '@\/components\/features\/SuperAdminDashboard';/,
  "import SuperAdminDashboard from '@/components/features/SuperAdminDashboard';\nimport AdminLayout from '@/layouts/AdminLayout';"
);

// Replace routes
const oldAdminRoutes = /\{\/\*\s*Super Admin Command Centre Route\s*\*\/\}[\s\S]*?<Route path="\/admin\/qa-command-centre" element=\{<AdminRoute><QaCommandCentre \/><\/AdminRoute>\} \/>/;

const newAdminRoutes = `{/* Super Admin Command Centre Routes */}
            <Route path="/admin" element={<AdminRoute><AdminLayout /></AdminRoute>}>
              <Route index element={<Navigate to="dashboard" replace />} />
              <Route path="dashboard" element={<SuperAdminDashboard />} />
              <Route path="qa-command-centre" element={<QaCommandCentre />} />
            </Route>`;

code = code.replace(oldAdminRoutes, newAdminRoutes);

fs.writeFileSync('C:/Users/User/Downloads/nkanyezi/shadcn-ui/src/App.tsx', code);
console.log('App.tsx patched');
