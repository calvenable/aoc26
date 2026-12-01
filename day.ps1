param([string]$Day=(Get-Date -Format "dd"))
$Day = $Day.PadLeft(2,'0') # Pad if I manually provide a single-digit day parameter
$dirName = "Day$Day"
$dayNumber = $Day.trimStart('0')
$year = (Get-Date -Format "yyyy")

## aoc26
## |_Day05
## |  |_Day05 (Class Library Project)
## |  |_Day05.Tests (xUnit Test Project)
## |  |_input.txt
## |  |_testCase1.txt
## |  |_testCase2.txt
## |_aoc26.slnx
## |_HelperFunctions (Class Library Project)
## |_template.cs
## |_testTemplate.cs

# Create a new directory and test input file for the day
New-Item -Path "." -Name "$dirName" -ItemType "directory"
New-Item -Path "./$dirName" -Name "testCase1.txt" -ItemType "file"
New-Item -Path "./$dirName" -Name "testCase2.txt" -ItemType "file"

# Create a new class library for the day, add a reference to my reusable helper library, and add it to the solution
echo "Creating class library $dirName"
Set-Location "$dirName"
dotnet new classlib -n "$dirName"
dotnet reference add "../HelperFunctions" --project "$dirName/$dirName.csproj"

Set-Location ".."
dotnet sln add "$dirName/$dirName"

# Create an xUnit test project and add it to the solution
echo "Creating xUnit test project $dirName.Tests"
Set-Location "$dirName"
dotnet new xunit -n "$dirName.Tests"
dotnet reference add "$dirName/$dirName.csproj" --project "$dirName.Tests/$dirName.Tests.csproj"

Set-Location ".."
dotnet sln add "$dirName/$dirName.Tests/$dirName.Tests.csproj" --include-references false


echo "Copying template files"
# Copy the C# template file and replace the [DAY] marker with the number of the day
$templateFilePath = "$dirName/$dirName/$dirName.cs"
Copy-Item "./template.cs" -Destination $templateFilePath
(Get-Content $templateFilePath).Replace('[DAY]', "$dirName") | Set-Content $templateFilePath

# Copy the test template file and replace the [DAY] marker with the number of the day
$testFilePath = "$dirName/$dirName.Tests/$dirName" + "Test.cs"
Copy-Item "./testTemplate.cs" -Destination $testFilePath
(Get-Content $testFilePath).Replace('[DAY]', "$dirName") | Set-Content $testFilePath

# Delete the default class library and test files
echo "Deleting default cs files"
Remove-Item "$dirName/$dirName/Class1.cs"
Remove-Item "$dirName/$dirName.Tests/UnitTest1.cs"

# Fetch the day's input from the right URL, using my session cookie/token
echo "fetching input file from adventofcode.com"
$Config = Get-Content -Path "./config.json" | ConvertFrom-Json
$session = New-Object Microsoft.PowerShell.Commands.WebRequestSession
$session.Cookies.Add((New-Object System.Net.Cookie("session", $Config.sessioncookie, "/", ".adventofcode.com")))

Invoke-WebRequest -UseBasicParsing -Uri "https://adventofcode.com/$year/day/$dayNumber/input" `
-WebSession $session `
-OutFile "$dirName/input.txt";


echo "Day preparation complete."
echo "Don't forget to manually add the input.txt and testCase files to your solution."
echo "Right-click > Add > Existing Item, go into $dirName and select all three files."