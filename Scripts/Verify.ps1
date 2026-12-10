param([string]$Player)
if(!$Player){$Player=Join-Path (Split-Path $PSScriptRoot -Parent) 'Build\RobotWorkcell.exe'}
$process=Start-Process $Player -ArgumentList '-selftest -screen-fullscreen 0' -PassThru -WindowStyle Normal
if(!$process.WaitForExit(90000)){$process.Kill();throw 'Player exceeded 90-second limit'}
if($process.ExitCode -ne 0){throw "Verification failed: exit $($process.ExitCode)"}
Write-Host 'Verification PASS. Report path is printed in Player.log.'
