# Ruleaza interpretorul pe fiecare fisier din teste/erori_lexicale si afiseaza mesajul obtinut.
# Se porneste din radacina folder-ului:
#   powershell -ExecutionPolicy Bypass -File teste/ruleaza_erori.ps1
[Console]::OutputEncoding = [Text.Encoding]::UTF8
dotnet build MiniLang.Cli --nologo -v q | Out-Null
$exe = "MiniLang.Cli/bin/Debug/net8.0/minilang.exe"
Get-ChildItem teste/erori_lexicale/*.txt | ForEach-Object {
    $mesaj = & $exe $_.FullName 2>&1 | ForEach-Object { "$_" }
    "{0}: {1}" -f $_.Name, ($mesaj -join " ")
}
