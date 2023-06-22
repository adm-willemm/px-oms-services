param (
    [Parameter(Mandatory=$true)][string]$AppPool,
    [Parameter(Mandatory=$true)][string]$Action
)

Import-Module WebAdministration

if ($Action -eq "start") {
    Start-WebAppPool $AppPool
    Write-Output "App pool $AppPool has been started."
}
elseif ($Action -eq "stop") {
    Stop-WebAppPool $AppPool
    Write-Output "App pool $AppPool has been stopped."
}
else {
    Write-Output "Invalid action. Please specify either 'start' or 'stop'."
}
