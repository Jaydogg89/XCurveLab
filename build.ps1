param([switch]$Installer, [switch]$Fetch, [switch]$Test)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
Set-Location -LiteralPath $PSScriptRoot
$csc = Join-Path $env:windir 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (!(Test-Path $csc)) { throw 'Install .NET Framework 4.8 on Windows x64.' }
function Assert-FileHash($Path, $Expected) {
    if ((Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash -ne $Expected) {
        throw "Unexpected SHA-256 for $Path. Check the upstream release."
    }
}
function Test-Program($Path, $Argument) {
    $p = Start-Process -FilePath (Resolve-Path $Path).Path -ArgumentList $Argument -WindowStyle Hidden -Wait -PassThru
    if ($p.ExitCode -ne 0) { throw "$Path self-test failed ($($p.ExitCode))" }
}
$null = New-Item -Type Directory -Force -Path build
$compilerOptions = @('/nologo','/target:winexe','/platform:x64','/optimize+','/win32icon:Crossfade.ico')
& $csc @compilerOptions /out:build\XCurveLab.exe XCurveLab.cs HidHide.cs
if ($LASTEXITCODE -ne 0) { throw 'XCurveLab build failed' }
Copy-Item LICENSE build\LICENSE.txt -Force
Copy-Item THIRD_PARTY_NOTICES.txt,README.txt build -Force
if ($Test) {
    Test-Program build\XCurveLab.exe test
    & $csc /nologo /platform:x64 /out:build\HideTests.exe HidHide.cs tests\HideTests.cs
    if ($LASTEXITCODE -ne 0) { throw 'HidHide tests failed to build' }
    & .\build\HideTests.exe
    if ($LASTEXITCODE -ne 0) { throw 'HidHide tests failed' }
}
if ($Fetch) {
    $null = New-Item -Type Directory -Force -Path dependencies
    [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
    $driverUrl = 'https://github.com/nefarius/ViGEmBus/releases/download/v1.22.0/ViGEmBus_1.22.0_x64_x86_arm64.exe'
    Invoke-WebRequest -UseBasicParsing $driverUrl -OutFile dependencies\ViGEmBus.exe
    $meta = Invoke-RestMethod 'https://pypi.org/pypi/vgamepad/0.1.0/json'
    $package = $meta.urls | Where-Object filename -eq 'vgamepad-0.1.0.tar.gz' | Select-Object -First 1
    if (([uri]$package.url).Host -ne 'files.pythonhosted.org') { throw 'Unexpected package host' }
    Invoke-WebRequest -UseBasicParsing $package.url -OutFile dependencies\vgamepad.tar.gz
    Assert-FileHash dependencies\vgamepad.tar.gz '57F6BD01AEC0C172947517FB782D150EF9B285F7F4D524C317374FA5C24A89DE'
    & tar.exe -xf dependencies\vgamepad.tar.gz -C dependencies --strip-components 6 vgamepad-0.1.0/vgamepad/win/vigem/client/x64/ViGEmClient.dll
    if ($LASTEXITCODE -ne 0) { throw 'Client extraction failed' }
}
if ($Installer -or $Fetch) {
    Assert-FileHash dependencies\ViGEmBus.exe '89220A7865076B342892F98865F3499FB7C4CFD673159E89D352C360FD014C6A'
    Assert-FileHash dependencies\ViGEmClient.dll '2BF0CB1D809039573C922737D298A1653D4DBC61408060FF45A9BCFDE82E97D2'
    $hash = (Get-FileHash build\XCurveLab.exe).Hash
    $template = Get-Content installer\Setup.cs -Raw -Encoding UTF8
    $template.Replace('__APP_SHA256__',$hash) | Set-Content build\Setup.generated.cs -Encoding UTF8
    $resources = @('/resource:dependencies\ViGEmBus.exe,ViGEmBus_1.22.0.exe',
        '/resource:dependencies\ViGEmClient.dll,ViGEmClient.dll',
        '/resource:build\XCurveLab.exe,XCurveLab.exe',
        '/resource:README.txt,README.txt',
        '/resource:LICENSE,LICENSE.txt',
        '/resource:THIRD_PARTY_NOTICES.txt,THIRD_PARTY_NOTICES.txt')
    & $csc @compilerOptions @resources /out:build\XCurveLab-Setup-0.9.2.exe build\Setup.generated.cs
    if ($LASTEXITCODE -ne 0) { throw 'Setup build failed' }
    if ($Test) {
        Test-Program build\XCurveLab-Setup-0.9.2.exe --test
        foreach ($name in 'XCurveLab.exe','README.txt','LICENSE.txt','THIRD_PARTY_NOTICES.txt') {
            Assert-FileHash "build\verification\$name" (Get-FileHash "build\$name").Hash
        }
    }
}
Write-Host 'Build complete. See build\'
