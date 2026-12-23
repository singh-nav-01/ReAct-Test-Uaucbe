#version2.2
Param(
    [string]$sscCiToken,
    [string]$scanTaskId,
    [string]$dastApiUrl
)
$headers = @{
    "Authorization" = "FORTIFYTOKEN $($sscCiToken)"
    "Accept" = "application/json"
}
$url = "$($dastApiUrl)/scans/$($ScanTaskId)/scan-summary" 
$urlRetry = "$($dastApiUrl)/scans/$($ScanTaskId)/scan-action"
$scanCompleted = $false
$pollAttempts =0
while (!$scanCompleted -and $pollAttempts -lt 3) {
    try {
        $response = Invoke-RestMethod -Method GET -Uri $url -Headers $headers -UseBasicParsing
        $scanstatus = $response.item | Select-Object -ExpandProperty scanStatusTypeDescription
        Write-Host "Scan Status: $($scanstatus -replace '\r\n|\r|\n', '')" 
        if ($scanstatus -eq "Complete") {
            Write-Host "Scan is complete and published"
            $scanCompleted = $true
        } elseif ($scanstatus -eq "ImportScanResultsFailed") {
            Write-Host "Scan Import Failed. Retrying..."
            $pollAttempts++
            $retryRequestBody = @{
                scanActionType = "5"
            }
            $retryResponse = Invoke-RestMethod -Method POST -Uri $urlRetry -Headers $headers -UseBasicParsing -ContentType "application/json-patch+json" -Body ($retryRequestBody | ConvertTo-Json)
            Write-Host "Retried to import the scan result. Response: $($retryResponse -replace '\r\n|\r|\n', '')"
        } elseif ($scanstatus -eq "FailedToStart" -or $scanstatus -eq "ForcedComplete" -or $scanstatus -eq "FailedToResume" -or $scanstatus -eq "Interrupted" -or $scanstatus -eq "LicenseUnavailable" -or $scanstatus -eq "Paused" -or $scanstatus -eq "Unknown"){
            Write-Host "Scan failed. Retrying..."
            $pollAttempts++
        }
    }
    catch {
        Write-Host "Error occurred while polling scan status: $($_.Exception.Message)"
        Write-Host "Scan failed. Retrying..."
        $pollAttempts++
    }
    Start-Sleep -Seconds 60
}
if (!$scanCompleted) {
    Write-Host "Scan status failed to update after $pollAttempts attempts. Task failed."
    Write-Host "##vso[task.complete result=Failed;]Scan status failed to update." 
} else {
    Write-Host "Moving to the next task..."
}