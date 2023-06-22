#GENERATES AN TYPESCRIPT PROXY FOR THE STOCK-TICKET API

#PREREQUISITES
# 	1. api must be running in dev-mode on localhost

#	set tls protocol versoin for https requests
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12

$myDir = (Split-Path -Path $MyInvocation.MyCommand.Definition)

$apiName = "proxy.stocktickets.api"
$apiEndpoint = "https://localhost:7281/swagger/v1/swagger.json"
$swaggerGenEndpoint = "https://generator.swagger.io/api/gen/clients/typescript-angular"
$targetRoot = "$($myDir)\proxies-typescript\$($apiName)\src\lib"
$tempDir = "$($myDir)\_temp"
if(!(Test-Path -Path $tempDir )){
    New-Item -ItemType directory -Path $tempDir
    Write-Host "New folder $($tempDir) created"
}

$progressColor = "Green"
#$warningColor = "Magenta"
$errorColor = "Red"

Write-Host "Cleaning $($tempDir) ..." -ForegroundColor $progressColor
Get-ChildItem $tempDir -Recurse | Remove-Item -Recurse -Force

$jsonFile = "$($tempDir)\$($apiName).json"

Write-Host "Fetching Swagger API definition from  $($apiEndpoint) ..." -ForegroundColor $progressColor
$r1 = Invoke-WebRequest -Uri $apiEndpoint
$swaggerDefn = $r1.Content
if ($r1.StatusCode -eq 200)
{  
	#Write-Host "Formatting JSON data ..." -ForegroundColor $progressColor
    #response content contains an escaped string
    $jsonData = ConvertFrom-Json -InputObject $swaggerDefn
    $formattedJson = ConvertTo-Json -InputObject $($jsonData) -Depth 1
    
    Write-Host "Writing defintion to $($jsonFile) ..." -ForegroundColor $progressColor
    $formattedJson | Out-File -LiteralPath $jsonFile -Force
}
else 
{
    Write-Host "ERROR: Unable to fetch swagger definition!!!" -ForegroundColor $errorColor
    return
}

# #GENERATE ANGULAR TYPESCRIPT PROXY USING SWAGGER ONLINE
Write-Host "Generating Angular Typescript Proxy using swagger gen online at $($swaggerGenEndpoint)..." -ForegroundColor $progressColor
$bodyData = "{""spec"":" + $swaggerDefn + ", ""options"": { ""modelPropertyNaming"": ""original""}}"; 
#Swagger code Gen web API requires the output be wrapped in another object

$r2 = Invoke-WebRequest -Method "POST" -Uri $swaggerGenEndpoint -Body $bodyData  -Headers @{"content-type" = "application/json"}
if ($r2.StatusCode -ne 200)
{
    Write-Host "ERROR: Unable to generate proxy at Swagger Gen Online." -ForegroundColor $errorColor
    return
}   

$responseData = ConvertFrom-Json($r2.Content)
$downloadLink = $responseData.link
if ($null -eq $downloadLink)
{
    Write-Host "ERROR: Bad response from swaggergen. Please check request body." -ForegroundColor $errorColor
    return
}

$zipFile = "$($tempDir)\$($apiName).swagger.zip"
Write-Host "Downloading generated ZIP from $($downloadLink) ..." -ForegroundColor $progressColor
$wc = New-Object System.Net.WebClient
$wc.DownloadFile($downloadLink, $zipFile)


Write-Host "Extracting ZIP archive to $($tempDir) ..." -ForegroundColor $progressColor
Expand-Archive $zipFile -DestinationPath $tempDir

$swaggerSrc = "$($tempDir)\typescript-angular-client"
$swaggerTgt = "$($targetRoot)\$($apiName).swagger"
if(!(Test-Path -Path $targetRoot )){
    New-Item -ItemType directory -Path $targetRoot
    Write-Host "New folder $($targetRoot) created"
}
else
{
    Write-Host "Cleaning $($swaggerTgt) ..." -ForegroundColor $progressColor
    Get-ChildItem $swaggerTgt -Recurse | Remove-Item -Recurse -Force
}

#replace a value in generated files
$files = Get-ChildItem -Path "$($swaggerSrc)\api" -Filter "*.ts"
$files | Foreach-Object {
    $content = Get-Content $_.FullName
    $newContent = $content -replace 'rxjs/Observable', 'rxjs'
    $newContent | Set-Content -Path $_.FullName
}

$content = Get-Content -Path "$($swaggerSrc)\api.module.ts"
$newContent = $content -replace ': ModuleWithProviders', ': ModuleWithProviders<ApiModule>'
$newContent | Set-Content -Path "$($swaggerSrc)\api.module.ts"


Write-Host "Copying generated code to $($swaggerTgt)" -ForegroundColor $progressColor
Get-ChildItem $swaggerSrc | Copy-Item -Destination $swaggerTgt -Recurse -Force
