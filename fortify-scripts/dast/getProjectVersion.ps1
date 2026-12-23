#version2.1
Param(
    [string]$sscCiToken,
    [string]$applicationName,
    [string]$applicationVersion,
    [string]$sscApiUrl
)
# Get Project Id
# Set Header
$headers = @{
    "Authorization" = "FortifyToken $($sscCiToken)"
    "Accept" = "application/json"
}
# Invoke API Call
$url = "$($sscApiUrl)/projects?q=$applicationName&fulltextsearch=true"
$response = Invoke-RestMethod -Method GET -Uri $url -Headers $headers -UseBasicParsing
$projectId = $response.data[0].id
if ($projectId -eq "") {
   Write-Host "Project Id cannot be found for this" $applicationName
   exit 1
} else {
   Write-Host "Project Id:" $projectId
}

# Get Project Version Id
# Set Header
$headers = @{
    "Authorization" = "FortifyToken $($sscCiToken)"
    "Accept" = "application/json"
}
$url = "$($sscApiUrl)/projects/$projectId/versions?q=$applicationVersion&fulltextsearch=true"
$response = Invoke-RestMethod -Method GET -Uri $url -Headers $headers -UseBasicParsing
$projectVersionId = $response.data[0].id
if ($projectVersionId -eq "") {
    Write-Host "Project Version Id cannot be found for this" $applicationVersion
    exit 1
} else {
    Write-Host "Project Version Id:" $projectVersionId
    Write-Host "##vso[task.setvariable variable=projectVersionId;isOutput=true]$projectVersionId"
}