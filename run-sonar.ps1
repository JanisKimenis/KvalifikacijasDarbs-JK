param(
    [string]$Token = $env:SONAR_TOKEN
)

$ErrorActionPreference = "Stop"

if (-not $Token) {
    $secureToken = Read-Host "SonarCloud token" -AsSecureString
    $tokenPtr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($secureToken)
    try {
        $Token = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($tokenPtr)
    }
    finally {
        [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($tokenPtr)
    }
}

$repoRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
Push-Location $repoRoot
try {
    $coverageReport = Get-ChildItem -Path "CodeCoverage" -Recurse -Filter "SonarQube.xml" -ErrorAction SilentlyContinue |
        Sort-Object LastWriteTime -Descending |
        Select-Object -First 1

    if (-not $coverageReport) {
        Write-Warning "No SonarQube coverage report found under CodeCoverage. SonarCloud will show no coverage. Run .\run-tests-coverage.ps1 first."
    }
    else {
        $coveredLines = (Select-String -Path $coverageReport.FullName -Pattern 'covered="true"').Count
        $totalLines = (Select-String -Path $coverageReport.FullName -Pattern '<lineToCover').Count
        Write-Host "Using coverage report: $($coverageReport.FullName) ($coveredLines/$totalLines lines covered)"

        if ($coveredLines -eq 0) {
            Write-Warning "The coverage report contains 0 covered lines. Re-run the tests with code coverage enabled before scanning."
        }
    }

    dotnet-sonarscanner begin `
        /k:"JanisKimenis_KvalifikacijasDarbs-JK" `
        /o:"janiskimenis" `
        /d:sonar.host.url="https://sonarcloud.io" `
        /d:sonar.token="$Token" `
        /d:sonar.inclusions="Assets/Game/Scripts/**/*.cs" `
        /d:sonar.coverageReportPaths="CodeCoverage/Report/SonarQube.xml" `
        /d:sonar.coverage.exclusions="Assets/Tests/**"

    if ($LASTEXITCODE -ne 0) {
        throw "SonarScanner begin failed."
    }

    dotnet build Assembly-CSharp.csproj --nologo

    if ($LASTEXITCODE -ne 0) {
        throw "Build failed. Analysis was not uploaded."
    }

    dotnet-sonarscanner end /d:sonar.token="$Token"

    if ($LASTEXITCODE -ne 0) {
        throw "SonarScanner end failed."
    }
}
finally {
    Pop-Location
}
