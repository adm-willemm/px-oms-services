param (
    [Parameter(Mandatory=$true)][string]$FileName
)

# Remove the '.csproj' file extension from $FileName
$ProjectName = [System.IO.Path]::GetFileNameWithoutExtension($FileName)

# Stop the IIS app pool
.\iis-stop-start.ps1 -AppPool $ProjectName -Action -1

# Publish the project using the specified publish profile
dotnet publish ..\WMS-API\$ProjectName\$FileName -p:PublishProfile=..\WMS-API\$ProjectName\Properties\PublishProfiles\FolderProfile.pubxml -o ..\_deployments\$($ProjectName.ToLower())

# Start the IIS app pool
.\iis-stop-start.ps1 -AppPool $ProjectName -Action 1

