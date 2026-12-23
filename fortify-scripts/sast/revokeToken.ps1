#version2.1
Param(
    [string]$username,
    [string]$password,
    [string]$token,
    [string]$sscApiUrl,
    [string]$encode
)
# Revoke Token
# Invoke API Call
$url = "$($sscApiUrl)/tokens/action/revoke"
$encodedCreds = [System.Convert]::ToBase64String([System.Text.Encoding]::ASCII.GetBytes("$($username):$($password)"))
$headers = @{
    "Authorization" = "Basic $encodedCreds"
    "Content-Type" = "application/json"
}
if ($encode -eq 'no') {
    $token = [Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes($token))
}
$body = @{
  "tokens" = @($($token))
} | ConvertTo-Json -Depth 10
$response = Invoke-RestMethod -Method POST -Uri $url -Headers $headers -Body $body 
Write-Host $response.responseCode