param(
  [int[]]$Ports = @(5085, 5001, 5000)
)

$ErrorActionPreference = 'SilentlyContinue'

# Stop by process name
Get-Process -Name 'CricketSocial.API' | ForEach-Object {
  Stop-Process -Id $_.Id -Force
  Write-Host "Stopped CricketSocial.API PID $($_.Id)" -ForegroundColor Yellow
}

# Stop anything listening on known ports
foreach ($port in $Ports) {
  try {
    $pids = Get-NetTCPConnection -LocalPort $port -State Listen | Select-Object -ExpandProperty OwningProcess -Unique
    foreach ($pid in $pids) {
      Stop-Process -Id $pid -Force
      Write-Host "Stopped PID $pid listening on port $port" -ForegroundColor Yellow
    }
  } catch {}
}

Write-Host 'Done.' -ForegroundColor Green
