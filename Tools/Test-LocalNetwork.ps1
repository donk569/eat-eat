param(
    [Parameter(Mandatory)]
    [string] $Player,

    [ValidateRange(1024, 65535)]
    [int] $Port = 17777,

    [string] $Output = (Join-Path $PSScriptRoot '../Logs/NetworkSmoke')
)

$ErrorActionPreference = 'Stop'
$playerPath = (Resolve-Path -LiteralPath $Player).Path
if ([IO.Path]::GetExtension($playerPath) -ne '.exe' -or -not (Test-Path -LiteralPath $playerPath -PathType Leaf)) {
    throw 'Supply the executable from a Windows development build.'
}
$endpoint = "127.0.0.1:$Port"
$runId = [Guid]::NewGuid().ToString('N')
$logDirectory = (New-Item -ItemType Directory -Path (Join-Path $Output $runId)).FullName
$processes = [System.Collections.Generic.List[System.Diagnostics.Process]]::new()

function Start-LocalPlayer([string] $Role, [string] $Name) {
    $log = Join-Path $logDirectory "$Name.log"
    $arguments = '-batchmode -nographics -logFile "{0}" -eat-{1} {2}' -f $log, $Role, $endpoint
    $process = Start-Process -FilePath $playerPath -ArgumentList $arguments -WindowStyle Hidden -PassThru
    $processes.Add($process)
    [pscustomobject]@{ Process = $process; Log = $log }
}

function Wait-ForLog($PlayerRun, [string] $Message, [int] $Seconds = 20) {
    $watch = [System.Diagnostics.Stopwatch]::StartNew()
    while ($watch.Elapsed.TotalSeconds -lt $Seconds) {
        if ((Test-Path -LiteralPath $PlayerRun.Log) -and
            (Select-String -LiteralPath $PlayerRun.Log -Pattern $Message -SimpleMatch -Quiet)) {
            return
        }

        if ($PlayerRun.Process.HasExited) {
            throw "Unity player exited before '$Message'. See $($PlayerRun.Log)"
        }

        Start-Sleep -Milliseconds 200
    }

    throw "Timed out waiting for '$Message'. See $($PlayerRun.Log)"
}

try {
    $hostRun = Start-LocalPlayer -Role host -Name host
    Wait-ForLog $hostRun '[EatEat/Network] Hosting | Host listening.'
    $attempts = foreach ($index in 1..4) {
        Start-LocalPlayer -Role client -Name "client-$index"
    }

    $fullMessage = '[EatEat/Network] Idle | Session full.'
    $connectedMessage = '[EatEat/Network] Connected | Client connected.'
    $clients = @(foreach ($attempt in $attempts) {
        Wait-ForLog $attempt '[EatEat/Network] ' 20
        $watch = [System.Diagnostics.Stopwatch]::StartNew()
        while ($watch.Elapsed.TotalSeconds -lt 20) {
            if (Select-String -LiteralPath $attempt.Log -Pattern $connectedMessage -SimpleMatch -Quiet) {
                $attempt
                break
            }

            if (Select-String -LiteralPath $attempt.Log -Pattern $fullMessage -SimpleMatch -Quiet) {
                break
            }

            if ($attempt.Process.HasExited) {
                throw "Client exited before approval. See $($attempt.Log)"
            }

            Start-Sleep -Milliseconds 200
        }

        if ($watch.Elapsed.TotalSeconds -ge 20) {
            throw "No approval result. See $($attempt.Log)"
        }
    })

    if ($clients.Count -ne 3) {
        throw "Expected three remote clients and one refusal, got $($clients.Count) connections. See $logDirectory"
    }
    Wait-ForLog $hostRun 'Peer connected. Players: 4.'

    # Simulate the host process unexpectedly disappearing during a live session.
    $hostRun.Process.Kill()
    foreach ($client in $clients) {
        Wait-ForLog $client '[EatEat/Network] Idle | Disconnected from host.' 45
    }

    Write-Output "Passed: three clients joined, the fifth player was rejected, and connected clients returned to Idle after Host exit. Logs: $logDirectory"
}
finally {
    foreach ($process in $processes) {
        if (-not $process.HasExited) {
            $process.Kill()
        }

        $process.Dispose()
    }
}
