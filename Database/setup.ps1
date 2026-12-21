$ErrorActionPreference="Stop"
$env:ASPNETCORE_ENVIRONMENT="Development"
$existing=@(dotnet user-secrets list --project QLBH.API)
foreach($key in 'DemoPassword','JwtKey'){
 if(!($existing -match "^$key = ")){
 $bytes=New-Object byte[] 48
 [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
 $secret=[Convert]::ToBase64String($bytes)
 if($key -eq 'DemoPassword'){$secret=$secret.Substring(0,16)+'a1!'}
 @{$key=$secret} | ConvertTo-Json | dotnet user-secrets set --project QLBH.API
 }
}
dotnet tool restore
dotnet ef database update -p QLBH.Infrastructure -s QLBH.API
if($LASTEXITCODE){throw 'Migration failed'}
dotnet run --project QLBH.API --no-build -- --seed
if($LASTEXITCODE){throw 'Seed failed'}
sqlcmd -S . -E -C -d QLBH_DB -i Database/verify.sql -W
