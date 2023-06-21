
#$appPoolName = "DefaultAppPool"
#$result = RestartSpecifiedPool -AppPoolName "DefaultAppPool"
#
#if ($result) {
#    Write-Host "Application pool '$appPoolName' is started."
#}
#else {
#    Write-Host "Application pool '$appPoolName' is not started."
#}

#Restart-Computer -ComputerName "localhost" -Force

Restart-Service -Name W3SVC
#Write-Host "IIS service has been restarted."
