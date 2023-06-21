
Function Check-AppPoolStatus {
    [CmdletBinding()]
    param (
        [Parameter(Mandatory=$true)]
        [string]$AppPoolName
    )

    Import-Module WebAdministration

    try {
        $appPool = Get-ChildItem IIS:\AppPools\$AppPoolName
        $appPoolStarted = ($appPool.state -eq "Started")
        return $appPoolStarted
    }
    catch {
        Write-Error "Error: Application pool '$AppPoolName' not found."
        return $false
    }
}

