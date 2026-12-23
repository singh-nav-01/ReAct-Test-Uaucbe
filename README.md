```yaml
# Variables for pipeline inputs
parameters:
  dotnetSdkVersion: ''  # Version of .NET SDK, e.g., '6.x.x'
  sonarCloudProjectKey: ''  # Your SonarCloud project key, e.g., 'your-project-key'
  sonarCloudProjectName: ''  # Your SonarCloud project name, e.g., 'your-project-name'
  sonarExtraProperties: ''  # Extra properties for SonarCloud, e.g., 'sonar.cs.opencover.reportsPaths=$(Build.SourcesDirectory)/**/coverage.opencover.xml'
  dotnetProjects: ''  # Path to your .NET projects, e.g., '**/*.csproj'
  buildArguments: ''  # Build arguments, e.g., '--configuration $(buildConfiguration)'
  testProjects: ''  # Path to your test projects, e.g., '**/*.Tests/*.csproj'
  testArguments: ''  # Test arguments, e.g., '--configuration $(buildConfiguration) --no-build --verbosity normal --collect:"Code Coverage"'
  publishArguments: ''  # Publish arguments, e.g., '--configuration $(buildConfiguration) --output $(Build.ArtifactStagingDirectory)'
  artifactName: ''  # Name for the artifact, e.g., 'drop'
  buildConfiguration: ''  # e.g., 'Release' or 'Debug'

jobs:
- job: BuildAndScan
  displayName: 'Build, Test, and SonarCloud Scan'
  pool:
    vmImage: 'windows-latest'

  steps:
  # 1. Install .NET SDK
  - task: UseDotNet@2
    inputs:
      packageType: 'sdk'
      version: '$(dotnetSdkVersion)'  # .NET SDK version from variables
      installationPath: $(Agent.ToolsDirectory)/dotnet

  # 2. SonarCloud: Prepare analysis
  - task: SonarCloudPrepare@2
    inputs:
      SonarCloud: 'SonarCloud Connections'  # Hardcoded SonarCloud service connection name
      organization: 'digitaldelivery'  # Hardcoded SonarCloud organization
      scannerMode: 'MSBuild'
      projectKey: '$(sonarCloudProjectKey)'  # SonarCloud project key from variables
      projectName: '$(sonarCloudProjectName)'  # SonarCloud project name from variables
      extraProperties: |
        $(sonarExtraProperties)

  # 3. Restore dependencies
  - task: DotNetCoreCLI@2
    inputs:
      command: 'restore'
      projects: '$(dotnetProjects)'  # Path to .NET projects from variables

  # 4. Build the solution
  - task: DotNetCoreCLI@2
    inputs:
      command: 'build'
      projects: '$(dotnetProjects)'  # Path to .NET projects from variables
      arguments: '$(buildArguments)'  # Build arguments from variables

  # 5. Run tests with code coverage
  - task: DotNetCoreCLI@2
    inputs:
      command: 'test'
      projects: '$(testProjects)'  # Path to test projects from variables
      arguments: '$(testArguments)'  # Test arguments from variables
    continueOnError: true  # Continue the build even if tests fail

  # 6. SonarCloud: Run analysis
  - task: SonarCloudAnalyze@2

  # 7. SonarCloud: Publish quality gate result
  - task: SonarCloudPublish@2
    inputs:
      pollingTimeoutSec: '300'

  # 8. Publish the application
  - task: DotNetCoreCLI@2
    inputs:
      command: 'publish'
      projects: '$(dotnetProjects)'  # Path to .NET projects from variables
      arguments: '$(publishArguments)'  # Publish arguments from variables

  # 9. Publish build artifacts
  - task: PublishBuildArtifacts@1
    inputs:
      pathToPublish: '$(Build.ArtifactStagingDirectory)'
      artifactName: '$(artifactName)'  # Artifact name from variables
      publishLocation: 'Container'

- job: nexusIQ_SCA_Scan
  displayName: 'Perform Nexus IQ SCA Scan'
  steps:
  - task: NexusIqPipelineTask@1
    displayName: 'Nexus IQ policy evaluation'
    inputs:
      nexusIqService: 'Nexus IQ-SCA'
      applicationId: '$(sca-app-id-be)'
      stage: '$(sca-stage)'
      scanTargets: '**'
    continueOnError: true

- job: Fortify
  displayName: Fortify SAST Scan
    
  pool:
    name: Acunetix 360

  steps:
  - task: fakhrulhilal-maktum.GitDownloader.git-downloader.GitDownloader@0
    displayName: 'Get the Fortify script'
    inputs:
      RepositoryUrl: "https://service.devopsauto:<PAT>@dev.azure.com/petronasvsts/01871%20-%20Asset%20Grading%20(SAFE)/_git/Fortify-Scripts"
      BranchTag: master

  - task: FortifyScanCentralSAST@7
    displayName: 'Run SAST Scan'
    inputs:
      scanCentralCtrlUrl: '$(sast-controller-url)'
      scanCentralClientToken: '$(sast-client-token)'
      sscUrl: '$(ssc-url)'
      sscCiToken: '$(ssc-citoken-decoded)'
      uploadToSSC: true
      applicationName: '$(ssc-app-name)'
      applicationVersion: '$(ssc-app-version-be)'
      buildTool: 'msbuild'
      block: true
      outputFile: 'sast_result_be.fpr'
      logFile: 'sast_log_be.log'
    continueOnError: true

  - task: PublishBuildArtifacts@1
    inputs:
      PathtoPublish: '$(System.DefaultWorkingDirectory)/sast_result_be.fpr'
      ArtifactName: 'scanResultFPR'
    continueOnError: true

  - task: DownloadBuildArtifacts@0
    displayName: 'Download FPR file'
    inputs:
      artifactName: scanResultFPR
      downloadPath: $(System.DefaultWorkingDirectory)
    continueOnError: true

  - task: PowerShell@2
    displayName: 'Convert FPR file to PDF file'
    inputs:
      targetType: 'inline'
      script: |
        dir $(System.DefaultWorkingDirectory)
        BIRTReportGenerator -template "Developer Workbook" -source $(System.DefaultWorkingDirectory)/sast_result_be.fpr -format pdf -ShowSuppressed "Developer Workbook" -output $(System.DefaultWorkingDirectory)/sast_result_be.pdf
    continueOnError: true

  - task: PublishBuildArtifacts@1
    inputs:
      PathtoPublish: '$(System.DefaultWorkingDirectory)/sast_result_be.pdf'
      ArtifactName: 'scanResultPDF'
      publishLocation: 'Container'
    continueOnError: true

  - task: Powershell@2
    displayName: 'Get project version'
    name: getProjectVersion
    inputs: 
      filePath: '$(Build.GitDirectory)/Fortify-Scripts/fortify-scripts/sast/getProjectVersion.ps1'
      arguments: '-sscCiToken $(ssc-citoken-encoded) -applicationName $(ssc-app-name) -applicationVersion $(ssc-app-version-be) -sscApiUrl $(ssc-api-url)'
    continueOnError: true

  - task: Powershell@2
    displayName: 'Publish Scan Result Summary'
    inputs:
      filePath: '$(Build.GitDirectory)/Fortify-Scripts/fortify-scripts/sast/qualityGateAssessment.ps1'
      arguments: '-sscCiToken $(ssc-citoken-encoded) -projectVersionId $(getProjectVersion.projectVersionId) -sscApiUrl $(ssc-api-url) -failPipeline $(sast-fail-pipeline-be)'
    continueOnError: true

  - task: DeleteFiles@1
    displayName: 'Clean up working directory'
    inputs:
      SourceFolder: '$(System.DefaultWorkingDirectory)'
      Contents: '**/*'
    continueOnError: true

- job: Create_Bug
  pool: Acunetix 360
  displayName: 'Perform Bug Creation'
  condition: and(not(canceled()), or(eq(variables['sca-create-bug-be'], 'yes'),eq(variables['sast-create-bug-be'], 'yes')))
  dependsOn: 
    - nexusIQ_SCA_Scan
    - Fortify
  
  steps:
  - task: fakhrulhilal-maktum.GitDownloader.git-downloader.GitDownloader@0
    displayName: 'Get the Fortify script'
    inputs:
      RepositoryUrl: 'https://service.devopsauto:<PAT>@dev.azure.com/petronasvsts/01871%20-%20Asset%20Grading%20(SAFE)/_git/Fortify-Scripts'
      RepositoryPath: '$(System.DefaultWorkingDirectory)'
      BranchTag: master
      Clean: true

  - task: Powershell@2
    displayName: 'Get project version'
    name: getProjectVersion
    inputs: 
      filePath: '$(Agent.BuildDirectory)/s/fortify-scripts/sast/getProjectVersion.ps1'
      arguments: '-sscCiToken $(ssc-citoken-encoded) -applicationName $(ssc-app-name) -applicationVersion $(ssc-app-version-be) -sscApiUrl $(ssc-api-url)'
    continueOnError: true

  - task: PowerShell@2
    displayName: 'Generate Unified Token'
    name: generateUnifiedLoginToken
    inputs:
      filePath: '$(Agent.BuildDirectory)/s/fortify-scripts/sast/generateToken.ps1'
      arguments: '-username "$(fortify-username)" -password "$(fortify-password)" -tokenType "UnifiedLoginToken" -tokenDescription "Bug Tracker Integration" -sscApiUrl $(ssc-api-url)'
    continueOnError: true

  - task:  PowerShell@2
    condition: eq(variables['sca-create-bug-be'], 'yes')
    displayName: 'Create SCA Bug in Azure Board'
    inputs:
      filePath: '$(Agent.BuildDirectory)/s/fortify-scripts/sast/createAzureBoardBugs.ps1'
      arguments: '-sscCiToken $(ssc-citoken-encoded) -projectVersionId $(getProjectVersion.projectVersionId) -createBugForType $(sca-bug-type) -createBugForCriticality $(sca-bug-severity-be) -pat $(bug-pat-token) -unifiedLoginToken $(generateUnifiedLoginToken.UnifiedLoginToken) -definitionId $(System.definitionId) -teamProject "$(System.TeamProject)" -applicationName $(ssc-app-name) -sscApiUrl $(ssc-api-url) -organizationName "$(organization-name)" -limitBug $(sca-bug-limit-be)'
    continueOnError: true

  - task:  PowerShell@2
    condition: eq(variables['sast-create-bug-be'], 'yes')
    displayName: 'Create SAST Bug in Azure Board'
    inputs:
      filePath: '$(Agent.BuildDirectory)/s/fortify-scripts/sast/createAzureBoardBugs.ps1'
      arguments: '-sscCiToken $(ssc-citoken-encoded) -projectVersionId $(getProjectVersion.projectVersionId) -createBugForType $(sast-bug-type) -createBugForCriticality $(sast-bug-severity-be) -pat $(bug-pat-token) -unifiedLoginToken $(generateUnifiedLoginToken.UnifiedLoginToken) -definitionId $(System.definitionId) -teamProject "$(System.TeamProject)" -applicationName $(ssc-app-name) -sscApiUrl $(ssc-api-url) -organizationName "$(organization-name)" -limitBug $(sast-bug-limit-be)' 
    continueOnError: true

  - task: PowerShell@2
    displayName: 'Revoke Unified Token'
    inputs:
      filePath: '$(Agent.BuildDirectory)/s/fortify-scripts/sast/revokeToken.ps1'
      arguments: '-username "$(fortify-username)" -password "$(fortify-password)" -token $(generateUnifiedLoginToken.UnifiedLoginToken) -sscApiUrl $(ssc-api-url)'
    continueOnError: true


```