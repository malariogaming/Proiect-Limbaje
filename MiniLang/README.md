# MiniLang

Interpretor in C# pentru mini-limbajul MiniLang: nucleul si optiunea A (numere reale).

## Structura

- `MiniLang.Core`: analizorul lexical (`AnalizorLexical`), atomii (`Atom`, `Clasa`), analizorul sintactic (`AnalizorSintactic`), arborele sintactic abstract (`Arbore.cs`), afisarea lui (`AfisorArbore`) si erorile (`EroareMiniLang`)
- `MiniLang.Cli`: aplicatia de consola, cu executabilul `minilang`
- `teste`: programele de test; `erori_lexicale` si `erori_sintactice` contin cate o eroare in fiecare fisier, iar `erori_sintactice/rezultate.md` contine mesajele obtinute
- `gramatica`: gramatica limbajului (format Lab8), codul cu care a fost verificata in Lab8 si iesirea verificarii

## Rulare

```
dotnet build
dotnet run --project MiniLang.Cli -- teste/nucleu.txt --atomi
dotnet run --project MiniLang.Cli -- teste/arbore_nucleu.txt --arbore
```

Sau direct cu executabilul: `MiniLang.Cli/bin/Debug/net8.0/minilang teste/nucleu.txt --atomi`.

- `--atomi` afiseaza tabelul atomilor si se opreste dupa analiza lexicala.
- `--arbore` afiseaza arborele sintactic abstract si se opreste dupa analiza sintactica.
- Fara optiune, programul este deocamdata numai analizat sintactic.

Analiza se opreste la prima eroare lexicala sau sintactica din text. Mesajele de eroare se scriu la iesirea de eroare, in forma `Eroare <categorie> la <linie>:<coloana>: <mesaj>`.

## Stadiile

- [x] Etapa 1: analiza lexicala si gramatica
- [x] Etapa 2: analiza sintactica
- [ ] Etapa 3: analiza semantica si interpretarea

## Limitari cunoscute

- Un literal real prea mare (de exemplu `1e400`) nu este semnalat ca eroare; valoarea lui devine infinit.
- O expresie fara paranteze, dar cu foarte multi operatori (zeci de mii de termeni), nu este oprita de limita de 500 de niveluri, iar afisarea arborelui ei cu `--arbore` depaseste stiva.
