param (
    [Parameter(Mandatory=$true)][string]$ProjectName
)

# $ProjectName comes in like this: "OMS.WMS.MasterData.Api.csproj", remove *.csproj file extension from $ProjectName


.\iis-stop-start.ps1 -AppPool {project-name-without-file-extension} -Action -1

dotnet publish ..\WMS-API\{project-name-without-file-extension}\{project-name-with-file-extension} -p:PublishProfile=..\WMS-API\{project-name-without-file-extension}\Properties\PublishProfiles\FolderProfile.pubxml -o ..\_deployments\{lower-case-project-name-without-file-extension}

.\iis-stop-start.ps1 -AppPool {project-name-without-file-extension} -Action 1





# 1. first shutdown running app-pool, name is derived from $projectName
.\iis-stop-start.ps1 -AppPool oms.wms.masterdata.api -Action -1

# dotnet publish ..\WMS-API\OMS.WMS.MasterData.Api\OMS.WMS.MasterData.Api.csproj -p:PublishProfile=..\WMS-API\OMS.WMS.MasterData.Api\Properties\PublishProfiles\FolderProfile.pubxml -o ..\_deployments\oms.wms.masterdata.api

# 3. start the app-pool
.\iis-stop-start.ps1 -AppPool oms.masterdata -Action start
