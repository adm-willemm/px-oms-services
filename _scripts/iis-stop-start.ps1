param (
    [Parameter(Mandatory=$true)][string]$AppPool,
    [Parameter(Mandatory=$true)][int]$Action
)

Import-Module WebAdministration

function Get-AppPoolStatus {
    param ($AppPool)

    return (Get-Item "IIS:\AppPools\$AppPool").State
}

if ($Action -eq 1) {
    Start-WebAppPool $AppPool
    while ((Get-AppPoolStatus $AppPool) -ne "Started") {
        Write-Output "Starting app pool $AppPool..."
        Start-Sleep -Seconds 1
    }
    Write-Output "App pool $AppPool has been started."
}
elseif ($Action -eq -1) {
    if ((Get-AppPoolStatus $AppPool) -eq "Stopped") {
        Write-Output "App pool $AppPool is already stopped."
    }
    else {
        Stop-WebAppPool $AppPool
        while ((Get-AppPoolStatus $AppPool) -ne "Stopped") {
            Write-Output "Stopping app pool $AppPool..."
            Start-Sleep -Seconds 1
        }
        Write-Output "App pool $AppPool has been stopped."
    }
}
else {
    Write-Output "Invalid action. Please specify either 'start' or 'stop'."
}
