# The on-camera demo. Start the API first, then press Enter to go through the steps.
# Run it with:  powershell -ExecutionPolicy Bypass -File demo.ps1
param([string]$Url = "http://localhost:5200", [switch]$NoPause)

function Step($text) {
    if (-not $NoPause) { [void](Read-Host) }
    Write-Host "`n$text" -ForegroundColor Yellow
}
function Get-Status($path, $token) {
    $code = curl.exe -s -o NUL -w "%{http_code}" -H "Authorization: Bearer $token" "$Url$path"
    $color = if ($code -eq "200") { "Green" } else { "Red" }
    Write-Host "GET $path -> $code" -ForegroundColor $color
}
function Tool { dotnet run --project "$PSScriptRoot\JwtTool" -- @args }

Step "1. Sam logs in and gets a token"
$body = @{ userName = "sam"; password = "demo-sam" } | ConvertTo-Json
$token = (Invoke-RestMethod "$Url/login" -Method Post -ContentType "application/json" -Body $body).token
Write-Host $token -ForegroundColor Cyan

Step "2. Read the token WITHOUT any key"
Tool read $token

Step "3. Use the token"
Get-Status "/me" $token

Step "4. Sam tries the admin page: known, but not allowed"
Get-Status "/admin" $token

Step "5. Sam changes the role to admin"
$fake = Tool change-role $token admin
Tool read $fake

Step "6. Try the admin page with the changed token"
Get-Status "/admin" $fake
