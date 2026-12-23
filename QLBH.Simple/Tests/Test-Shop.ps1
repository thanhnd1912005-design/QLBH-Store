$projectRoot = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
$db = 'QLBH_Simple_Test_' + [guid]::NewGuid().ToString('N')
$env:ConnectionStrings__Products = "Server=.;Database=$db;Integrated Security=true;TrustServerCertificate=true"
$url = 'http://127.0.0.1:5298'
$server = Start-Process dotnet -WorkingDirectory $projectRoot -ArgumentList "bin/Debug/net10.0/QLBH.Simple.dll --urls $url" -WindowStyle Hidden -PassThru -RedirectStandardOutput "$projectRoot/test.log" -RedirectStandardError "$projectRoot/error.log"
try {
    for ($i=0; $i -lt 30; $i++) {
        Start-Sleep 1
        if ($server.HasExited) { Get-Content "$projectRoot/error.log" -TotalCount 4; throw "Startup failed" }
        if (Select-String -Path "$projectRoot/test.log" -Pattern 'Now listening' -Quiet) { break }
    }
    $page = (Invoke-WebRequest $url -UseBasicParsing -SessionVariable session).Content
    $token = [regex]::Match($page,'name="__RequestVerificationToken"[^>]*value="([^"]+)"').Groups[1].Value
    function Submit-ProductForm($action,$body,$expected) {
        $body.__RequestVerificationToken = $token
        $html = (Invoke-WebRequest "$url/Products/$action" -Method Post -WebSession $session -Body $body -UseBasicParsing).Content
        $decoded = [Net.WebUtility]::HtmlDecode($html)
        if ($decoded -notmatch $expected) { throw "Failed $action $expected $($decoded -split '<section>' | Select-Object -First 1)" }
        return $decoded
    }
    function Get-ProductVersion($html) {
        return [regex]::Match($html,'name="version" value="([^"]+)"').Groups[1].Value
    }
    $null = Submit-ProductForm Save @{id=0;name=' ';price=1;stock=2} 'role="alert"'
    $null = Submit-ProductForm Save @{id=0;name='Test';price=1} 'role="alert"'
    $null = Submit-ProductForm Save @{id=0;name='Test';price=0;stock=2} 'role="alert"'
    $null = Submit-ProductForm Save @{id=0;name='Test';price=1;stock=-1} 'role="alert"'
    $page = Submit-ProductForm Save @{id=0;name='Test';price=200000;stock=4} '<h3>Test</h3>'
    $page = Submit-ProductForm Save @{id=1;version=(Get-ProductVersion $page);name='Demo';price=250000;stock=3} '<h3>Demo</h3>'
    foreach ($query in 'search=emo&min=250000&max=250000','search=abc','min=250001','max=249999') {
        $result = (Invoke-WebRequest "$url/?$query" -UseBasicParsing).Content
        if ($result.Contains('<h3>Demo</h3>') -ne $query.StartsWith('search=emo')) { throw $query }
    }
    foreach ($query in 'min=2&max=1','min=-1') {
        $result = (Invoke-WebRequest "$url/?$query" -UseBasicParsing -WebSession $session).Content
        if (!$result.Contains('role="alert"')) { throw $query }
    }
    $null = Submit-ProductForm Save @{id=1;version=(Get-ProductVersion $page);name='Demo';price=1} 'role="alert"'
    $null = Submit-ProductForm Buy @{id=1;quantity=-1} 'role="alert"'
    $null = Submit-ProductForm Buy @{id=1;quantity=0} 'role="alert"'
    $null = Submit-ProductForm Buy @{id=1;quantity=4} 'role="alert"'
    $old = Get-ProductVersion $page
    $page = Submit-ProductForm Buy @{id=1;quantity=2;price=1;total=1} '2 . Demo .*500\.000 .* 50\.000 .* 450\.000'
    if ($page -notmatch 'ID 1 [^<]* 1</small>') { throw 'Remaining stock' }
    $null = Submit-ProductForm Save @{id=1;version=$old;name='Demo';price=250000;stock=3} 'role="alert"'
    $null = Submit-ProductForm Buy @{id=1;quantity=2} 'role="alert"'
    $page = Submit-ProductForm Buy @{id=1;quantity=1} '250\.000 .* 0 .* 250\.000'
    $null = Submit-ProductForm Buy @{id=1;quantity=1} 'role="alert"'
    if ($page -notmatch 'ID 1 [^<]* 0</small>') { throw 'Sold out' }
    $page = Submit-ProductForm Save @{id=1;version=(Get-ProductVersion $page);name='Demo';price=499999;stock=1} 'role="status"'
    $page = Submit-ProductForm Buy @{id=1;quantity=1} '499\.999 .* 0 .* 499\.999'
    $page = Submit-ProductForm Save @{id=1;version=(Get-ProductVersion $page);name='Demo';price=300000;stock=2} 'role="status"'
    $page = Submit-ProductForm Buy @{id=1;quantity=2} '600\.000 .* 60\.000 .* 540\.000'
    $null = Submit-ProductForm Delete @{id=1;version=$old} 'role="alert"'
    $page = Submit-ProductForm Delete @{id=1;version=(Get-ProductVersion $page)} 'role="status"'
    if ($page.Contains('<h3>Demo</h3>')) { throw 'Delete failed' }
    'PASS'
} finally {
    if (!$server.HasExited) { Stop-Process -Id $server.Id; $server.WaitForExit() }
    sqlcmd -S . -E -C -b -Q "IF DB_ID('$db') IS NOT NULL DROP DATABASE [$db]"
    if ($LASTEXITCODE) { throw "Cleanup failed for $db" }
}
