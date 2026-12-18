string farben = "roygbv";

Console.WriteLine("Füge dein Programm ein und drücke Enter:");
string programm = Console.ReadLine().Trim();

int position = 0;
int gesamt = 0;

for (int i = 0; i < programm.Length; i++)
{
    int ziel = farben.IndexOf(programm[i]);
    int weg = ziel - position;

    if (weg <= 0)
    {
        weg = weg + 6;
    }

    gesamt = gesamt + weg;
    position = ziel;
}

Console.WriteLine("ANTWORT: " + gesamt);
Console.ReadKey();
