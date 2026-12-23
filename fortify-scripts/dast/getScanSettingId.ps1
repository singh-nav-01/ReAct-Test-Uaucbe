#version2.1
Param(
    [string]$SscCiToken,
    [string]$dastApiUrl,
    [string]$projectVersionId
)
# Set Header
$headers = @{
    "Authorization" = "FORTIFYTOKEN $($SscCiToken)"
    "Accept" = "application/json"
}
# Invoke API Call
$response = Invoke-RestMethod -Method GET -Uri "$($dastApiUrl)/application-versions/$projectVersionId/scan-settings" -Headers $headers -ContentType "application/json-patch+json" -Body ($body | ConvertTo-Json)
$scanSettingId = $response.items[0].id
Write-Host "Scan Setting ID: $scanSettingId"
Write-Host "##vso[task.setvariable variable=scanSettingId;isOutput=true]$scanSettingId"