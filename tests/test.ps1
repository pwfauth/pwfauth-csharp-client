$ErrorActionPreference = 'Stop'
Push-Location (Join-Path $PSScriptRoot '..')
$previous = $env:PWFAUTH_SECRET
try {
    $env:PWFAUTH_SECRET = $null
    $package = 'vendor/PWFAuth.1.11.1.nupkg'
    $expected = ((Get-Content vendor/SHA256SUMS.txt -First 1) -split '\s+')[0]
    if ((Get-FileHash $package -Algorithm SHA256).Hash -ne $expected) { throw 'SDK checksum mismatch' }
    dotnet build tests/Smoke.csproj -c Release
    if ($LASTEXITCODE) { throw 'Build failed' }
    & ./tests/bin/Release/net481/Smoke.exe
    if ($LASTEXITCODE) { throw 'UI tests failed' }
}
finally {
    $env:PWFAUTH_SECRET = $previous
    Pop-Location
}
