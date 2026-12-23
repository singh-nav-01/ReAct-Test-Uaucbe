#version1.0
Param(
    [string]$personaUrl,
    [string]$bearerToken
)
$headers = @{
    "Authorization" = "Bearer $($bearerToken)"
}
# Invoke API call to generate persona token
$response = Invoke-RestMethod -Method GET -Uri "$($personaUrl)" -Headers $headers
$authPersonaToken = $response.result.personaToken
Write-Host "Persona Token: $authPersonaToken"
Write-Host "##vso[task.setvariable variable=authPersonaToken;isOutput=true]$authPersonaToken"