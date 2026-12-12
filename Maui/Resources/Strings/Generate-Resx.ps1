param(
	[Parameter(Mandatory=$true)][string]$Code,
	[Parameter(Mandatory=$true)][string]$TranslationFile
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$deFile = Join-Path $root "AppResources.resx"
$outFile = Join-Path $root "AppResources.$Code.resx"

# Load German source to get exact key order and as fallback
$deXml = New-Object System.Xml.XmlDocument
$deXml.Load($deFile)

# Load translations (key=|=value, same separator as export, one entry per line, value may NOT contain real newlines - use \n literal)
$translations = @{}
foreach ($line in Get-Content -Path $TranslationFile -Encoding UTF8) {
	if ($line -match '^(.*?)=\|=(.*)$') {
		$k = $matches[1]
		$v = $matches[2] -replace '\\n', "`r`n"
		$translations[$k] = $v
	}
}

$sw = New-Object System.IO.StreamWriter($outFile, $false, (New-Object System.Text.UTF8Encoding $false))
$sw.WriteLine('<?xml version="1.0" encoding="utf-8"?>')
$sw.WriteLine('<root>')
$sw.WriteLine('  <resheader name="resmimetype"><value>text/microsoft-resx</value></resheader>')
$sw.WriteLine('  <resheader name="version"><value>2.0</value></resheader>')
$sw.WriteLine('  <resheader name="reader"><value>System.Resources.ResXResourceReader, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089</value></resheader>')
$sw.WriteLine('  <resheader name="writer"><value>System.Resources.ResXResourceWriter, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089</value></resheader>')

$missing = @()
foreach ($d in $deXml.root.data) {
	$name = $d.name
	$value = $translations[$name]
	if ($null -eq $value) {
		$value = $d.value
		$missing += $name
	}
	$escaped = [System.Security.SecurityElement]::Escape($value)
	$sw.WriteLine('  <data name="' + $name + '" xml:space="preserve">')
	$sw.WriteLine('    <value>' + $escaped + '</value>')
	$sw.WriteLine('  </data>')
}
$sw.WriteLine('</root>')
$sw.Close()

Write-Host "Created $outFile. Missing/fallback keys: $($missing.Count)"
