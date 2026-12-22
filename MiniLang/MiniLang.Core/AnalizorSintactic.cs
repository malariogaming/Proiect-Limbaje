namespace MiniLang;

// Analizorul sintactic prin coborare recursiva (Laboratoarele 10 si 11): cate o functie pentru fiecare neterminal.
// Alternativa se alege dupa atomul curent, fara reveniri.
// Se opreste la prima eroare, aruncand EroareMiniLang; erorile lexicale trec nemodificate.
public class AnalizorSintactic
{
    public const int Limita = 500;      // adancimea maxima de imbricare

    readonly AnalizorLexical _lex;
    Atom _curent;                       // atomul curent, inca neconsumat
    int _adancime;                      // contor comun pentru instructiuni, blocuri si expresii

    public AnalizorSintactic(string text)
    {
        _lex = new AnalizorLexical(text);
        _curent = _lex.NextToken();
    }

    // ------------------------------------------------------------ functii ajutatoare

    // intoarce atomul curent si citeste atomul urmator
    Atom Avanseaza()
    {
        var a = _curent;
        _curent = _lex.NextToken();
        return a;
    }

    // consuma atomul curent daca are clasa ceruta; altfel, eroare
    Atom Asteapta(Clasa clasa, string ce) =>
        _curent.Clasa == clasa ? Avanseaza() : throw Eroare(ce, _curent);

    static EroareMiniLang Eroare(string ce, Atom gasit) =>
        new("sintactica", gasit.Linie, gasit.Coloana, $"se astepta {ce}, s-a gasit {Descrie(gasit)}");

    static string Descrie(Atom a) => a.Clasa == Clasa.Eof ? "sfarsitul fisierului" : $"'{a.Lexem}'";

    // un nivel de imbricare in plus; cine apeleaza Intra() scade contorul in finally.
    // Limita este necesara pentru ca in .NET depasirea stivei nu poate fi prinsa.
    void Intra()
    {
        if (++_adancime > Limita)
            throw new EroareMiniLang("sintactica", _curent.Linie, _curent.Coloana,
                $"imbricare prea adanca (peste {Limita} de niveluri)");
    }

    // ------------------------------------------------------------ instructiuni

    // Program -> { Instructiune } Eof
    public Program AnalizeazaProgram()
    {
        var instructiuni = new List<Nod>();
        while (_curent.Clasa != Clasa.Eof)
            instructiuni.Add(Instructiune());
        return new Program(instructiuni, 1, 1);
    }

    // Instructiune -> Declaratie | Atribuire | Afisare | Citire | Daca | CatTimp | Bloc
    Nod Instructiune()
    {
        Intra();
        try
        {
            switch (_curent.Clasa)
            {
                case Clasa.Int:
                case Clasa.Bool:
                case Clasa.Double: return Declaratie();
                case Clasa.Id: return Atribuire();
                case Clasa.Print: return Afisare();
                case Clasa.Read: return Citire();
                case Clasa.If: return Daca();
                case Clasa.While: return CatTimp();
                case Clasa.AcoladaDesch: return Bloc();
            }
            throw Eroare("o instructiune", _curent);
        }
        finally { _adancime--; }
    }

    // Declaratie -> ( int | bool | double ) Id [ = Expresie ] ;
    Nod Declaratie()
    {
        var tip = Avanseaza();
        var nume = Asteapta(Clasa.Id, "un nume de variabila");
        Nod initializare = null;
        if (_curent.Clasa == Clasa.Atribuire)
        {
            Avanseaza();
            initializare = Expresie();
        }
        Asteapta(Clasa.PunctVirgula, "';'");
        return new Declaratie(tip.Clasa, nume.Lexem, initializare, tip.Linie, tip.Coloana);
    }

    // Atribuire -> Id = Expresie ;
    Nod Atribuire()
    {
        var nume = Avanseaza();
        Asteapta(Clasa.Atribuire, "'='");
        var valoare = Expresie();
        Asteapta(Clasa.PunctVirgula, "';'");
        return new Atribuire(nume.Lexem, valoare, nume.Linie, nume.Coloana);
    }

    // Afisare -> print ( Expresie ) ;
    Nod Afisare()
    {
        var print = Avanseaza();
        var valoare = ExpresieInParanteze();
        Asteapta(Clasa.PunctVirgula, "';'");
        return new Afisare(valoare, print.Linie, print.Coloana);
    }

    // Citire -> read ( Id ) ;
    Nod Citire()
    {
        var read = Avanseaza();
        Asteapta(Clasa.ParDesch, "'('");
        var nume = Asteapta(Clasa.Id, "un nume de variabila");
        Asteapta(Clasa.ParInch, "')'");
        Asteapta(Clasa.PunctVirgula, "';'");
        return new Citire(nume.Lexem, read.Linie, read.Coloana);
    }

    // Daca -> if ( Expresie ) Instructiune [ else Instructiune ]
    Nod Daca()
    {
        var cuvantIf = Avanseaza();
        var conditie = ExpresieInParanteze();
        var atunci = Instructiune();
        Nod altfel = null;
        // else se consuma imediat ce apare, deci se leaga de cel mai apropiat if fara else
        if (_curent.Clasa == Clasa.Else)
        {
            Avanseaza();
            altfel = Instructiune();
        }
        return new Daca(conditie, atunci, altfel, cuvantIf.Linie, cuvantIf.Coloana);
    }

    // CatTimp -> while ( Expresie ) Instructiune
    Nod CatTimp()
    {
        var cuvantWhile = Avanseaza();
        var conditie = ExpresieInParanteze();
        var corp = Instructiune();
        return new CatTimp(conditie, corp, cuvantWhile.Linie, cuvantWhile.Coloana);
    }

    // Bloc -> { { Instructiune } }
    Nod Bloc()
    {
        var acolada = Avanseaza();
        var instructiuni = new List<Nod>();
        // la Eof bucla se opreste, iar Asteapta raporteaza acolada lipsa
        while (_curent.Clasa != Clasa.AcoladaInch && _curent.Clasa != Clasa.Eof)
            instructiuni.Add(Instructiune());
        Asteapta(Clasa.AcoladaInch, "'}'");
        return new Bloc(instructiuni, acolada.Linie, acolada.Coloana);
    }

    // ------------------------------------------------------------ expresii
    // cate o functie pentru fiecare nivel de precedenta, de la || (cel mai mic) la operatorii unari

    // Expresie -> Disjunctie
    Nod Expresie()
    {
        Intra();
        try { return Disjunctie(); }
        finally { _adancime--; }
    }

    // ( Expresie ), folosit de print, if, while, conversii si expresiile dintre paranteze
    Nod ExpresieInParanteze()
    {
        Asteapta(Clasa.ParDesch, "'('");
        var e = Expresie();
        Asteapta(Clasa.ParInch, "')'");
        return e;
    }

    // Un nivel binar: urmator { op urmator }
    // Arborele construit pana acum devine operandul stang al nodului nou, deci operatorii sunt asociativi la stanga.
    Nod Binar(Func<Nod> urmator, params Clasa[] operatori)
    {
        Nod stanga = urmator();
        while (operatori.Contains(_curent.Clasa))
        {
            var op = Avanseaza();
            Nod dreapta = urmator();
            stanga = new OperatieBinara(op.Clasa, stanga, dreapta, op.Linie, op.Coloana);
        }
        return stanga;
    }

    // Disjunctie -> Conjunctie { || Conjunctie }
    Nod Disjunctie() => Binar(Conjunctie, Clasa.Sau);
    // Conjunctie -> Egalitate { && Egalitate }
    Nod Conjunctie() => Binar(Egalitate, Clasa.Si);
    // Egalitate -> Relatie { ( == | != ) Relatie }
    Nod Egalitate() => Binar(Relatie, Clasa.Egal, Clasa.Diferit);
    // Relatie -> Aditiv { ( < | <= | > | >= ) Aditiv }
    Nod Relatie() => Binar(Aditiv, Clasa.Mic, Clasa.MicEgal, Clasa.Mare, Clasa.MareEgal);
    // Aditiv -> Multiplicativ { ( + | - ) Multiplicativ }
    Nod Aditiv() => Binar(Multiplicativ, Clasa.Plus, Clasa.Minus);
    // Multiplicativ -> Unar { ( * | / | % ) Unar }
    Nod Multiplicativ() => Binar(Unar, Clasa.Inmultit, Clasa.Impartit, Clasa.Rest);

    // Unar -> ( - | ! ) Unar | Primar
    Nod Unar()
    {
        if (_curent.Clasa != Clasa.Minus && _curent.Clasa != Clasa.Not)
            return Primar();

        var op = Avanseaza();
        Intra();
        try { return new OperatieUnara(op.Clasa, Unar(), op.Linie, op.Coloana); }
        finally { _adancime--; }
    }

    // Primar -> Numar | Real | true | false | Id | ( Expresie ) | int ( Expresie ) | double ( Expresie )
    Nod Primar()
    {
        var a = _curent;
        switch (a.Clasa)
        {
            case Clasa.Numar:
            case Clasa.Real:
                Avanseaza();
                return new Literal(a.Valoare, a.Linie, a.Coloana);
            case Clasa.True:
            case Clasa.False:
                Avanseaza();
                return new Literal(a.Clasa == Clasa.True, a.Linie, a.Coloana);
            case Clasa.Id:
                Avanseaza();
                return new Variabila(a.Lexem, a.Linie, a.Coloana);
            case Clasa.ParDesch:
                return ExpresieInParanteze();
            case Clasa.Int:
            case Clasa.Double:
                // un tip incepe o expresie numai daca este urmat de '('; altfel eroarea este la numele tipului
                Avanseaza();
                if (_curent.Clasa != Clasa.ParDesch)
                    throw Eroare("o expresie", a);
                return new Conversie(a.Clasa, ExpresieInParanteze(), a.Linie, a.Coloana);
        }
        throw Eroare("o expresie", a);
    }
}
