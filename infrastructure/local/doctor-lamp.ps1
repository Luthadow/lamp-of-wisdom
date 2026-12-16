Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Lamp of Wisdom - Diagnostics" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan

Write-Host "Checking Docker status..." -ForegroundColor Yellow
docker ps

Write-Host "Checking PostgreSQL container..." -ForegroundColor Yellow
docker inspect -f '{{.State.Running}}' lamp_postgres 2>&1

Write-Host "Checking LiveKit container..." -ForegroundColor Yellow
docker inspect -f '{{.State.Running}}' lamp_livekit 2>&1

Write-Host "Diagnostics complete." -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
