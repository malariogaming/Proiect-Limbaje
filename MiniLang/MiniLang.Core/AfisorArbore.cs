using System.Globalization;

namespace MiniLang;

// Afisarea arborelui sintactic abstract (optiunea --arbore): cate un nod pe linie,
// fiii cu doua spatii mai la dreapta decat parintele (Laboratorul 11).
public static class AfisorArbore
{
    // eticheta arata rolul fiului in nodul parinte (conditie, atunci, altfel, corp)
    public static void Afiseaza(Nod n, TextWriter iesire, int nivel = 0, string eticheta = "")
    {
        void Linie(string text) => iesire.WriteLine(new string(' ', 2 * nivel) + eticheta + text);
        void Fiu(Nod fiu, string rol = "") => Afiseaza(fiu, iesire, nivel + 1, rol);

        switch (n)
        {
            case Literal l: Linie($"Literal {Valoare(l.Valoare)}"); break;
            case Variabila v: Linie($"Variabila {v.Nume}"); break;
            case OperatieUnara u:
                Linie($"OperatieUnara {Simbol(u.Operator)}");
                Fiu(u.Operand);
                break;
            case OperatieBinara b:
                Linie($"OperatieBinara {Simbol(b.Operator)}");
                Fiu(b.Stanga);
                Fiu(b.Dreapta);
                break;
            case Conversie c:
                Linie($"Conversie {Simbol(c.Tip)}");
                Fiu(c.Operand);
                break;

            case Program p:
                Linie("Program");
                foreach (var i in p.Instructiuni) Fiu(i);
                break;
            case Declaratie d:
                Linie($"Declaratie {Simbol(d.Tip)} {d.Nume}");
                if (d.Initializare != null) Fiu(d.Initializare);
                break;
            case Atribuire a:
                Linie($"Atribuire {a.Nume}");
                Fiu(a.Valoare);
                break;
            case Afisare a:
                Linie("Afisare");
                Fiu(a.Valoare);
                break;
            case Citire c: Linie($"Citire {c.Nume}"); break;
            case Daca d:
                Linie("Daca");
                Fiu(d.Conditie, "conditie: ");
                Fiu(d.Atunci, "atunci: ");
                if (d.Altfel != null) Fiu(d.Altfel, "altfel: ");
                break;
            case CatTimp c:
                Linie("CatTimp");
                Fiu(c.Conditie, "conditie: ");
                Fiu(c.Corp, "corp: ");
                break;
            case Bloc b:
                Linie("Bloc");
                foreach (var i in b.Instructiuni) Fiu(i);
                break;
            default: throw new InvalidOperationException($"nod necunoscut: {n.GetType().Name}");
        }
    }

    // un double cu valoare intreaga se scrie cu ".0", ca sa se deosebeasca in arbore de un int (1.0 fata de 1)
    static string Valoare(object v)
    {
        if (v is bool b) return b ? "true" : "false";
        string text = Convert.ToString(v, CultureInfo.InvariantCulture);
        return v is double && text.All(char.IsAsciiDigit) ? text + ".0" : text;
    }

    // textul din program al unui operator sau al unui tip
    static string Simbol(Clasa c) => c switch
    {
        Clasa.Sau => "||", Clasa.Si => "&&", Clasa.Not => "!",
        Clasa.Egal => "==", Clasa.Diferit => "!=",
        Clasa.Mic => "<", Clasa.MicEgal => "<=", Clasa.Mare => ">", Clasa.MareEgal => ">=",
        Clasa.Plus => "+", Clasa.Minus => "-",
        Clasa.Inmultit => "*", Clasa.Impartit => "/", Clasa.Rest => "%",
        Clasa.Int => "int", Clasa.Bool => "bool", Clasa.Double => "double",
        _ => c.ToString()
    };
}
