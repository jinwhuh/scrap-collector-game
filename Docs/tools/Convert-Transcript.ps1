<#
.SYNOPSIS
    Turns a Claude Code session export (.zip from the app's Export, or a raw .jsonl)
    into a readable Markdown transcript for the course submission.

.EXAMPLE
    .\Docs\tools\Convert-Transcript.ps1 -Source "$HOME\Downloads\session-export-123.zip" -Name 2026-12-07_player-movement

    Writes Docs\Transcripts\<Name>\transcript.md and keeps a copy of the original export
    next to it as session-export.zip.
#>
param(
    [Parameter(Mandatory = $true)][string]$Source,
    [Parameter(Mandatory = $true)][string]$Name,
    [int]$MaxToolOutput = 600
)

$ErrorActionPreference = "Stop"
$docs = Split-Path $PSScriptRoot -Parent
$outDir = Join-Path $docs "Transcripts\$Name"
New-Item -ItemType Directory -Force $outDir | Out-Null

# Read the JSONL, from inside the zip if needed
if ($Source -like "*.zip") {
    $zipCopy = Join-Path $outDir "session-export.zip"
    if ((Resolve-Path $Source).Path -ne $zipCopy) { Copy-Item $Source $zipCopy -Force }
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $zip = [IO.Compression.ZipFile]::OpenRead($zipCopy)
    try {
        $entry = $zip.GetEntry("transcript.jsonl")
        $reader = New-Object IO.StreamReader($entry.Open(), [Text.Encoding]::UTF8)
        $raw = $reader.ReadToEnd(); $reader.Dispose()
    } finally { $zip.Dispose() }
    $lines = $raw -split "`n"
} else {
    $lines = Get-Content $Source -Encoding UTF8
}

function Clean([string]$t) {
    $t = [regex]::Replace($t, '(?s)<system-reminder>.*?</system-reminder>', '')
    return $t.Trim()
}
function Clip([string]$t, [int]$n) {
    if ($t.Length -le $n) { return $t }
    return $t.Substring(0, $n) + "`n… (truncated, $($t.Length) chars total)"
}

$skipIds = @{}
$sb = New-Object Text.StringBuilder
[void]$sb.AppendLine("# Claude Code transcript: $Name")
[void]$sb.AppendLine("")
[void]$sb.AppendLine("Converted from the Claude Code session export. The model's private reasoning is omitted;")
[void]$sb.AppendLine("tool outputs are shortened. The full original is in ``session-export.zip``.")
[void]$sb.AppendLine("")

foreach ($line in $lines) {
    if (-not $line.Trim()) { continue }
    try { $o = $line | ConvertFrom-Json } catch { continue }   # skip truncated metadata lines
    if ($o.type -ne "user" -and $o.type -ne "assistant") { continue }
    if ($o.isMeta) { continue }
    $c = $o.message.content

    if ($o.type -eq "user" -and $c -is [string]) {
        $t = Clean $c
        if ($t) { [void]$sb.AppendLine("---`n`n## User`n`n$t`n") }
        continue
    }
    foreach ($b in @($c)) {
        switch ($b.type) {
            "text" {
                $t = Clean $b.text
                if (-not $t) { break }
                if ($o.type -eq "user") { [void]$sb.AppendLine("---`n`n## User`n`n$t`n") }
                else { [void]$sb.AppendLine("**Claude:**`n`n$t`n") }
            }
            "tool_use" {
                $i = $b.input
                $what = if ($i.description) { $i.description } elseif ($i.file_path) { $i.file_path } elseif ($i.query) { $i.query } else { "" }
                $detail = if ($i.command) { "`n``````powershell`n$($i.command)`n``````" } else { "" }
                if ($b.name -like "mcp__ccd_turn__*") { $skipIds[$b.id] = $true; break }   # app task-list bookkeeping
                [void]$sb.AppendLine("> **Tool: $($b.name)** $what$detail`n")
            }
            "tool_result" {
                if ($skipIds.ContainsKey($b.tool_use_id)) { break }
                $r = if ($b.content -is [string]) { $b.content } else { (@($b.content) | Where-Object { $_.type -eq "text" } | ForEach-Object { $_.text }) -join "`n" }
                $r = Clean $r
                if (-not $r) { break }
                $label = if ($b.is_error) { "Result (error)" } else { "Result" }
                [void]$sb.AppendLine("<details><summary>$label</summary>`n`n``````text`n$(Clip $r $MaxToolOutput)`n``````" + "`n</details>`n")
            }
        }
    }
}

$md = Join-Path $outDir "transcript.md"
[IO.File]::WriteAllText($md, $sb.ToString(), (New-Object Text.UTF8Encoding $false))
"Wrote $md ($([math]::Round((Get-Item $md).Length / 1KB)) KB)"
