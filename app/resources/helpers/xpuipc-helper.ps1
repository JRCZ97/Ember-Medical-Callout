# Ember Medical Call-out: XPUIPC bridge.
# Started by the app in 32-bit Windows PowerShell when X-Plane's web API can't be reached.
# Prints one JSON line about 4 times a second and stops when the app closes.
param([int]$ParentPid = 0, [string]$Source = "")
$ErrorActionPreference = 'Stop'
try {
  Add-Type -TypeDefinition ([IO.File]::ReadAllText($Source))
} catch {
  [Console]::Out.WriteLine('{"s":"error","msg":"helper could not start"}'); [Console]::Out.Flush(); exit 1
}
$fs = New-Object EmberFsuipc
$n = 0
while ($true) {
  if ($ParentPid -gt 0 -and ($n++ % 8) -eq 0) {
    if (-not (Get-Process -Id $ParentPid -ErrorAction SilentlyContinue)) { $fs.Close(); exit 0 }
  }
  $line = $fs.Poll()
  [Console]::Out.WriteLine($line); [Console]::Out.Flush()
  if ($line.StartsWith('{"s":"ok"')) { Start-Sleep -Milliseconds 250 } else { Start-Sleep -Seconds 3 }
}
