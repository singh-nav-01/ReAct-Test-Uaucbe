#version2.2
Param(
    [string]$sscCiToken,
    [string]$scanTaskId,
    [string]$dastApiUrl,
    [Parameter(Mandatory=$false)][string]$failPipeline = "no"
)
$headers = @{
    "Authorization" = "FORTIFYTOKEN $($SscCiToken)"
    "Accept" = "text/plain"
}
$url = "$($dastApiUrl)/scans/$($scanTaskId)/scan-summary"
$response = Invoke-RestMethod -Method GET -Uri $url -Headers $headers -UseBasicParsing
# Set Value
$criticalcount = $response.item | Select-Object -ExpandProperty criticalCount
$highcount = $response.item | Select-Object -ExpandProperty highCount
$mediumcount = $response.item | Select-Object -ExpandProperty mediumCount
$lowcount = $response.item | Select-Object -ExpandProperty lowCount
# Display security weaknesses
Write-Host "Number of security weaknesses =>"
Write-Host "Critical Count: $($criticalcount -replace '\r\n|\r|\n', '')"
Write-Host "High Count: $($highcount -replace '\r\n|\r|\n', '')"
Write-Host "Medium Count: $($mediumcount -replace '\r\n|\r|\n', '')"
Write-Host "Low Count: $($lowcount -replace '\r\n|\r|\n', '')"
# Fail the task if the critical/high/medium/low count is not 0
if($criticalcount -ne 0 -or $highcount -ne 0 -or $mediumcount -ne 0 -or $lowcount -ne 0) {
    if ($failPipeline -eq "no") {
        Write-Host "##vso[task.logissue type=warning;]There is at least 1 critical/high/medium/low level security weakness is detected. Kindly resolve the critical/high/medium/low level vulnerability prior to production deployment"
        exit 0
    } else {
        Write-Host "##vso[task.logissue type=error;]Pipeline failed. There is at least 1 critical/high/medium/low level security weakness is detected. Kindly resolve the critical/high/medium/low level vulnerability prior to production deployment"
        exit 0
    }
} else {
    # No Block
    exit 0
}
continueOnError: true  # Continue with the next task even if this task fails