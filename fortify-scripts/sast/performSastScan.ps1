#version2.2
Param(
    [Parameter(Mandatory=$false)][string]$scanTarget = "",
    [Parameter(Mandatory=$false)][string]$scanExclusion = "",
    [string]$scanCentralSastUrl,
    [string]$ssctoken,
    [string]$sscUrl,
    [string]$application,
    [string]$applicationVersion,
    [string]$sscUploadToken,
    [string]$outputFile,
    [string]$logFile
)
#set script parameter
$programPath = "& 'C:\Program Files\Fortify\Fortify_ScanCentral_Client_23.1.0_x64\bin\scancentral.bat' -url '$scanCentralSastUrl' -ssctoken '$ssctoken' -sscurl '$sscUrl'"
$params = ""
$params += " start"
$params += " --build-tool " + "none"
$params += " --application " + "'$application'"
$params += " --application-version " + "'$applicationVersion'"
$params += " --upload-to-ssc"
$params += " --ssc-upload-token " + "'$ssctoken'"
$params += " -block"
$params += " --output-file " + "'$outputFile'"
$params += " --log-file " + "'$logFile'"
#Converting path into list
$DirectoryList = $scanTarget -split "/"
$count = 0
$currentDirectory = Get-Location
$addedPath = ""
$continue = "true"
#Scan Target
while ($continue -eq "true" -and $scanTarget -ne "") { 
    Get-ChildItem -Path $currentDirectory | ForEach-Object {
        # construct exclusion
        $excludeParams =  $addedPath + "/" + $_.Name
        if (-not($_.Name -eq $DirectoryList[$count])){
            $params += " -exclude " + "'" + "." + $excludeParams + "'"
        }
    }
    #Update currentDirectory path
    $currentDirectory = Join-Path -Path $currentDirectory -ChildPath $DirectoryList[$count]
    $addedPath += "/" + $DirectoryList[$count]
    $count += 1
    if ($count -ge $DirectoryList.Count) {
        $continue = "false"
    }  
}
#Scan Exclusion
if ($scanExclusion -ne "") {
    $scanExclusion -split "," | ForEach-Object { 
        $params += " -exclude " + "'" + $_.Trim() + "'"
    }
}
$script = "$programPath$params"
Write-Host "Executing command:"$script
Invoke-Expression $script