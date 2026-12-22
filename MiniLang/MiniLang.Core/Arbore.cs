namespace MiniLang;

// Nodurile arborelui sintactic abstract (Laboratoarele 10 si 11, plus optiunea A).
// Parantezele, acoladele si ';' nu apar in arbore: gruparea este data de forma lui.

public abstract record Nod(int Linie, int Coloana);

// ---------------------------------------------------------------- expresii
// Pozitia unei operatii este pozitia operatorului; a celorlalte noduri, pozitia primului atom.

// Valoare: int, double sau bool
public record Literal(object Valoare, int Linie, int Coloana) : Nod(Linie, Coloana);
public record Variabila(string Nume, int Linie, int Coloana) : Nod(Linie, Coloana);
public record OperatieUnara(Clasa Operator, Nod Operand, int Linie, int Coloana) : Nod(Linie, Coloana);
public record OperatieBinara(Clasa Operator, Nod Stanga, Nod Dreapta, int Linie, int Coloana) : Nod(Linie, Coloana);
// optiunea A: int(expresie) sau double(expresie); Tip este Clasa.Int sau Clasa.Double
public record Conversie(Clasa Tip, Nod Operand, int Linie, int Coloana) : Nod(Linie, Coloana);

// ---------------------------------------------------------------- instructiuni

public record Program(List<Nod> Instructiuni, int Linie, int Coloana) : Nod(Linie, Coloana);
// Tip: Clasa.Int, Clasa.Bool sau Clasa.Double; Initializare este null daca lipseste
public record Declaratie(Clasa Tip, string Nume, Nod Initializare, int Linie, int Coloana) : Nod(Linie, Coloana);
public record Atribuire(string Nume, Nod Valoare, int Linie, int Coloana) : Nod(Linie, Coloana);
public record Afisare(Nod Valoare, int Linie, int Coloana) : Nod(Linie, Coloana);
public record Citire(string Nume, int Linie, int Coloana) : Nod(Linie, Coloana);
// Altfel este null daca lipseste ramura else
public record Daca(Nod Conditie, Nod Atunci, Nod Altfel, int Linie, int Coloana) : Nod(Linie, Coloana);
public record CatTimp(Nod Conditie, Nod Corp, int Linie, int Coloana) : Nod(Linie, Coloana);
// Blocul ramane in arbore pentru ca deschide un domeniu de vizibilitate (etapa 3)
public record Bloc(List<Nod> Instructiuni, int Linie, int Coloana) : Nod(Linie, Coloana);
