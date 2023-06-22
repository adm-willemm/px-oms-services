    try {
        #restart IIS - release any files in use
        #Write-Output "restarting IIS process"
        #Restart-Service -Name W3SVC

        # 1. fetch all *.proj files from root directory
        $currentDirectory = Split-Path -Parent $MyInvocation.MyCommand.Definition
        #$rootDirectory = Join-Path $currentDirectory $RelativePath
        $rootDirectory = Join-Path $currentDirectory.Replace('_scripts', '') "\WMS-API"
        $csprojFiles = Get-ChildItem $rootDirectory -Filter *.csproj -Recurse
        Write-Output "current directory: '$currentDirectory'"
        Write-Output "api projects root directory: '$rootDirectory'"

        # Loop through each .csproj file and deploy it
        foreach ($csprojFile in $csprojFiles) {
            try {
                $ProjectName = [System.IO.Path]::GetFileNameWithoutExtension($csprojFile.Name.ToLower())
                Write-Output "'$ProjectName': '$csprojFile'"
                
                # ensure output directory exists
                $outputDirectory = Join-Path $currentDirectory ..\_deployments\oms-api\$($ProjectName.Replace('.wms.', '.'))
                if (!(Test-Path $outputDirectory)) {
                    Write-Output "Output directory '$outputDirectory' not found, creating it now..."
                    New-Item -ItemType Directory -Path $outputDirectory
                }
                $buildTarget = $(Join-Path $rootDirectory $ProjectName)+"\$csprojFile"
                Write-Output "build from: '$buildTarget'"
                
                # publish target project
                dotnet publish $buildTarget -c Release -f net6.0 -r win-x64 --self-contained false -o $outputDirectory
            } catch {
                # handle error
                Write-Error "Error deploying project $($csprojFile.FullName): $_"
            }
        }
     } catch {
        # handle error
        Write-Error "Unknown Error: $_"
    }
