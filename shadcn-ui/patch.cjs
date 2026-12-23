const fs = require('fs');
let code = fs.readFileSync('C:/Users/User/Downloads/nkanyezi/shadcn-ui/src/components/features/SuperAdminDashboard.tsx.bak', 'utf8');

code = code.replace(/import React, \{ useState, useEffect, useMemo \} from 'react';/, "import React, { useState, useEffect } from 'react';\nimport { useOutletContext } from 'react-router-dom';");

const returnRegex = /return \([\s\S]*?<div className="flex h-screen bg-slate-50 text-\[#11152B\] font-sans overflow-hidden">/;
const match = returnRegex.exec(code);

if (!match) {
  console.log('Return not found');
  process.exit(1);
}

const returnIndex = match.index;
const beforeReturn = code.substring(0, returnIndex);
let innerContentStr = code.substring(returnIndex);

const scrollAreaStart = innerContentStr.indexOf('<div className="max-w-7xl');
const scrollAreaEnd = innerContentStr.lastIndexOf('</ScrollArea>');

const finalReturn = 'return (\n<>\n' + innerContentStr.substring(scrollAreaStart, scrollAreaEnd) + '\n</>\n);';

let newComponentCode = beforeReturn + finalReturn + '\n}\n';

newComponentCode = newComponentCode.replace(/const activeItemName = useMemo[\s\S]*?\}, \[activeSubId\]\);/, '');

newComponentCode = newComponentCode.replace(/const \[activeSubId, setActiveSubId\] = useState<string>\('command_centre'\);/, 'const { activeSubId, activeItemName } = useOutletContext<{ activeSubId: string, activeItemName: string }>();');

newComponentCode = newComponentCode.replace(/const \[searchQuery, setSearchQuery\] = useState<string>\(''\);\r?\n/, '');
newComponentCode = newComponentCode.replace(/const \[sidebarExpanded, setSidebarExpanded\] = useState<boolean>\(true\);\r?\n/, '');
newComponentCode = newComponentCode.replace(/const \[expandedCategories, setExpandedCategories\] = useState[\s\S]*?\}\);\r?\n/, '');
newComponentCode = newComponentCode.replace(/const toggleCategory = [\s\S]*?\}\);\r?\n  \};\r?\n/, '');
newComponentCode = newComponentCode.replace(/useEffect\(\(\) => \{\r?\n    navCategories\.forEach[\s\S]*?\}, \[activeSubId\]\);\r?\n/, '');
newComponentCode = newComponentCode.replace(/const filteredCategories = useMemo[\s\S]*?\}, \[searchQuery\]\);\r?\n/, '');
newComponentCode = newComponentCode.replace(/const handleSignOut = \(\) => \{[\s\S]*?\};\r?\n/, '');

// Also remove the imports for unused icons and ui components that were moved to AdminLayout
// For now, it's safer to leave them unless ESLint complains. Let's leave them for simplicity.

fs.writeFileSync('C:/Users/User/Downloads/nkanyezi/shadcn-ui/src/components/features/SuperAdminDashboard.tsx', newComponentCode);
console.log('Successfully patched SuperAdminDashboard.tsx');
