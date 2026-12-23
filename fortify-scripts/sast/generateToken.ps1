#version2.1
Param(
    [string]$username,
    [string]$password,
    [string]$tokenType,
    [string]$tokenDescription,
    [string]$sscApiUrl,
    [string]$encode
)
# Generate UnifiedLoginToken
# Invoke API Call
$url = "$($sscApiUrl)/tokens"
$encodedCreds = [System.Convert]::ToBase64String([System.Text.Encoding]::ASCII.GetBytes("$($username):$($password)"))
$headers = @{
    "Authorization" = "Basic $encodedCreds"
    "Content-Type" = "application/json"
}
$body = @{
  "type" = "$($tokenType)"
  "description" = "$($tokenDescription)"
} | ConvertTo-Json -Depth 10
$response = Invoke-RestMethod -Method POST -Uri $url -Headers $headers -Body $body
$token = $response.data[0].token
Write-Host $token
if ($encode -eq 'no') {
    $token = [Text.Encoding]::Utf8.GetString([Convert]::FromBase64String($token))
    Write-Host $token
}
Write-Host "##vso[task.setvariable variable=$($tokenType);isOutput=true]$token"