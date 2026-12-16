Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Lamp of Wisdom - Local Hosting Startup" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan

Write-Host "[1/4] Checking Docker..." -ForegroundColor Yellow
docker --version
if ($LASTEXITCODE -ne 0) {
    Write-Error "Docker is not installed or running."
    exit 1
}

Write-Host "[2/4] Starting Docker Compose..." -ForegroundColor Yellow
docker-compose -f infrastructure/local/docker-compose.yml up -d

Write-Host "[3/4] Waiting for database..." -ForegroundColor Yellow
Start-Sleep -Seconds 5

Write-Host "[4/4] Infrastructure running!" -ForegroundColor Green
Write-Host " - PostgreSQL: localhost:5432" -ForegroundColor White
Write-Host " - LiveKit SFU: localhost:7880" -ForegroundColor White
Write-Host "========================================" -ForegroundColor Cyan
