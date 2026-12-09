# MiniLang

Interpretor in C# pentru mini-limbajul MiniLang: nucleul si optiunea A (numere reale).

## Structura

- `MiniLang.Core`: analizorul lexical (`AnalizorLexical`), atomii (`Atom`, `Clasa`) si erorile (`EroareMiniLang`)
- `MiniLang.Cli`: aplicatia de consola, cu executabilul `minilang`
- `teste`: programele de test
- `gramatica`: gramatica limbajului (format Lab8), codul cu care a fost verificata in Lab8 si iesirea verificarii

## Rulare

```
dotnet build
dotnet run --project MiniLang.Cli -- teste/nucleu.txt --atomi
```

Sau direct cu executabilul: `MiniLang.Cli/bin/Debug/net8.0/minilang teste/nucleu.txt --atomi`.

- `--atomi` afiseaza tabelul atomilor si se opreste dupa analiza lexicala.
- `--arbore` afiseaza arborele sintactic abstract (etapa 2).

Mesajele de eroare se scriu la iesirea de eroare, in forma `Eroare <categorie> la <linie>:<coloana>: <mesaj>`.

## Stadiile

- [x] Etapa 1: analiza lexicala si gramatica
- [ ] Etapa 2: analiza sintactica
- [ ] Etapa 3: analiza semantica si interpretarea

## Limitari cunoscute

- Un literal real prea mare (de exemplu `1e400`) nu este semnalat ca eroare; valoarea lui devine infinit.
