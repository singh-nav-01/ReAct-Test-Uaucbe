#version2.2
Param(
    [string]$tokenUrl,
    [string]$clientId,
    [Parameter(Mandatory=$false)][string]$clientSecret = "", 
    [string]$grantType,
    [Parameter(Mandatory=$false)][string]$scope = "",
    [Parameter(Mandatory=$false)][string]$username = "",
    [Parameter(Mandatory=$false)][string]$password = ""
)
$tokenData = @{
    username = "$($username)"
    password = "$($password)"
    client_id = "$($clientId)"
    client_secret = "$($clientSecret)"
    grant_type = "$($grantType)"
    scope = "$($scope)"
}
#Intialize token value
$accessToken = ""
$idToken = ""
# Skip certificate validation check - comment if not needed 
[System.Net.ServicePointManager]::ServerCertificateValidationCallback = {$true}
# Invoke API call to generate bearer token
$response = Invoke-RestMethod -Method POST -Uri "$($tokenUrl)" -ContentType "application/x-www-form-urlencoded" -Body $tokenData
$accessToken = $response.access_token
$idToken = $response.id_token
#Write-Host "Bearer Token: $accessToken"
Write-Host "##vso[task.setvariable variable=accessToken;isOutput=true]$accessToken"
Write-Host "##vso[task.setvariable variable=idToken;isOutput=true]$idToken"