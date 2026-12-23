#version1.0
<#
Please add the swaggerUrl, user and pass to the pipeline variables, then use as the parameter of the script
.EXAMPLE
    dowload-swaggerfile-basicauthen.ps1 https://petstore.swagger.io/v2/swagger.json username password
#>
Param (
    [string]$swaggerUrl,
    [string]$user = "",
    [string]$pass = "",
    [string]$path = ""
    
)

if ($swaggerUrl.Length -eq 0) {
    throw "unable to determine the swagger url."
}

Write-Host "Swagger url: $swaggerUrl"
Write-Host "username: $user"

Write-Host "Start to download the swagger file and save to this filename '$path'"

$webClient = New-Object System.Net.WebClient

$webClient.Credentials = New-Object System.Net.NetworkCredential("$user", "$pass") 

$webClient.DownloadFile("$swaggerUrl", $path)

Write-Host "Download the swagger file: done"