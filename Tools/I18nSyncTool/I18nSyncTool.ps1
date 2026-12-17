<#
.SYNOPSIS
    ZM336AH 多语言词条提取与 JSON <-> CSV(Excel) 双向同步工具
.EXAMPLE
    .\I18nSyncTool.ps1 extract
    .\I18nSyncTool.ps1 export-csv en-US
    .\I18nSyncTool.ps1 import-csv en-US.csv en-US
#>
param(
    [Parameter(Mandatory = $true, Position = 0)]
    [ValidateSet('extract', 'export-csv', 'import-csv')]
    [string]$Action,

    [Parameter(Position = 1)]
    [string]$Arg1 = 'en-US',

    [Parameter(Position = 2)]
    [string]$Arg2 = ''
)

$ErrorActionPreference = 'Stop'
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$solutionRoot = Split-Path -Parent (Split-Path -Parent $scriptDir)
$langDir = Join-Path $solutionRoot 'ZMSYSTEM\Languages'
$utf8Bom = New-Object System.Text.UTF8Encoding($true)

function Escape-JsonString([string]$s) {
    if ($null -eq $s) { return '""' }
    $sb = New-Object System.Text.StringBuilder
    [void]$sb.Append('"')
    foreach ($ch in $s.ToCharArray()) {
        switch ([int]$ch) {
            34 { [void]$sb.Append('\"') }
            92 { [void]$sb.Append('\\') }
            13 { [void]$sb.Append('\r') }
            10 { [void]$sb.Append('\n') }
            9  { [void]$sb.Append('\t') }
            default {
                if ([int]$ch -lt 32) { [void]$sb.Append(('\u{0:x4}' -f [int]$ch)) }
                else { [void]$sb.Append($ch) }
            }
        }
    }
    [void]$sb.Append('"')
    return $sb.ToString()
}

function Save-PackJson([string]$path, $meta, [System.Collections.Specialized.OrderedDictionary]$trans) {
    $sb = New-Object System.Text.StringBuilder
    [void]$sb.AppendLine('{')
    [void]$sb.AppendLine('  "meta": {')
    [void]$sb.AppendLine("    `"code`": $(Escape-JsonString $meta.code),")
    [void]$sb.AppendLine("    `"name`": $(Escape-JsonString $meta.name),")
    [void]$sb.AppendLine("    `"nativeName`": $(Escape-JsonString $meta.nativeName),")
    [void]$sb.AppendLine("    `"version`": $(Escape-JsonString $meta.version),")
    [void]$sb.AppendLine("    `"fontFamily`": $(Escape-JsonString $meta.fontFamily),")
    [void]$sb.AppendLine("    `"fontScale`": $($meta.fontScale),")
    $aliasJson = ($meta.aliases | ForEach-Object { Escape-JsonString $_ }) -join ', '
    [void]$sb.AppendLine("    `"aliases`": [$aliasJson]")
    [void]$sb.AppendLine('  },')
    [void]$sb.AppendLine('  "translations": {')
    $keys = $trans.Keys | Sort-Object
    $total = $keys.Count
    $i = 0
    foreach ($k in $keys) {
        $i++
        $comma = if ($i -lt $total) { ',' } else { '' }
        [void]$sb.AppendLine("    $(Escape-JsonString $k): $(Escape-JsonString $trans[$k])$comma")
    }
    [void]$sb.AppendLine('  }')
    [void]$sb.AppendLine('}')
    [System.IO.File]::WriteAllText($path, $sb.ToString(), $utf8Bom)
}

function Load-PackJson([string]$path) {
    $raw = [System.IO.File]::ReadAllText($path, [System.Text.Encoding]::UTF8)
    $obj = $raw | ConvertFrom-Json
    $dict = [ordered]@{}
    foreach ($p in $obj.translations.PSObject.Properties) {
        $dict[$p.Name] = [string]$p.Value
    }
    return @{ Meta = $obj.meta; Translations = $dict }
}

if ($Action -eq 'extract') {
    Write-Host "Scanning solution: $solutionRoot"
    $found = New-Object 'System.Collections.Generic.HashSet[string]' ([System.StringComparer]::OrdinalIgnoreCase)

    $csFiles = Get-ChildItem $solutionRoot -Recurse -Include *.cs | Where-Object { $_.FullName -notmatch '\\(bin|obj|packages|\.svn|Localization)\\' }
    foreach ($f in $csFiles) {
        $txt = [System.IO.File]::ReadAllText($f.FullName, [System.Text.Encoding]::UTF8)
        # Lang.T("...") / Lang.F("...")
        foreach ($m in [regex]::Matches($txt, 'Lang\.[TF]\(\s*"((?:[^"\\]|\\.)*)"')) {
            $val = [regex]::Unescape($m.Groups[1].Value)
            [void]$found.Add($val)
        }
        # SystemErr.cs / MachineState.cs [Description("...")]
        if ($f.Name -eq 'SystemErr.cs' -or $f.Name -eq 'MachineState.cs') {
            foreach ($m in [regex]::Matches($txt, '\[Description\("([^"]+)"\)\]')) {
                [void]$found.Add($m.Groups[1].Value)
            }
        }
    }

    $xamlFiles = Get-ChildItem $solutionRoot -Recurse -Include *.xaml | Where-Object { $_.FullName -notmatch '\\(bin|obj|packages|\.svn|Config)\\' }
    foreach ($f in $xamlFiles) {
        $txt = [System.IO.File]::ReadAllText($f.FullName, [System.Text.Encoding]::UTF8)
        foreach ($m in [regex]::Matches($txt, '\{lang:Tr\s+(?:''((?:[^''\\]|\\.)*)''|([^\s,\}]+))')) {
            $raw = if ($m.Groups[1].Success) { $m.Groups[1].Value } else { $m.Groups[2].Value }
            $raw = $raw -replace '\\([\\''\{\}])', '$1'
            $raw = [System.Net.WebUtility]::HtmlDecode($raw)
            [void]$found.Add($raw)
        }
        foreach ($m in [regex]::Matches($txt, 'lang:Loc\.Header="([^"]+)"')) {
            $raw = [System.Net.WebUtility]::HtmlDecode($m.Groups[1].Value)
            [void]$found.Add($raw)
        }
    }

    # 扫描 SystemIo.xml 中的 IO 名称 (<name>...</name>)，支持维护程式 IO 多语言显示
    $ioXmlPaths = @(
        (Join-Path $solutionRoot 'lib\SystemIo.xml'),
        (Join-Path $solutionRoot 'Seprays.ConfigTool\bin\Debug\SystemIo.xml'),
        (Join-Path $solutionRoot 'ZMSYSTEM\bin\Debug\SystemIo.xml')
    )
    foreach ($ioXml in $ioXmlPaths) {
        if (Test-Path $ioXml) {
            try {
                [xml]$xmlDoc = Get-Content -Encoding UTF8 $ioXml
                foreach ($node in $xmlDoc.SelectNodes('//name')) {
                    $ioName = $node.InnerText.Trim()
                    if ($ioName -match '[\u4e00-\u9fff]') {
                        [void]$found.Add($ioName)
                    }
                }
            } catch { }
        }
    }

    Write-Host "Extracted $($found.Count) unique Chinese keys from source."
    foreach ($packFile in (Get-ChildItem $langDir -Filter '*.json' | Where-Object { -not $_.Name.StartsWith('_') })) {
        $pack = Load-PackJson $packFile.FullName
        $added = 0
        foreach ($k in $found) {
            if (-not $pack.Translations.Contains($k)) {
                $pack.Translations[$k] = ''
                $added++
            }
        }
        if ($added -gt 0) {
            Save-PackJson $packFile.FullName $pack.Meta $pack.Translations
        }
        $missing = ($pack.Translations.Values | Where-Object { [string]::IsNullOrWhiteSpace($_) }).Count
        Write-Host "  $($packFile.Name): +$added new keys | Total=$($pack.Translations.Count) | Untranslated=$missing"
    }
}
elseif ($Action -eq 'export-csv') {
    $packPath = Join-Path $langDir "$Arg1.json"
    if (-not (Test-Path $packPath)) { throw "Language pack not found: $packPath" }
    $outCsv = if ($Arg2) { $Arg2 } else { Join-Path $scriptDir "$Arg1.csv" }
    $pack = Load-PackJson $packPath
    $rows = foreach ($k in ($pack.Translations.Keys | Sort-Object)) {
        $v = $pack.Translations[$k]
        [pscustomobject]@{
            Key         = $k.Replace("`r`n", '\r\n').Replace("`n", '\n')
            Translation = $v.Replace("`r`n", '\r\n').Replace("`n", '\n')
            Status      = if ([string]::IsNullOrWhiteSpace($v)) { 'TODO' } else { 'OK' }
        }
    }
    $csvText = ($rows | ConvertTo-Csv -NoTypeInformation) -join "`r`n"
    [System.IO.File]::WriteAllText($outCsv, $csvText, $utf8Bom)
    Write-Host "Exported $($rows.Count) rows -> $outCsv"
}
elseif ($Action -eq 'import-csv') {
    $csvPath = $Arg1
    if (-not (Test-Path $csvPath)) { $csvPath = Join-Path $scriptDir $Arg1 }
    if (-not (Test-Path $csvPath)) { throw "CSV not found: $csvPath" }
    $langCode = if ($Arg2) { $Arg2 } else { [System.IO.Path]::GetFileNameWithoutExtension($csvPath) }
    $packPath = Join-Path $langDir "$langCode.json"
    if (-not (Test-Path $packPath)) { throw "Target language pack not found: $packPath" }

    $pack = Load-PackJson $packPath
    $rows = Import-Csv $csvPath
    $updated = 0; $warnings = 0
    foreach ($r in $rows) {
        $k = ([string]$r.Key).Replace('\r\n', "`r`n").Replace('\n', "`n")
        $v = ([string]$r.Translation).Replace('\r\n', "`r`n").Replace('\n', "`n")
        if ([string]::IsNullOrEmpty($k)) { continue }
        # 校验 {0}/{1} 占位符一致性
        $phOrig = ([regex]::Matches($k, '\{\d+(?:[:,][^}]*)?\}') | ForEach-Object { $_.Value }) -join ','
        $phTrans = ([regex]::Matches($v, '\{\d+(?:[:,][^}]*)?\}') | ForEach-Object { $_.Value }) -join ','
        if (-not [string]::IsNullOrWhiteSpace($v) -and $phOrig -ne $phTrans) {
            Write-Warning "Placeholder mismatch for '$k' (orig=[$phOrig] vs trans=[$phTrans])"
            $warnings++
        }
        if ($pack.Translations[$k] -ne $v) {
            $pack.Translations[$k] = $v
            $updated++
        }
    }
    Save-PackJson $packPath $pack.Meta $pack.Translations
    Write-Host "Imported $csvPath -> $packPath | Updated: $updated | Placeholder warnings: $warnings"
}
