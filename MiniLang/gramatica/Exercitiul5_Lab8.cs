// De adaugat în proiectul Lab8 (Program.cs), pentru verificarea gramaticii MiniLang.
// 1. Copiati minilang.txt și if_clasic.txt în directorul date al proiectului Lab8.
// 2. In Main, in switch, adaugați linia:   case "5": Exercitiul5(); break;
// 3. Adaugați metoda de mai jos în clasa Program (de exemplu dupa Exercitiul4).
// 4. Rulati:  dotnet run -- 5

    static void Exercitiul5()
    {
        var g = Gramatica.Citeste(Cale("minilang.txt"));
        g.Afiseaza("Gramatica MiniLang (nucleu + opțiunea A)");

        Console.WriteLine();
        Console.WriteLine("Recursivitatea la stânga:");
        Recursivitate.Raporteaza(g);

        Console.WriteLine();
        Console.WriteLine("Factorizarea:");
        Factorizare.Verifica(g);

        Console.WriteLine();
        Console.WriteLine("Numărul derivărilor stângi (1 = o singură interpretare):");
        string[] siruri =
        {
            "print ( NUM - NUM - NUM ) ;",
            "print ( NUM + NUM * NUM ) ;",
            "print ( true || false && false ) ;",
            "print ( ID < ID == ID > ID ) ;",
            "print ( ! ID && - ID < NUM ) ;",
            "double ID = int ( ID + REAL ) / NUM ;",
            "if ( ID ) if ( ID ) print ( NUM ) ; else print ( NUM ) ;",
            "if ( ID ) while ( ID ) if ( ID ) ID = NUM ; else ID = NUM ;",
            "if ( ID ) { ID = NUM ; } else if ( ID ) { read ( ID ) ; } else { }",
        };
        foreach (var s in siruri)
            Console.WriteLine($"  {Limbaj.DerivariStangi(g, Atomi(s)).Count}   {s}");

        Console.WriteLine();
        Console.WriteLine("Arborele de derivare pentru 10 - 4 - 3:");
        var atomi = Atomi("print ( NUM - NUM - NUM ) ;");
        Limbaj.AfiseazaArbore(g, Limbaj.DerivariStangi(g, atomi)[0]);

        Console.WriteLine();
        var clasic = Gramatica.Citeste(Cale("if_clasic.txt"));
        clasic.Afiseaza("Comparație: varianta clasică a lui if");
        AfiseazaDerivari(clasic, "if ( ID ) if ( ID ) print ( NUM ) ; else print ( NUM ) ;");
        ComparaLimbaje(clasic, IfNeambiguu(), 18);
    }

    // aceeasi parte de instructiuni ca in minilang.txt, cu aceleasi instructiuni simple ca in if_clasic.txt
    static Gramatica IfNeambiguu() => Gramatica.DinText(
        "Program -> ListaInstr\n" +
        "ListaInstr -> Instr ListaInstr | ε\n" +
        "Instr -> Inchisa | Deschisa\n" +
        "Inchisa -> if ( ID ) Inchisa else Inchisa | while ( ID ) Inchisa | print ( NUM ) ;\n" +
        "Deschisa -> if ( ID ) DeschisaR | while ( ID ) Deschisa\n" +
        "DeschisaR -> Instr | Inchisa else Deschisa\n");
