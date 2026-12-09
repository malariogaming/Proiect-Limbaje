using System.Globalization;

namespace MiniLang;

// Analizorul lexical, pornit din Laboratorul 7.
// Se opreste la prima eroare lexicala, aruncand EroareMiniLang.
public class AnalizorLexical
{
    static readonly Dictionary<string, Clasa> CuvinteCheie = new()
    {
        ["int"] = Clasa.Int, ["bool"] = Clasa.Bool, ["double"] = Clasa.Double,
        ["true"] = Clasa.True, ["false"] = Clasa.False,
        ["if"] = Clasa.If, ["else"] = Clasa.Else, ["while"] = Clasa.While,
        ["print"] = Clasa.Print, ["read"] = Clasa.Read,
    };

    readonly string _text;
    int _poz, _linie = 1, _coloana = 1;

    public AnalizorLexical(string text)
    {
        _text = text;
    }

    // toti atomii textului, ultimul fiind Eof
    public List<Atom> TotiAtomii()
    {
        var lista = new List<Atom>();
        Atom a;
        do
        {
            a = NextToken();
            lista.Add(a);
        } while (a.Clasa != Clasa.Eof);
        return lista;
    }

    public Atom NextToken()
    {
        // 1. spatiile si comentariile se consuma aici
        while (true)
        {
            while (Urm() == ' ' || Urm() == '\t' || Urm() == '\r' || Urm() == '\n')
                Avanseaza();
            if (Urm() == '/' && Urm(1) == '/')
            {
                while (Urm() != '\n' && Urm() != '\0')
                    Avanseaza();
                continue;
            }
            break;
        }

        // 2. sfarsitul textului
        if (Urm() == '\0')
            return new Atom(Clasa.Eof, "", null, _linie, _coloana);

        // 3. alegerea dupa primul caracter
        char c = Urm();
        if (LiteraAscii(c)) return CitesteIdentificator();
        if (char.IsAsciiDigit(c)) return CitesteNumar();
        return CitesteOperator();
    }

    // caracterul de la pozitia curenta + k; '\0' dupa sfarsitul textului
    char Urm(int k = 0) => _poz + k < _text.Length ? _text[_poz + k] : '\0';

    // trece la caracterul urmator si actualizeaza linia si coloana
    void Avanseaza()
    {
        if (Urm() == '\n') { _linie++; _coloana = 1; }
        else _coloana++;
        _poz++;
    }

    static bool LiteraAscii(char c) => char.IsAsciiLetter(c) || c == '_';

    static EroareMiniLang Eroare(int linie, int coloana, string mesaj) =>
        new("lexicala", linie, coloana, mesaj);

    Atom CitesteIdentificator()
    {
        int linie = _linie, coloana = _coloana, start = _poz;
        while (LiteraAscii(Urm()) || char.IsAsciiDigit(Urm()))
            Avanseaza();
        string lexem = _text[start.._poz];

        if (CuvinteCheie.TryGetValue(lexem, out Clasa cuvant))
            return new Atom(cuvant, lexem, null, linie, coloana);
        return new Atom(Clasa.Id, lexem, null, linie, coloana);
    }

    // literal intreg:  cifre
    // literal real:    cifre ( . cifre )? ( (e|E) (+|-)? cifre )?   cu cel putin una dintre partile optionale
    Atom CitesteNumar()
    {
        int linie = _linie, coloana = _coloana, start = _poz;
        bool real = false;

        CitesteCifre();
        if (Urm() == '.')
        {
            real = true;
            Avanseaza();
            if (!char.IsAsciiDigit(Urm()))
                throw Eroare(linie, coloana,
                    $"literal real incomplet '{_text[start.._poz]}': dupa punct trebuie sa urmeze cel putin o cifra");
            CitesteCifre();
        }
        if (Urm() == 'e' || Urm() == 'E')
        {
            real = true;
            Avanseaza();
            if (Urm() == '+' || Urm() == '-')
                Avanseaza();
            if (!char.IsAsciiDigit(Urm()))
                throw Eroare(linie, coloana,
                    $"literal real incomplet '{_text[start.._poz]}': exponentul nu are cifre");
            CitesteCifre();
        }

        string lexem = _text[start.._poz];
        if (real)
            return new Atom(Clasa.Real, lexem, double.Parse(lexem, CultureInfo.InvariantCulture), linie, coloana);

        // verificarea depasirii se face numai pentru literalii intregi (2147483648.5 este un real valid)
        if (!int.TryParse(lexem, NumberStyles.None, CultureInfo.InvariantCulture, out int valoare))
            throw Eroare(linie, coloana, $"literalul {lexem} depaseste valoarea maxima a tipului int");
        return new Atom(Clasa.Numar, lexem, valoare, linie, coloana);
    }

    void CitesteCifre()
    {
        while (char.IsAsciiDigit(Urm()))
            Avanseaza();
    }

    Atom CitesteOperator()
    {
        int linie = _linie, coloana = _coloana;
        char c = Urm(), d = Urm(1);          // d: caracterul urmator, privit fara a fi consumat

        Atom Unu(Clasa k)
        {
            Avanseaza();
            return new Atom(k, c.ToString(), null, linie, coloana);
        }
        Atom Doi(Clasa k)
        {
            Avanseaza();
            Avanseaza();
            return new Atom(k, $"{c}{d}", null, linie, coloana);
        }

        switch (c)
        {
            case '+': return Unu(Clasa.Plus);
            case '-': return Unu(Clasa.Minus);
            case '*': return Unu(Clasa.Inmultit);
            case '/': return Unu(Clasa.Impartit);
            case '%': return Unu(Clasa.Rest);
            case '(': return Unu(Clasa.ParDesch);
            case ')': return Unu(Clasa.ParInch);
            case '{': return Unu(Clasa.AcoladaDesch);
            case '}': return Unu(Clasa.AcoladaInch);
            case ';': return Unu(Clasa.PunctVirgula);
            case '=': return d == '=' ? Doi(Clasa.Egal) : Unu(Clasa.Atribuire);
            case '!': return d == '=' ? Doi(Clasa.Diferit) : Unu(Clasa.Not);
            case '<': return d == '=' ? Doi(Clasa.MicEgal) : Unu(Clasa.Mic);
            case '>': return d == '=' ? Doi(Clasa.MareEgal) : Unu(Clasa.Mare);
            case '&':
                if (d == '&') return Doi(Clasa.Si);
                throw Eroare(linie, coloana, "operator incomplet '&': se astepta '&&'");
            case '|':
                if (d == '|') return Doi(Clasa.Sau);
                throw Eroare(linie, coloana, "operator incomplet '|': se astepta '||'");
        }
        throw Eroare(linie, coloana, $"caracter neasteptat '{c}' (U+{(int)c:X4})");
    }
}