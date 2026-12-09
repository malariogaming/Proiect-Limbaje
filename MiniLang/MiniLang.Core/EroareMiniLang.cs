namespace MiniLang;

// O singura clasa pentru toate erorile interpretorului.
// Categoria este "lexicala", "sintactica", "semantica" sau "de executie".
// Mesajul are forma ceruta: Eroare <categorie> la <linie>:<coloana>: <mesaj>
public class EroareMiniLang : Exception
{
    public string Categorie { get; }
    public int Linie { get; }
    public int Coloana { get; }

    public EroareMiniLang(string categorie, int linie, int coloana, string mesaj)
        : base($"Eroare {categorie} la {linie}:{coloana}: {mesaj}")
    {
        Categorie = categorie;
        Linie = linie;
        Coloana = coloana;
    }
}
