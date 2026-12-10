param([string]$UnityPath='C:\Program Files\Unity\Hub\Editor\6000.6.11f1\Editor\Unity.exe')
$project=Split-Path $PSScriptRoot -Parent
$process=Start-Process $UnityPath -ArgumentList ('-batchmode -nographics -quit -projectPath "{0}" -executeMethod BuildWorkcell.Run -logFile "{0}\build.log"' -f $project) -Wait -PassThru -WindowStyle Hidden
if($process.ExitCode -ne 0){throw "Build failed: $project\build.log"}
