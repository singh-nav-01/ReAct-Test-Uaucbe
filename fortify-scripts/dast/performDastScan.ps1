#version2.1
Param(
    [string]$sscCiToken,
    [string]$ciCdToken,
    [string]$settingNameSsc,
    [string]$dastApiUrl
)
$headers = @{ "Authorization" = "FORTIFYTOKEN $($sscCiToken)" }
$body = @{
    cicdToken = "$($ciCdToken)"
    name = "$($settingNameSSC)"
    scannerId = "0"
    useAssignedScannerOnly = "true"
    overrides = @{
        dataRetentionDays = "0"
        scanPriority = "5"
        scanMode = "2"
    }
}
$response = Invoke-RestMethod -Method POST -Uri "$($dastApiUrl)/scans/start-scan-cicd" -Headers $headers -ContentType "application/json-patch+json" -Body ($body | ConvertTo-Json)
$taskId = $response.id
Write-Host "Scan Task ID: $taskId"
Write-Host "##vso[task.setvariable variable=ScanTaskId;isOutput=true]$taskId"