#version2.1
Param(
    [string]$username,
    [string]$password,
    [string]$token,
    [string]$sscApiUrl
)
# Revoke Token
# Invoke API Call
$url = "$($sscApiUrl)/tokens/action/revoke"
$encodedCreds = [System.Convert]::ToBase64String([System.Text.Encoding]::ASCII.GetBytes("$($username):$($password)"))
$headers = @{
    "Authorization" = "Basic $encodedCreds"
    "Content-Type" = "application/json"
}
$body = @{
  "tokens" = @($($token))
} | ConvertTo-Json -Depth 10
$response = Invoke-RestMethod -Method POST -Uri $url -Headers $headers -Body $body 
Write-Host $response.responseCode