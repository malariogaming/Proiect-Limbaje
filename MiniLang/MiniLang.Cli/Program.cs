// MiniLang - interpretor pentru un mini-limbaj imperativ (nucleu + optiunea A, numere reale)
// Rulare:  minilang program.txt [--atomi | --arbore]
//   --atomi   afiseaza tabelul atomilor si se opreste dupa analiza lexicala
//   --arbore  afiseaza arborele sintactic abstract si se opreste dupa analiza sintactica

using System.Globalization;
using System.Text;
using MiniLang;

Console.OutputEncoding = Encoding.UTF8;
// valorile double se afiseaza cu punct zecimal, indiferent de setarile regionale ale calculatorului
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

string fisier = args.FirstOrDefault(a => !a.StartsWith("--"));
bool optAtomi = args.Contains("--atomi");
bool optArbore = args.Contains("--arbore");

if (fisier == null)
{
    Console.Error.WriteLine("Utilizare: minilang program.txt [--atomi | --arbore]");
    return 2;
}

string text;
try
{
    text = File.ReadAllText(fisier);
}
catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
{
    Console.Error.WriteLine($"Fisierul '{fisier}' nu poate fi citit: {e.Message}");
    return 2;
}

try
{
    // etapa 1: analiza lexicala
    if (optAtomi)
    {
        AfiseazaAtomi(new AnalizorLexical(text).TotiAtomii());
        return 0;
    }

    // etapa 2: analiza sintactica; analizorul cere atomii pe rand, deci se raporteaza prima eroare din text
    var program = new AnalizorSintactic(text).AnalizeazaProgram();
    if (optArbore)
    {
        AfisorArbore.Afiseaza(program, Console.Out);
        return 0;
    }

    // etapa 3: analiza semantica si interpretarea se adauga aici
    Console.Error.WriteLine($"Analiza sintactica s-a incheiat fara erori ({program.Instructiuni.Count} instructiuni); etapa 3 nu este inca implementata.");
    return 0;
}
catch (EroareMiniLang e)
{
    Console.Error.WriteLine(e.Message);
    return 1;
}

static void AfiseazaAtomi(List<Atom> atomi)
{
    Console.WriteLine($"{"Clasa",-14} {"Lexem",-12} {"Valoare",-12} {"Linie",5} {"Coloana",7}");
    foreach (var a in atomi)
        Console.WriteLine($"{a.Clasa,-14} {a.Lexem,-12} {a.Valoare,-12} {a.Linie,5} {a.Coloana,7}");
}