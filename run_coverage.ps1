$ErrorActionPreference = "Stop"

$ProjectDir = "d:\DACS\QuanLyBanHang.Tests"
$ReportDir = "d:\DACS\TestResults\CoverageReport"

Write-Host "1. Running Tests and Collecting Coverage..." -ForegroundColor Cyan
# Run tests with XPlat Code Coverage collector
dotnet test $ProjectDir --collect:"XPlat Code Coverage" --results-directory "d:\DACS\TestResults"

# Find the generated coverage.cobertura.xml
$CoverageFile = Get-ChildItem -Path "d:\DACS\TestResults" -Filter "coverage.cobertura.xml" -Recurse | Select-Object -First 1

if ($CoverageFile) {
    Write-Host "2. Found coverage file at $($CoverageFile.FullName)" -ForegroundColor Green
    Write-Host "3. Generating HTML Report..." -ForegroundColor Cyan
    
    # Run report generator
    reportgenerator -reports:"$($CoverageFile.FullName)" -targetdir:$ReportDir -reporttypes:Html
    
    Write-Host "Report generated successfully at $ReportDir\index.htm" -ForegroundColor Green
    
    # Try to open the report
    Start-Process "$ReportDir\index.htm"
} else {
    Write-Host "Failed to find coverage.cobertura.xml. Please ensure coverlet.collector package is installed in the test project." -ForegroundColor Red
}
