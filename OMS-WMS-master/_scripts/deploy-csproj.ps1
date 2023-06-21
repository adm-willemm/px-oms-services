param (
    [Parameter(Mandatory=$true)][string]$FileName
)

# Remove the '.csproj' file extension from $ProjectName
$ProjectName = [System.IO.Path]::GetFileNameWithoutExtension($FileName.ToLower())

# Check if the IIS app pool exists, if not create it as "No Managed Code"
if (!(Get-IISSite | Where-Object { $_.Name -eq $ProjectName })) {
    Write-Output "IIS App Pool '$ProjectName' not found, creating it now..."
    #$appPool = New-WebAppPool -Name $ProjectName -ManagedRuntimeVersion "No Managed Code"
    
    $appPool = New-WebAppPool -Name $ProjectName
    Set-ItemProperty -Path IIS:\AppPools\$ProjectName managedRuntimeVersion "No Managed Code"
}

try {
    # Stop the IIS app pool
    .\iis-stop-start.ps1 -AppPool $ProjectName -Action -1

    # Check if the output directories exists, if not create them
    $outputDirectory = Join-Path $currentDirectory ..\_deployments\oms-api\$ProjectName
    if (!(Test-Path $outputDirectory)) {
        Write-Output "Output directory '$outputDirectory' not found, creating it now..."
        New-Item -ItemType Directory -Path $outputDirectory
    }

    # Publish the project using the specified publish profile
    dotnet publish ..\WMS-API\$ProjectName\$FileName -p:PublishProfile=..\WMS-API\$ProjectName\Properties\PublishProfiles\FolderProfile.pubxml -o $outputDirectory
    
    # Assign the newly created app pool to the newly created application
    New-WebApplication -Name $ProjectName -Site "IIS:\Sites\OMS-WMS" -PhysicalPath $outputDirectory -ApplicationPool $appPool
}
catch {
    Write-Output "Error during deployment: $_"
}
finally {
    # Start the IIS app pool
    .\iis-stop-start.ps1 -AppPool $ProjectName -Action 1
}


#param (
#    [Parameter(Mandatory=$true)][string]$FileName
#)
#
## Remove the '.csproj' file extension from $ProjectName
#$ProjectName = [System.IO.Path]::GetFileNameWithoutExtension($FileName)
#
## Stop the IIS app pool
#.\iis-stop-start.ps1 -AppPool $ProjectName -Action -1
#
## Publish the project using the specified publish profile
#dotnet publish ..\WMS-API\$ProjectName\$FileName -p:PublishProfile=..\WMS-API\$ProjectName\Properties\PublishProfiles\FolderProfile.pubxml -o ..\_deployments\$($ProjectName.ToLower())
#
## Start the IIS app pool
#.\iis-stop-start.ps1 -AppPool $ProjectName -Action 1
