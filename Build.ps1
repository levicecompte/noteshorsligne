$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$outputDirectory = Join-Path $root 'dist'
$outputFile = Join-Path $outputDirectory 'OfflineStickyNotes.exe'
$manifest = Join-Path $root 'app.manifest'

$compilerCandidates = @(
    (Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'),
    (Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe')
)

$compiler = $compilerCandidates | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $compiler) {
    throw 'The .NET Framework C# compiler (csc.exe) was not found. Install the .NET Framework 4.8 Developer Pack or build the project with Visual Studio targeting .NET Framework 4.8.'
}

New-Item -ItemType Directory -Path $outputDirectory -Force | Out-Null

$sourceFiles = @(
    (Join-Path $root 'src\Program.cs'),
    (Join-Path $root 'src\NoteData.cs'),
    (Join-Path $root 'src\NoteStore.cs'),
    (Join-Path $root 'src\NotePalette.cs'),
    (Join-Path $root 'src\NoteForm.cs'),
    (Join-Path $root 'src\TrayApplicationContext.cs')
)

foreach ($sourceFile in $sourceFiles) {
    if (-not (Test-Path $sourceFile)) {
        throw "Missing source file: $sourceFile"
    }
}

$arguments = @(
    '/nologo',
    '/target:winexe',
    '/platform:anycpu',
    '/optimize+',
    '/warn:4',
    '/langversion:5',
    '/codepage:65001',
    "/out:$outputFile",
    "/win32manifest:$manifest",
    '/reference:System.dll',
    '/reference:System.Drawing.dll',
    '/reference:System.Windows.Forms.dll',
    '/reference:System.Xml.dll'
) + $sourceFiles

Write-Host 'Building Offline Sticky Notes for .NET Framework 4.8...' -ForegroundColor Cyan
& $compiler @arguments
if ($LASTEXITCODE -ne 0) {
    throw "Compilation failed with exit code $LASTEXITCODE."
}

Write-Host ''
Write-Host "Build complete: $outputFile" -ForegroundColor Green
Write-Host 'Run dist\OfflineStickyNotes.exe to start the application.'
