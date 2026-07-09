$bin = "C:\Users\Peher\OneDrive\Documents\phonebook_Dotnet 4.7 webapi - Copy\backend-dotnet\Phonebook.API\bin"
$dlls = @(
    "System.Memory.dll",
    "System.Buffers.dll",
    "System.Runtime.CompilerServices.Unsafe.dll",
    "System.Threading.Tasks.Extensions.dll",
    "System.Numerics.Vectors.dll"
)
foreach ($dll in $dlls) {
    $path = Join-Path $bin $dll
    if (Test-Path $path) {
        $a = [System.Reflection.AssemblyName]::GetAssemblyName($path)
        $tok = ($a.GetPublicKeyToken() | ForEach-Object { $_.ToString('x2') }) -join ''
        Write-Output "$dll  v=$($a.Version)  tok=$tok"
    } else {
        Write-Output "$dll  NOT IN BIN"
    }
}
