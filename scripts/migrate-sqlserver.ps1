param([string] = ""../src/LibraryManagementApi"")
Push-Location 
Push-Location 
 dotnet tool restore
 dotnet ef migrations add InitialCreate
 dotnet ef database update
Pop-Location
Pop-Location
