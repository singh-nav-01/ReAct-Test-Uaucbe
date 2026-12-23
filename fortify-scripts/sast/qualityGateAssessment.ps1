#version2.2
Param(
    [string]$sscCiToken,
    [string]$projectVersionId,
    [string]$sscApiUrl,
    [Parameter(Mandatory=$false)][string]$failPipeline = "no"
)
# Set Header
$headers = @{
    "Authorization" = "FortifyToken $($SscCiToken)"
    "Accept" = "application/json"
}
# Invoke API Call 
$url = "$($sscApiUrl)/projectVersions/$($projectVersionId)/issues?start=0&limit=-1&showhidden=false&showremoved=false&showsuppressed=false&showshortfilenames=false"
$response = Invoke-RestMethod -Method GET -Uri $url -Headers $headers -UseBasicParsing
# Set Initial Value
$criticalCount = 0
$highCount = 0
$mediumCount = 0
$lowCount = 0
$response.data | ForEach-Object {
    if($_.engineType -eq "SCA") {
        if ($_.enginePriority -eq "Critical") { $criticalCount+= 1 }
        if ($_.enginePriority -eq "High") { $highCount+= 1 }
        if ($_.enginePriority -eq "Medium") { $mediumCount+= 1 }
        if ($_.enginePriority -eq "Low") { $lowCount+= 1 }
    } 
}   
# Display security weaknesses
Write-Host "Number of security weaknesses =>" 
Write-Host "Critical Count: $criticalCount"
Write-Host "High Count: $highCount"
Write-Host "Medium Count: $mediumCount"
Write-Host "Low Count: $lowCount"
# Fail the task if the critical count is not 0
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