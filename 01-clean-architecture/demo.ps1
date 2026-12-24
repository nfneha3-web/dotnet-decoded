# Place an order, ship it, then try to cancel it. Start the API first.
# Run it with:  powershell -ExecutionPolicy Bypass -File demo.ps1
# After a restart, look for an old order:  ... -File demo.ps1 -OrderId THE-ID
param([string]$Url = "http://localhost:5100", [string]$OrderId, [switch]$NoPause)

function Step($text) {
    if (-not $NoPause) { [void](Read-Host) }
    Write-Host "`n$text" -ForegroundColor Yellow
}
function Send($method, $path) {
    Write-Host "$method $path" -ForegroundColor Cyan
    curl.exe -s -w "`n-> %{http_code}`n" -X $method "$Url$path"
}

if ($OrderId) {
    Send GET "/orders/$OrderId"
    return
}

Step "1. Place an order"
$body = @{ customerEmail = "sam@example.com"; total = 49.99 } | ConvertTo-Json
$id = (Invoke-RestMethod "$Url/orders" -Method Post -ContentType "application/json" -Body $body).id
Write-Host "Order id: $id"

Step "2. Look at it"
Send GET "/orders/$id"

Step "3. Ship it"
Send POST "/orders/$id/ship"

Step "4. Try to cancel it: the business rule says no"
Send POST "/orders/$id/cancel"
