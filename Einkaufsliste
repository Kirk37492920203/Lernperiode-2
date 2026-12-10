double summe = 0;
string liste = "";

Console.WriteLine("=== EINKAUFSLISTE ===");

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1 = Milch     1.50 CHF");
    Console.WriteLine("2 = Brot      3.20 CHF");
    Console.WriteLine("3 = Äpfel     2.80 CHF");
    Console.WriteLine("4 = Nudeln    1.90 CHF");
    Console.WriteLine("5 = Käse      5.50 CHF");
    Console.WriteLine("6 = Cola      2.20 CHF");
    Console.WriteLine("0 = Fertig");
    Console.Write("Was willst du kaufen? ");
    string wahl = Console.ReadLine();

    if (wahl == "0")
    {
        break;
    }

    string produkt = "";
    double preis = 0;

    if (wahl == "1")
    {
        produkt = "Milch";
        preis = 1.50;
    }
    else if (wahl == "2")
    {
        produkt = "Brot";
        preis = 3.20;
    }
    else if (wahl == "3")
    {
        produkt = "Äpfel";
        preis = 2.80;
    }
    else if (wahl == "4")
    {
        produkt = "Nudeln";
        preis = 1.90;
    }
    else if (wahl == "5")
    {
        produkt = "Käse";
        preis = 5.50;
    }
    else if (wahl == "6")
    {
        produkt = "Cola";
        preis = 2.20;
    }
    else
    {
        Console.WriteLine("Das gibt es nicht!");
    }

    if (produkt != "")
    {
        summe = summe + preis;
        liste = liste + produkt + "   " + preis.ToString("0.00") + " CHF\n";
        Console.WriteLine(produkt + " hinzugefügt! Bisher: " + summe.ToString("0.00") + " CHF");
    }
}

Console.WriteLine();
Console.WriteLine("=== DEINE LISTE ===");
Console.Write(liste);
Console.WriteLine("-------------------");
Console.WriteLine("TOTAL: " + summe.ToString("0.00") + " CHF");
Console.ReadKey();
