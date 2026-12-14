# Menjalankan Final Exam ASP.NET Core MVC.
# Otomatis menambahkan folder dotnet ke PATH jika terminal belum mengenali perintah dotnet.
$dotnetDir = Join-Path $env:ProgramFiles 'dotnet'
if ($env:Path -notlike "*$dotnetDir*") {
    $env:Path = "$dotnetDir;$env:Path"
}

Set-Location $PSScriptRoot
& dotnet run
