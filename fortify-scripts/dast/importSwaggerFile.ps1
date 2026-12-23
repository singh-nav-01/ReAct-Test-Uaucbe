#version1.0
Param(
    [string]$sscCiToken,
    [string]$dastApiUrl,
    [string]$scanSettingId,
    [string]$swaggerFileName,
    [string]$swaggerFileType,
    [string]$applicationVersionId

)

# Set Header
$headers = @{
    "Authorization" = "FORTIFYTOKEN $($SscCiToken)"
    "Accept" = "application/json"
}

$file = $(Get-Item $($swaggerFilename))
$fileLength = $file.Length
$extension = [System.IO.Path]::GetExtension($file)

# Upload Session
$bodyp1 = @{
    "applicationVersionId" = $applicationVersionId
    "fileName" = "$swaggerFilename"
    "fileExtension" = "$extension"
    "fileType" = $swaggerFileType
    "fileLength" = "$fileLength"
} | ConvertTo-Json

try{

    #$response = Invoke-RestMethod -Method POST -Uri "$($dastApiUrl)/application-version-binary-files/upload-session" -Headers $headers -ContentType "application/json" -Body $bodyp1
    $url1 = "$dastApiUrl/application-version-binary-files/upload-session"

    $response1 = Invoke-RestMethod -Uri $url1 -Method POST -Headers $headers -ContentType "application/json" -Body $bodyp1
    Write-Host "Upload Session for $swaggerFilename is successfully updated - $response1"

}
catch{
    Write-Host "Upload Session for $swaggerFilename is updated failed - $response1"
    Write-Host "Error: $($_.Exception.Message)"
    exit 1
}


$headers2 = @{
    "Authorization" = "FORTIFYTOKEN $($SscCiToken)"
    "Accept" = "*/*"
}

# Upload Swagger file
try{

    $uploadSessionId = $response1.id
    $uploadUri = "$dastApiUrl/application-version-binary-files/upload?applicationVersionId=$applicationVersionId&sessionId=$uploadSessionId&offset=0"
    

    Write-Host "UploadURI: $uploadUri"

    $fileContent = [System.IO.File]::ReadAllBytes($file)    
    $response2 = Invoke-RestMethod -Uri $uploadUri -Method POST -Headers $headers2 -Body $fileContent -ContentType "application/octet-stream"

    
    Write-Host "Upload file for $swaggerFilename is successfully - $response2 - Id=$response2.id"

}
catch{
    Write-Host "Upload file for $swaggerFilename is updated failed - $response2"
    Write-Host "Error: $($_.Exception.Message)"
    exit 1
}


# Invoke API Call
$scanSettingUrl = "$dastApiUrl/application-version-scan-settings/$scanSettingId"
$response3 = Invoke-RestMethod -Method GET -Uri $scanSettingUrl -Headers $headers -UseBasicParsing

#Update file Upload Id
$response3.scanSettings.apiDefinitionBinaryFileId = $response2.id
$scanresponse = $response3 | ConvertTo-Json -Depth 10

$scanSettingNameSSC = $response3.name

try {

    $response4 = Invoke-RestMethod -Method PUT -Uri $scanSettingUrl -Headers $headers -ContentType "application/json" -Body $scanresponse
    Write-Host "Scan Setting for $scanSettingNameSSC is successfully updated - $response4"
} catch {
    Write-Host "Scan Setting for $scanSettingNameSSC is update failed - $response4"
    Write-Host "Error: $($_.Exception.Message)"
    exit 1
}

