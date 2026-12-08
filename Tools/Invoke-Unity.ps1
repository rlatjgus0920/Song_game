param(
    [ValidateSet('Editor', 'Prepare', 'Verify', 'BuildWindows', 'GenerateProjectFiles')]
    [string]$Task = 'Verify',
    [string]$UnityEditor
)
$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
$versionText = Get-Content -LiteralPath (Join-Path $projectRoot 'ProjectSettings\ProjectVersion.txt') -Raw
$versionMatch = [regex]::Match($versionText, 'm_EditorVersion:\s*(\S+)')
if (-not $versionMatch.Success) { throw 'Project Editor version was not found.' }
$version = $versionMatch.Groups[1].Value
if (-not $UnityEditor) { $UnityEditor = $env:SONGGAME_UNITY_EDITOR }
if (-not $UnityEditor) {
    $candidates = @(
        (Join-Path $env:ProgramFiles ('Unity\Hub\Editor\' + $version + '\Editor\Unity.exe')),
        (Join-Path $env:LOCALAPPDATA ('Programs\Unity\' + $version + '\Editor\Unity.exe'))
    )
    $UnityEditor = $candidates | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
}
if (-not $UnityEditor -or -not (Test-Path -LiteralPath $UnityEditor)) { throw ('Install Unity ' + $version + ' or pass -UnityEditor.') }
if ($Task -eq 'Editor') {
    Start-Process -FilePath $UnityEditor -ArgumentList @('-projectPath', ('"' + $projectRoot + '"')) | Out-Null
    exit 0
}
$logRoot = Join-Path $projectRoot 'Logs'
New-Item -ItemType Directory -Path $logRoot -Force | Out-Null
$log = Join-Path $logRoot ($Task + '.log')
$arguments = @('-batchmode', '-nographics', '-quit', '-projectPath', ('"' + $projectRoot + '"'), '-executeMethod', ('SongGame.Editor.EnvironmentSetup.' + $Task), '-logFile', ('"' + $log + '"'))
$run = Start-Process -FilePath $UnityEditor -ArgumentList $arguments -WindowStyle Hidden -Wait -PassThru
Get-Content -LiteralPath $log -Tail 35
if ($run.ExitCode -ne 0) { throw ('Unity task failed with exit code ' + $run.ExitCode + '. See ' + $log) }
