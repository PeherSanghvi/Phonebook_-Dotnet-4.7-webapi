$dll = "C:\Users\Peher\OneDrive\Documents\phonebook_Dotnet 4.7 webapi - Copy\backend-dotnet\packages\MySql.Data.8.0.33\lib\net462\MySql.Data.dll"
Add-Type -Path $dll

$connStr = "Server=localhost;Port=3306;Database=phonebook;Uid=root;Pwd=root;CharSet=utf8mb4;SslMode=None;AllowPublicKeyRetrieval=True;Connection Timeout=5;"
$conn = New-Object MySql.Data.MySqlClient.MySqlConnection($connStr)

try {
    $conn.Open()
    Write-Output "CONNECTED: $($conn.ServerVersion)"
    $cmd = $conn.CreateCommand()
    $cmd.CommandText = "SHOW TABLES;"
    $reader = $cmd.ExecuteReader()
    while ($reader.Read()) { Write-Output "  TABLE: $($reader[0])" }
    $reader.Close()
    $conn.Close()
}
catch {
    Write-Output "CONNECT FAILED: $($_.Exception.Message)"
}
