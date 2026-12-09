namespace MiniLang;

// Clasele de atomi ale limbajului MiniLang (nucleu + optiunea A, numere reale)
public enum Clasa
{
    Id, Numar, Real,
    // cuvinte cheie
    Int, Bool, Double, True, False, If, Else, While, Print, Read,
    // operatori
    Plus, Minus, Inmultit, Impartit, Rest,
    Atribuire, Egal, Diferit, Mic, MicEgal, Mare, MareEgal,
    Si, Sau, Not,
    // delimitatori
    ParDesch, ParInch, AcoladaDesch, AcoladaInch, PunctVirgula,
    Eof
}

// Valoare: int pentru Numar, double pentru Real, null pentru ceilalti atomi
public record Atom(Clasa Clasa, string Lexem, object Valoare, int Linie, int Coloana);