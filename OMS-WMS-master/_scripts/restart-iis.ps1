function RestartSpecifiedPool {
    [CmdletBinding()]
    param (
        [Parameter(Mandatory=$true)][string]$appPoolName
    )

    Import-Module WebAdministration

    try {
        $appPool = Get-ChildItem IIS:\AppPools\$appPoolName -ErrorAction Inquire

        if ($appPool) {
            if ($appPool.state -eq "Started") {
                Restart-WebAppPool $appPoolName
                #Write-Host "Application pool '$appPoolName' restarted."
            }
            else {
                Start-WebAppPool $appPoolName
                Write-Host "Application pool '$appPoolName' started."
            }

            Write-Host $($appPool)
            return ($appPool.state -eq "Started")
        }
        
        return false
    }
    catch {
        #Write-Error "Error: Application pool '$AppPoolName' not found."
        return $false
    }

}

