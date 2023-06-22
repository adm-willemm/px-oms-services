



#param (
#    [Parameter(Mandatory=$true)][string]$ExistingSiteName,
#    [Parameter(Mandatory=$true)][string]$NewSiteName
#)
#
## Get the existing website
#$existingSite = Get-Website | Where-Object { $_.Name -eq $ExistingSiteName }
#
## Check if the existing website was found
#if ($existingSite -eq $null) {
#    Write-Output "Existing website '$ExistingSiteName' not found."
#    return
#}
#
## Get the existing site's bindings
#$existingSiteBindings = Get-WebBinding -Name $ExistingSiteName | Select-Object Protocol, BindingInformation
#
## Check if the existing site has bindings
#if ($existingSiteBindings -eq $null) {
#    Write-Output "No bindings found for existing website '$ExistingSiteName'"
#    return
#}
#
## Create the new website
#New-Website -Name $NewSiteName -PhysicalPath $existingSite.PhysicalPath -Port $existingSiteBindings.Split(":")[1] -IPAddress "*"
#
## Add the bindings to the new website
#foreach ($binding in $existingSiteBindings) {
#    Add-WebBinding -Name $NewSiteName -Protocol $binding.Protocol -BindingInformation $binding.BindingInformation
#}
#
#Write-Output "Website '$NewSiteName' created using bindings and path of '$ExistingSiteName'"
