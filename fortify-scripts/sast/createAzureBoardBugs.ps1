#version2.2
Param(
    [string]$sscCiToken,
    [string]$projectVersionId,
    [string[]]$createBugForType,
    [string[]]$createBugForCriticality,
    [string]$pat,
    [string]$unifiedLoginToken,
    [string]$definitionId,
    [string]$teamProject,
    [string]$applicationName,
    [string]$sscApiUrl,
    [string]$organizationName,
    [Parameter(Mandatory=$false)][string]$limitBug = -1,
    [Parameter(Mandatory=$false)][string]$workitemArea = "",
    [Parameter(Mandatory=$false)][string]$workitemIteration = ""
)

# Get Issues Details
$headers = @{
    "Authorization" = "FortifyToken $($sscCiToken)"
    "Accept" = "application/json"
}
# Get Issues
# Invoke API Call
$url = "$($sscApiUrl)/projectVersions/$($projectVersionId)/issues?start=0&limit=-1&showhidden=false&showremoved=false&showsuppressed=false&showshortfilenames=false"
$response = Invoke-RestMethod -Method GET -Uri $url -Headers $headers -UseBasicParsing
# Initialise Issues Dictionary
$issues = @()
Write-Host "Retrieving issues from Fortify SSC ......"
Write-Host # Add a blank line as a separator
$counter = 0
$response.data | ForEach-Object {
    if ($_.engineType -in $($createBugForType) -and $_.friority -in $($createBugForCriticality)) {
        Write-Host "id = $($_.id)" 
        Write-Host "issueName = $($_.issueName)" 
        Write-Host "priority = $($_.friority)" 
        Write-Host "engineType = $($_.engineType)" 
        Write-Host "bugURL = $($_.bugURL)" 
        Write-Host "primaryRuleGuid = $($_.primaryRuleGuid)"
        Write-Host "issueInstanceId = $($_.issueInstanceId)"
        Write-Host # Add a blank line as a separator
        $data = @{}         
        $data.add("id",$($_.id))
        $data.add("issueName",$($_.issueName))
        $data.add("priority",$($_.friority))
        $data.add("engineType",$($_.engineType))
        $data.add("bugURL",$($_.bugURL))
        $data.add("primaryRuleGuid",$($_.primaryRuleGuid))
        $data.add("issueInstanceId",$($_.issueInstanceId))
        if ($limitBug -gt 0) {
            if ($counter -lt $limitBug) {
                $issues += $data
                $counter += 1
            }
        }
        else {
            $issues += $data  
        }    
    }
}

$headers = @{
    "Authorization" = "FortifyToken $($unifiedLoginToken)" #Unified Login Token
    "Accept" = "application/json"
    "Content-Type" = "application/json" 
}
# Create Bug in AzureDevOps
# Invoke API Call
$url = "$($sscApiUrl)/projectVersions/$($projectVersionId)/issues/action/fileBug"
Write-Host "Submitting bugs into AzureDevOps Board......"
Write-Host # Add a blank line as a separator
$issues | ForEach-Object {
    Write-Host "Submitting bug for issue instance id: " $_.issueInstanceId
    #configure scanType
    $scanType = $_.engineType
    if ($_.engineType -eq "WEBINSPECT") {
        $scanType = "DAST"
    }
    if ($_.engineType -eq "SCA") {
        $scanType = "SAST"
    }
    $bugParams = @(
        @{
            "bugParamType" = "BUGPARAM_CHOICE"
            "identifier" = "Collection"
            "required" = $true
            "displayLabel" = "Organization (Collection)"
            "value" = "$organizationName"
            "description" = "Organization:`nfor Azure DevOps Services new URL format`nCollection:`nfor Azure DevOps Services old URL format or Azure Server.)"
            "maxLength" = -1
            "choiceList" = @("$organizationName")
            "hasDependentParams" = $true
        },
        @{
              "bugParamType" = "BUGPARAM_CHOICE"
              "identifier" = "System.TeamProject"
              "required" = $true
              "displayLabel" = "Project"
              "value" = "$teamProject"
              "description" = $null
              "maxLength" = -1
              "choiceList" = @("$teamProject")
              "hasDependentParams" = $true
        },
        @{
              "bugParamType" = "BUGPARAM_CHOICE"
              "identifier" = "System.WorkItemType"
              "required" = $true
              "displayLabel" = "Work Item Type"
              "value" = "Bug"
              "description" = $null
              "maxLength" = -1
              "choiceList" = @("Bug")
              "hasDependentParams" = $true
        },
        @{
              "bugParamType" = "BUGPARAM_TEXT"
              "identifier" = "System.Title"
              "required" = $true
              "displayLabel" = "Title"
              "value" = "[Fortify $scanType] #if(`$issues.size() == 1)`n`$issues.get(0).get(`"ATTRIBUTE_CATEGORY`") in `$issues.get(0).get(`"ATTRIBUTE_FILE`")`n#else`n`$ATTRIBUTE_CATEGORY`n#end`n - PipelineID $definitionId `n##This pre-defined template renders a single line for `"Title`" "
              "description" = $null
              "maxLength" = -1
              "choiceList" = $null
              "hasDependentParams" = $false
        },
        @{
              "bugParamType" = "BUGPARAM_CHOICE"
              "identifier" = "Workitem.Priority"
              "required" = $false
              "displayLabel" = "Priority"
              "value" = "3"
              "description" = $null
              "maxLength" = -1
              "choiceList" = @("1","2","3","4")
              "hasDependentParams" = $false
        },
        @{
              "bugParamType" = "BUGPARAM_CHOICE"
              "identifier" = "Workitem.Severity"
              "required" = $false
              "displayLabel" = "Severity"
              "value" = "3 - Medium"
              "description" = $null
              "maxLength" = -1
              "choiceList" = @("1 - Critical","2 - High","3 - Medium","4 - Low")
              "hasDependentParams" = $false
        },
        @{
              "bugParamType" = "BUGPARAM_TEXTAREA"
              "identifier" = "System.Tags"
              "required" = $true
              "displayLabel" = "Description"
              "value" = "$applicationName"
              "description" = $null
              "maxLength" = -1
              "choiceList" = $null
              "hasDependentParams" = $false
        }
        @{
              "bugParamType" = "BUGPARAM_TEXTAREA"
              "identifier" = "Microsoft.VSTS.TCM.SystemInfo"
              "required" = $true
              "displayLabel" = "Description"
              # "value" = "Testing"
              "value" = "#set(`$linefeed = `$newline) `n#set(`$newline = `$linebreak) `n#macro(format `$attrib) `n `$attrib.replace(`$linefeed, `$linebreak) `$newline `$newline `n#end `n#macro(addcontent `$attrib) `n#if(`$is.get(`$attrib)) #format(`$html.escapeHtmlAndXmlCharacters(`$is.get(`$attrib))) `n#end `n#end `n `$newline `n#if(`$issues.size() == 1) `n#set(`$is=`$issues.get(0)) `n#addcontent(`"ISSUE_DESCRIPTION`") `n`Issue Link - #if(`$is.get(`"ISSUE_DEEPLINK`")) #format(`$html.link(`$is.get(`"ISSUE_DEEPLINK`"))) #end `nIssue Instance Id - #addcontent(`"ATTRIBUTE_INSTANCE_ID`") `nFile Name - #addcontent(`"ATTRIBUTE_FILE`") `nLine Number - #addcontent(`"ATTRIBUTE_LINE`") `nIssue Category - #addcontent(`"ATTRIBUTE_CATEGORY`")  `nApplication Name - #addcontent(`"PROJECT_NAME`")  `nApplication Version Name - #addcontent(`"PROJECTVERSION_NAME`") `nIssue Detail - #addcontent(`"ISSUE_DETAIL`") `nIssue Recommendation - `$newline#addcontent(`"ISSUE_RECOMMENDATION`") `n#else `nIssue Listing `n `$newline  `$newline `n#foreach(  `$is in  `$issues ) `nIssue Link - #if ( `$is.get(`"ISSUE_DEEPLINK`")) `$html.link(`$is.get(`"ISSUE_DEEPLINK`")) `$newline File Name - #addcontent(`"ATTRIBUTE_FILE`") #end `n#end `n#end `n##This is the pre-defined velocity template for `"Description`". `n##Use the SSC Administration page to manage or customize bugfield templates."
              "description" = $null
              "maxLength" = -1
              "choiceList" = $null
              "hasDependentParams" = $false
        }
        @{
              "bugParamType" = "BUGPARAM_TEXTAREA"
              "identifier" = "System.IterationPath"
              "required" = $false
              "displayLabel" = "Iteration Path"
               "value" = "$workitemIteration"
              "description" = $null
              "maxLength" = -1
              "hasDependentParams" = $false
        }
        @{
              "bugParamType" = "BUGPARAM_TEXTAREA"
              "identifier" = "System.AreaPath"
              "required" = $false
              "displayLabel" = "Area Path"
              "value" = "$workitemArea"
              "description" = $null
              "maxLength" = -1
              "hasDependentParams" = $false
        }
    )
    # Construct the bug creation request body
    $bugCreationRequestBody = @{
        "bugParams" = $bugParams
        "issueInstanceIds" = @("$($_.issueInstanceId)")
        "password" = $($pat)
        "username" = "admin"
    } | ConvertTo-Json -Depth 10
    if($($_.issueInstanceId) -ne "") {
        $issueInstanceId = $_.issueInstanceId
        try {
            Write-Host "Making API request to create bug for Issue Instance ID $issueInstanceId"
            $response = Invoke-RestMethod -Uri $url -Method POST -Headers $headers -Body $bugCreationRequestBody -UseBasicParsing
            Write-Host "$response"
            Write-Host "Bug successfully created for Issue Instance Id: $issueInstanceId"
            Write-Host # Add a blank line as a separator
        } catch {
            Write-Host "Error: $($_.Exception.Message)"
            Write-Host "Please verify that bug has not been created for Issue Instance ID $issueInstanceId in Fortify SSC"
            Write-Host # Add a blank line as a separator
            return
        }
    }
}