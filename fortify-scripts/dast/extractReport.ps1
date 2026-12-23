#version2.2
Param(
    [string]$sscCiToken,
    [string]$scanTaskId,
    [string]$defaultWorkingDirectory,
    [string]$dastApiUrl,
    [string]$dastResultName
)
$headers = @{
    "Authorization" = "FORTIFYTOKEN $($sscCiToken)"
    "Accept" = "text/plain"
}
$url = "$($dastApiUrl)/scans/$($scanTaskId)/download-fpr"
Invoke-RestMethod -Method GET -Uri $url -Headers $headers -OutFile "$($defaultWorkingDirectory)/$($dastResultName)"