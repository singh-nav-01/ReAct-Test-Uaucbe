#version2.2
Param(
    [string]$sscCiToken,
    [string]$dastApiUrl,
    [string]$scanSettingId,
    [string]$bearerToken
)
# Set Header
$headers = @{
    "Authorization" = "FORTIFYTOKEN $($SscCiToken)"
    "Accept" = "application/json"
}
# Invoke API Call
$response = Invoke-RestMethod -Method GET -Uri "$($dastApiUrl)/application-version-scan-settings/$scanSettingId" -Headers $headers -UseBasicParsing
#Update bearer token
$response.scanSettings.apiScanConfigurationSettings.transportAuthenticationSettings.bearerAuthenticationSettings.tokenValue = $bearerToken
$scanresponse = $response | ConvertTo-Json -Depth 10

$scanSettingNameSSC = $response.name
# Invoke API call
try {
    $response = Invoke-RestMethod -Method PUT -Uri "$($dastApiUrl)/application-version-scan-settings/$scanSettingId" -Headers $headers -ContentType "application/json" -Body $scanresponse
    Write-Host "Scan Setting for $scanSettingNameSSC is successfully updated"
} catch {
    Write-Host "Scan Setting for $scanSettingNameSSC is update failed"
}