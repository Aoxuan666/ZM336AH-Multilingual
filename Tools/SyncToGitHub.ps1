param(
    [string]$Message = "",
    [string]$SourceDir = "d:\余亚超\ZM336AH",
    [string]$MirrorDir = "C:\Users\admin\.gemini\zm336ah_gh_sync",
    [string]$RepoUrl = "https://github.com/daizhanyuxiaoyu-png/ZM336AH.git",
    [string]$Branch = "main",
    [switch]$DryRun
)

$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8

if (-not (Test-Path $SourceDir)) {
    throw "Source directory not found: $SourceDir"
}

# 1. Ensure mirror clone exists and is up to date with origin/main
if (-not (Test-Path (Join-Path $MirrorDir ".git"))) {
    $parent = Split-Path -Parent $MirrorDir
    if (-not (Test-Path $parent)) { New-Item -ItemType Directory -Path $parent -Force | Out-Null }
    Write-Host "[SyncToGitHub] Cloning $RepoUrl -> $MirrorDir ..."
    git clone --branch $Branch $RepoUrl $MirrorDir
    if ($LASTEXITCODE -ne 0) { throw "git clone failed ($LASTEXITCODE)" }
} else {
    git -C $MirrorDir reset --hard HEAD | Out-Null
    git -C $MirrorDir clean -fd | Out-Null
    git -C $MirrorDir fetch origin $Branch
    if ($LASTEXITCODE -ne 0) { throw "git fetch failed ($LASTEXITCODE)" }
    git -C $MirrorDir checkout $Branch | Out-Null
    git -C $MirrorDir pull --ff-only origin $Branch
    if ($LASTEXITCODE -ne 0) { throw "git pull --ff-only failed ($LASTEXITCODE)" }
}

# 2. Define safe source/config extensions and excluded path patterns
$allowedExtensions = @(
    '.cs', '.xaml', '.csproj', '.sln', '.config', '.json', '.csv',
    '.ps1', '.bat', '.md', '.resx', '.settings', '.xsd', '.ini', '.txt', '.mrc', '.xml'
)

$excludedDirRegex = '(?i)(^|\\)(\.git|\.svn|\.vs|bin|obj|packages|Log|Logs|Debug|Release|x64|x86|DLL|文档|调试工具|分类前文本|Image|Img)(\\|$)'
$excludedFileNames = @(
    'en.xaml',
    'zh-CN.xaml',
    'GlobalLanguageListener.cs',
    'LanguageManager.cs',
    'LanguageManagerExtension .cs',
    'LanguageResource.Designer.cs',
    'LanguageResource.resx',
    'LanguageResource.en.resx'
)

$sourceRoot = (Resolve-Path $SourceDir).Path.TrimEnd('\')

# 3. Collect all currently tracked files in HEAD
$trackedRelPaths = New-Object 'System.Collections.Generic.HashSet[string]' ([System.StringComparer]::OrdinalIgnoreCase)
$gitTracked = git -C $MirrorDir ls-files
foreach ($rel in $gitTracked) {
    if ($rel -and $rel -ne '.gitignore') {
        [void]$trackedRelPaths.Add(($rel -replace '/', '\'))
    }
}

# 4. Sync tracked files (update modified or delete removed)
foreach ($relWin in $trackedRelPaths) {
    $srcFile = Join-Path $sourceRoot $relWin
    $dstFile = Join-Path $MirrorDir $relWin
    if (Test-Path $srcFile -PathType Leaf) {
        $dstParent = Split-Path -Parent $dstFile
        if (-not (Test-Path $dstParent)) { New-Item -ItemType Directory -Path $dstParent -Force | Out-Null }
        Copy-Item -LiteralPath $srcFile -Destination $dstFile -Force
    } else {
        if (Test-Path $dstFile -PathType Leaf) {
            Remove-Item -LiteralPath $dstFile -Force
        }
    }
}

# 5. Discover and copy new allowed source/config/language files
Get-ChildItem -LiteralPath $sourceRoot -Recurse -File | ForEach-Object {
    $full = $_.FullName
    $rel = $full.Substring($sourceRoot.Length + 1)
    if ($rel -match $excludedDirRegex) { return }
    if ($trackedRelPaths.Contains($rel)) { return }
    if ($excludedFileNames -contains $_.Name) { return }

    $ext = $_.Extension.ToLowerInvariant()
    if ($allowedExtensions -notcontains $ext) { return }

    # Avoid accidentally tracking large generated XML doc files under lib/ unless already tracked
    if ($rel -match '(?i)^lib\\') { return }

    # Avoid >10MB files
    if ($_.Length -gt 10MB) { return }

    $dstFile = Join-Path $MirrorDir $rel
    $dstParent = Split-Path -Parent $dstFile
    if (-not (Test-Path $dstParent)) { New-Item -ItemType Directory -Path $dstParent -Force | Out-Null }
    Copy-Item -LiteralPath $full -Destination $dstFile -Force
}

# 6. Inspect changes
$statusLines = @(git -C $MirrorDir status --short)
if ($statusLines.Count -eq 0) {
    Write-Host "[SyncToGitHub] No changes to upload (already in sync with origin/$Branch)."
    exit 0
}

Write-Host "[SyncToGitHub] Detected $($statusLines.Count) changed/new file(s):"
$statusLines | ForEach-Object { Write-Host "  $_" }

if ($DryRun) {
    Write-Host "[SyncToGitHub] DryRun enabled - skipping commit & push."
    exit 0
}

if ([string]::IsNullOrWhiteSpace($Message)) {
    $ts = Get-Date -Format "yyyy-MM-dd HH:mm:ss"
    $Message = "chore(sync): auto-sync local changes ($ts)"
}

git -C $MirrorDir add -A
if ($LASTEXITCODE -ne 0) { throw "git add failed ($LASTEXITCODE)" }

git -C $MirrorDir commit -m $Message
if ($LASTEXITCODE -ne 0) { throw "git commit failed ($LASTEXITCODE)" }

git -C $MirrorDir push origin $Branch
if ($LASTEXITCODE -ne 0) { throw "git push failed ($LASTEXITCODE)" }

$sha = (git -C $MirrorDir rev-parse --short HEAD).Trim()
Write-Host "[SyncToGitHub] PUSH_OK commit=$sha branch=$Branch repo=$RepoUrl"
