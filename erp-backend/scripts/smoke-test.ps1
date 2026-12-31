# End-to-end smoke test against a running stack (docker compose up --build).
# Assumes a fresh database: docker compose down -v, then up.
# Usage: powershell -NoProfile -ExecutionPolicy Bypass -File scripts/smoke-test.ps1
$ErrorActionPreference = 'Stop'
$api = 'http://localhost:5000/api'
$tokenUrl = 'http://localhost:8080/realms/erp/protocol/openid-connect/token'
$failures = 0

function Check($name, $condition) {
    if ($condition) { Write-Host "PASS  $name" }
    else { Write-Host "FAIL  $name"; $script:failures++ }
}

function Invoke-Api($Method, $Url, $Body, $Token) {
    $headers = @{}
    if ($Token) { $headers['Authorization'] = "Bearer $Token" }
    $params = @{ Method = $Method; Uri = $Url; Headers = $headers; UseBasicParsing = $true }
    if ($null -ne $Body) {
        $params['ContentType'] = 'application/json'
        $params['Body'] = ($Body | ConvertTo-Json -Depth 10)
    }
    try {
        $resp = Invoke-WebRequest @params
        $json = $null
        if ($resp.Content) { try { $json = $resp.Content | ConvertFrom-Json } catch { } }
        return @{ Status = [int]$resp.StatusCode; Json = $json }
    }
    catch {
        $resp = $_.Exception.Response
        if ($null -eq $resp) { throw }
        $reader = New-Object System.IO.StreamReader($resp.GetResponseStream())
        $content = $reader.ReadToEnd()
        $json = $null
        if ($content) { try { $json = $content | ConvertFrom-Json } catch { } }
        return @{ Status = [int]$resp.StatusCode; Json = $json }
    }
}

function Get-Token($username, $password) {
    $body = "grant_type=password&client_id=erp-web&username=$username&password=$password"
    return (Invoke-RestMethod -Method Post -Uri $tokenUrl -ContentType 'application/x-www-form-urlencoded' -Body $body).access_token
}

function Wait-Status($Url, $Token, $Expected, $TimeoutSec = 30) {
    $deadline = (Get-Date).AddSeconds($TimeoutSec)
    $last = $null
    while ((Get-Date) -lt $deadline) {
        $r = Invoke-Api 'GET' $Url $null $Token
        $last = $r.Json.status
        if ($last -eq $Expected) { return $r.Json }
        Start-Sleep -Milliseconds 500
    }
    throw "Timed out waiting for '$Expected' at $Url (last status: $last)"
}

Write-Host 'Waiting for Keycloak...'
$token = $null
$deadline = (Get-Date).AddSeconds(180)
while ($null -eq $token -and (Get-Date) -lt $deadline) {
    try { $token = Get-Token 'boss' 'boss123' } catch { Start-Sleep -Seconds 3 }
}
if ($null -eq $token) { throw 'Keycloak did not become ready in 180s.' }

Write-Host 'Waiting for gateway + stock service...'
$ready = $false
$deadline = (Get-Date).AddSeconds(120)
while (-not $ready -and (Get-Date) -lt $deadline) {
    try {
        $r = Invoke-Api 'GET' "$api/products" $null $token
        $ready = ($r.Status -eq 200)
    } catch { }
    if (-not $ready) { Start-Sleep -Seconds 2 }
}
if (-not $ready) { throw 'Gateway/stock did not become ready in 120s.' }

$client = Invoke-Api 'POST' "$api/clients" @{ name = 'Cafe Ribat'; email = 'contact@ribat.example'; phone = $null } $token
Check 'create client (201)' ($client.Status -eq 201)

$product = Invoke-Api 'POST' "$api/products" @{ name = 'Coffee 1kg'; sku = 'COF-1'; salePrice = 45.5 } $token
Check 'create product (201)' ($product.Status -eq 201)
$productId = $product.Json.id

$dup = Invoke-Api 'POST' "$api/products" @{ name = 'Dup'; sku = 'COF-1'; salePrice = 1 } $token
Check 'duplicate SKU rejected (409)' ($dup.Status -eq 409)

$purchase = Invoke-Api 'POST' "$api/purchases" @{ supplier = 'Beans Co'; lines = @(@{ productId = $productId; quantity = 20; unitCost = 30 }) } $token
Check 'create purchase (201)' ($purchase.Status -eq 201)
$purchaseId = $purchase.Json.id

$receive = Invoke-Api 'POST' "$api/purchases/$purchaseId/receive" $null $token
Check 'receive accepted (202)' ($receive.Status -eq 202)
$received = Wait-Status "$api/purchases/$purchaseId" $token 'Received'
Check 'purchase becomes Received via RabbitMQ' ($received.status -eq 'Received')

$p = (Invoke-Api 'GET' "$api/products/$productId" $null $token).Json
Check 'stock is 20 after receive' ($p.quantity -eq 20)

$receiveAgain = Invoke-Api 'POST' "$api/purchases/$purchaseId/receive" $null $token
Check 're-receive is idempotent (200)' ($receiveAgain.Status -eq 200)

$sale = Invoke-Api 'POST' "$api/sales" @{ clientId = $client.Json.id; lines = @(@{ productId = $productId; quantity = 3 }) } $token
Check 'create sale (201)' ($sale.Status -eq 201)
$saleId = $sale.Json.id
Check 'sale price comes from catalogue' ($sale.Json.lines[0].unitPrice -eq 45.5)

$confirm = Invoke-Api 'POST' "$api/sales/$saleId/confirm" $null $token
Check 'confirm accepted (202)' ($confirm.Status -eq 202)
$confirmed = Wait-Status "$api/sales/$saleId" $token 'Confirmed'
Check 'sale becomes Confirmed via RabbitMQ' ($confirmed.status -eq 'Confirmed')

$p = (Invoke-Api 'GET' "$api/products/$productId" $null $token).Json
Check 'stock is 17 after confirm' ($p.quantity -eq 17)

$confirmAgain = Invoke-Api 'POST' "$api/sales/$saleId/confirm" $null $token
Check 're-confirm is idempotent (200)' ($confirmAgain.Status -eq 200)
$p = (Invoke-Api 'GET' "$api/products/$productId" $null $token).Json
Check 'stock still 17 after re-confirm' ($p.quantity -eq 17)

# Insufficient stock: the async rejection returns the sale to Draft.
$bigSale = Invoke-Api 'POST' "$api/sales" @{ clientId = $client.Json.id; lines = @(@{ productId = $productId; quantity = 1000 }) } $token
$bigId = $bigSale.Json.id
$bigConfirm = Invoke-Api 'POST' "$api/sales/$bigId/confirm" $null $token
Check 'oversized confirm accepted (202)' ($bigConfirm.Status -eq 202)
$rejected = Wait-Status "$api/sales/$bigId" $token 'Draft'
Check 'insufficient stock returns sale to Draft' ($rejected.status -eq 'Draft')
$p = (Invoke-Api 'GET' "$api/products/$productId" $null $token).Json
Check 'stock still 17 after rejection' ($p.quantity -eq 17)

$badSale = Invoke-Api 'POST' "$api/sales" @{ clientId = 999999; lines = @(@{ productId = $productId; quantity = 1 }) } $token
Check 'unknown client rejected (400)' ($badSale.Status -eq 400)

$user = Invoke-Api 'POST' "$api/users" @{ username = 'sami'; email = 'sami@erp.local'; firstName = 'Sami'; lastName = 'Test'; password = 'sami123'; role = 'sales' } $token
Check 'create user (201)' ($user.Status -eq 201)
$samiToken = Get-Token 'sami' 'sami123'
Check 'new user can log in' ($null -ne $samiToken)
$samiSales = Invoke-Api 'GET' "$api/sales" $null $samiToken
Check 'salesperson can list sales (200)' ($samiSales.Status -eq 200)
$samiUsers = Invoke-Api 'GET' "$api/users" $null $samiToken
Check 'salesperson cannot admin users (403)' ($samiUsers.Status -eq 403)

Write-Host ''
if ($failures -gt 0) { Write-Host "$failures check(s) FAILED"; exit 1 }
Write-Host 'All checks passed.'
exit 0
