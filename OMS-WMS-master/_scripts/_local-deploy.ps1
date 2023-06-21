$csprojFile = Get-ChildItem -Path "." -Filter *.csproj -Recurse | Select-Object -First 1
$outputDirectory = (Get-Content $csprojFile.FullName) -match '<OutputPath>(.*?)<\/OutputPath>' | % {$Matches[1]}
dotnet build $csprojFile.FullName --output $outputDirectory

$publishingProfile = (Get-Content $csprojFile.FullName) -match '<PublishProfilePath>(.*?)<\/PublishProfilePath>' | % {$Matches[1]}
if ($publishingProfile) {
    $publishingProfile = [System.IO.Path]::GetFullPath($publishingProfile)
    dotnet publish $csprojFile.FullName --configuration Release --output $publishingProfile
}
