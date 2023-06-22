param (
    [Parameter(Mandatory=$true)][string]$FileName
)

try {
    #Remove the '.csproj' file extension from $ProjectName
    $ProjectName = [System.IO.Path]::GetFileNameWithoutExtension($FileName.ToLower())
    
    # Check if the output directories exists, if not create them
    $outputDirectory = Join-Path $currentDirectory ..\_deployments\oms-api\$($ProjectName.Replace('.wms.', '.'))
    if (!(Test-Path $outputDirectory)) {
        Write-Output "Output directory '$outputDirectory' not found, creating it now..."
        New-Item -ItemType Directory -Path $outputDirectory
    }

    # Publish the project using the specified publish profile
    #dotnet build ..\WMS-API\$ProjectName\$FileName -c Release
    
    
    dotnet publish ..\WMS-API\$ProjectName\$FileName -c Release -f net6.0 -r win-x64 --self-contained false -o $outputDirectory
    #dotnet publish ..\WMS-API\$ProjectName\$FileName -p:PublishProfile=..\WMS-API\$ProjectName\Properties\PublishProfiles\FolderProfile.pubxml -o $outputDirectory
}
catch {
    Write-Output "Error during deployment: $_"
}
finally {
}
