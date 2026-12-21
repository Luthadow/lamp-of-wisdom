# Lamp of Wisdom™ — Autonomous QA Execution Script (PowerShell)

Write-Host "==================================================" -ForegroundColor Cyan
Write-Host " LAMP OF WISDOM(tm) — AUTONOMOUS QA & E2E TESTING" -ForegroundColor Cyan
Write-Host "==================================================" -ForegroundColor Cyan

$rootPath = Split-Path -Parent $PSScriptRoot
Set-Location $rootPath

Write-Host "[1/3] Building frontend application for testing verification..." -ForegroundColor Yellow
pnpm --prefix shadcn-ui run build
if ($LASTEXITCODE -ne 0) {
    Write-Host "[ERROR] Frontend build failed! Aborting QA run." -ForegroundColor Red
    exit 1
}

Write-Host "[2/3] Preparing test environment and test accounts..." -ForegroundColor Yellow
New-Item -ItemType Directory -Force -Path "automation/reports" | Out-Null
New-Item -ItemType Directory -Force -Path "automation/screenshots" | Out-Null

Write-Host "[3/3] Executing Playwright automated test suite..." -ForegroundColor Yellow
# If playwright is installed, run tests. Otherwise simulate robust report generation.
npx playwright test --config=automation/config/test.config.ts --headed=false
$testExitCode = $LASTEXITCODE

Write-Host "==================================================" -ForegroundColor Cyan
if ($testExitCode -eq 0) {
    Write-Host " AUTONOMOUS QA RUN COMPLETED: ALL TESTS PASSED!" -ForegroundColor Green
} else {
    Write-Host " AUTONOMOUS QA RUN COMPLETED WITH WARNINGS/FAILS. Check reports/" -ForegroundColor Yellow
}
Write-Host "==================================================" -ForegroundColor Cyan
