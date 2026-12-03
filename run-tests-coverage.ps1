param(
    [string]$UnityPath = "C:\Program Files\Unity\Hub\Editor\6000.4.0f1\Editor\Unity.exe",
    [ValidateSet("EditMode", "PlayMode")]
    [string]$TestPlatform = "EditMode"
)

$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$resultsPath = Join-Path $repoRoot "TestResults\$TestPlatform.xml"
$coveragePath = Join-Path $repoRoot "CodeCoverage"
$logPath = Join-Path $repoRoot "Logs\$TestPlatform-tests.log"

if (-not (Test-Path -LiteralPath $UnityPath)) {
    throw "Unity Editor not found at '$UnityPath'. Pass -UnityPath with the correct Unity.exe path."
}

$runningEditor = Get-Process Unity -ErrorAction SilentlyContinue | Where-Object {
    $_.Path -and $_.Path -notlike "*\Unity Hub\resources\unity.exe"
}

if ($runningEditor) {
    throw "Close the Unity Editor before running tests in batch mode."
}

New-Item -ItemType Directory -Force -Path (Split-Path -Parent $resultsPath), $coveragePath, (Split-Path -Parent $logPath) | Out-Null

Push-Location $repoRoot
try {
    $unityProcess = Start-Process -FilePath $UnityPath -Wait -PassThru -ArgumentList @(
        "-projectPath", "`"$repoRoot`"",
        "-batchmode",
        "-testPlatform", $TestPlatform,
        "-runTests",
        "-testResults", "`"$resultsPath`"",
        "-debugCodeOptimization",
        "-enableCodeCoverage",
        "-coverageResultsPath", "`"$coveragePath`"",
        "-coverageOptions", '"generateAdditionalMetrics;generateAdditionalReports;assemblyFilters:+Assembly-CSharp;pathFilters:+**/Assets/Game/**"',
        "-logFile", "`"$logPath`""
    )

    if ($unityProcess.ExitCode -ne 0) {
        throw "Unity test run failed with exit code $($unityProcess.ExitCode). See '$logPath'."
    }

    if (-not (Test-Path -LiteralPath $resultsPath)) {
        throw "Tests finished, but no test results were written to '$resultsPath'. See '$logPath'."
    }

    [xml]$testResults = Get-Content -LiteralPath $resultsPath
    $failedTests = [int]$testResults.'test-run'.failed

    if ($failedTests -gt 0) {
        throw "$failedTests test(s) failed. See '$resultsPath' and '$logPath'."
    }

    $coverageReports = Get-ChildItem -Path $coveragePath -Recurse -Filter "TestCoverageResults*.xml" -ErrorAction SilentlyContinue |
        Sort-Object LastWriteTime -Descending

    if (-not $coverageReports) {
        throw "Tests finished, but no coverage report was generated. See '$logPath'."
    }

    $coverageData = foreach ($report in $coverageReports) {
        [xml]$coverage = Get-Content -LiteralPath $report.FullName
        [pscustomobject]@{
            Report = $report
            Visited = [int]$coverage.CoverageSession.Summary.visitedSequencePoints
            Total = [int]$coverage.CoverageSession.Summary.numSequencePoints
        }
    }

    $visitedPoints = ($coverageData | Measure-Object -Property Visited -Maximum).Maximum
    $totalPoints = ($coverageData | Measure-Object -Property Total -Maximum).Maximum
    $sonarReport = Get-ChildItem -Path $coveragePath -Recurse -Filter "SonarQube.xml" -ErrorAction SilentlyContinue |
        Sort-Object LastWriteTime -Descending |
        Select-Object -First 1

    Write-Host "Test results: $resultsPath"
    Write-Host "Coverage: $visitedPoints/$totalPoints sequence points visited"

    if ($visitedPoints -eq 0) {
        throw "Coverage report has 0 visited sequence points. See '$logPath'."
    }

    if (-not $sonarReport) {
        throw "Tests finished with coverage, but no SonarQube.xml report was generated. See '$logPath'."
    }

    Write-Host "SonarQube coverage report: $($sonarReport.FullName)"
}
finally {
    Pop-Location
}
