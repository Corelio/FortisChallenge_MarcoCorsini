param(
  [string]$UnityExe = "C:\Program Files\Unity\Hub\Editor\6000.2.8f1\Editor\Unity.exe",
  [string]$ProjectPath = "$PSScriptRoot\..\",            # repo root if script lives in /scripts
  [string]$Artifacts = "$PSScriptRoot\..\Artifacts"
)

# Ensure folders exist
$logs = Join-Path $Artifacts "Logs"
$results = Join-Path $Artifacts "TestResults"
New-Item -ItemType Directory -Force -Path $logs | Out-Null
New-Item -ItemType Directory -Force -Path $results | Out-Null

function Run-UnityTests {
  param([string]$platform)

  $testXml = Join-Path $results "$($platform.ToLower())-results.xml"
  $logFile = Join-Path $logs "$($platform.ToLower()).log"

  Write-Host "===> Running $platform tests..."
  & $UnityExe `
    -batchmode `
    -nographics `
    -projectPath $ProjectPath `
    -runTests -testPlatform $platform `
    -logFile $logFile `
    -testResults $testXml `
    -quit

  $exitCode = $LASTEXITCODE
  Write-Host "Unity exit code ($platform): $exitCode"
  if (Test-Path $testXml) {
    # Quick pass/fail echo
    $failed = Select-String -Path $testXml -Pattern 'result="Failed"' -SimpleMatch
    if ($failed) { Write-Host "❌ $platform failures detected."; return 2 }
    else { Write-Host "✅ $platform passed (per NUnit XML)."; return 0 }
  } else {
    Write-Host "⚠️  No test results XML found for $platform."
    return 3
  }
}

$e1 = Run-UnityTests -platform "EditMode"
$e2 = Run-UnityTests -platform "PlayMode"

if ($e1 -ne 0 -or $e2 -ne 0) { exit 2 } else { exit 0 }
