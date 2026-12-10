string[] zeilen = new string[10000];
int anzahlZeilen = 0;

Console.WriteLine("Füge deinen Input ein und drücke dann Enter, bis es weitergeht:");

string eingabe = Console.ReadLine();
while (eingabe != "")
{
    zeilen[anzahlZeilen] = eingabe.Trim();
    anzahlZeilen = anzahlZeilen + 1;
    eingabe = Console.ReadLine();
}

long ergebnis = 1;

for (int runde = 0; runde < 3; runde++)
{
    string besteId = "";
    int besteAnzahl = 0;

    for (int i = 0; i < anzahlZeilen; i++)
    {
        int anzahl = 0;
        for (int j = 0; j < anzahlZeilen; j++)
        {
            if (zeilen[j] == zeilen[i] && zeilen[i] != "")
            {
                anzahl = anzahl + 1;
            }
        }

        if (anzahl > besteAnzahl)
        {
            besteAnzahl = anzahl;
            besteId = zeilen[i];
        }
    }

    Console.WriteLine(besteId + " kommt " + besteAnzahl + " mal vor");
    ergebnis = ergebnis * long.Parse(besteId);

    for (int i = 0; i < anzahlZeilen; i++)
    {
        if (zeilen[i] == besteId)
        {
            zeilen[i] = "";
        }
    }
}

Console.WriteLine("ANTWORT: " + ergebnis);
Console.ReadKey();
