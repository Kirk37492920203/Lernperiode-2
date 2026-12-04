Random rnd = new Random();

int leben = 30;
int maxLeben = 30;
int angriff = 5;
int gold = 0;
int traenke = 2;
int level = 1;
int xp = 0;
int raum = 0;

Console.WriteLine("=== DUNGEON ===");

while (leben > 0)
{
    Console.WriteLine();
    Console.WriteLine("--- Raum " + raum + " ---");
    Console.WriteLine("Leben: " + leben + "/" + maxLeben + "  Gold: " + gold + "  Tränke: " + traenke + "  Level: " + level);
    Console.WriteLine("1 = Weitergehen   2 = Trank trinken   3 = Beenden");
    string wahl = Console.ReadLine();

    if (wahl == "3")
    {
        break;
    }

    if (wahl == "2")
    {
        if (traenke > 0)
        {
            traenke = traenke - 1;
            leben = leben + 15;
            if (leben > maxLeben)
            {
                leben = maxLeben;
            }
            Console.WriteLine("Du trinkst einen Trank. Leben: " + leben);
        }
        else
        {
            Console.WriteLine("Du hast keine Tränke!");
        }
    }

    if (wahl == "1")
    {
        raum = raum + 1;
        int ereignis = rnd.Next(1, 6);

        if (ereignis == 1 || ereignis == 2)
        {
            string gegnerName = "Goblin";
            int gegnerLeben = 12;
            int gegnerAngriff = 5;

            int welcherGegner = rnd.Next(1, 4);
            if (welcherGegner == 1)
            {
                gegnerName = "Ratte";
                gegnerLeben = 8;
                gegnerAngriff = 3;
            }
            if (welcherGegner == 3)
            {
                gegnerName = "Skelett";
                gegnerLeben = 18;
                gegnerAngriff = 6;
            }

            Console.WriteLine("Ein " + gegnerName + " greift an!");

            while (gegnerLeben > 0 && leben > 0)
            {
                Console.WriteLine("Du: " + leben + " Leben   " + gegnerName + ": " + gegnerLeben + " Leben");
                Console.WriteLine("Drücke Enter zum Angreifen");
                Console.ReadLine();

                int meinSchaden = rnd.Next(angriff - 2, angriff + 3);
                gegnerLeben = gegnerLeben - meinSchaden;
                Console.WriteLine("Du machst " + meinSchaden + " Schaden.");

                if (gegnerLeben > 0)
                {
                    int gegnerSchaden = rnd.Next(1, gegnerAngriff + 1);
                    leben = leben - gegnerSchaden;
                    Console.WriteLine(gegnerName + " macht " + gegnerSchaden + " Schaden.");
                }
            }

            if (leben > 0)
            {
                int beute = rnd.Next(3, 11);
                gold = gold + beute;
                xp = xp + 10;
                Console.WriteLine("Gewonnen! +" + beute + " Gold, +10 XP");

                if (xp >= level * 20)
                {
                    xp = 0;
                    level = level + 1;
                    maxLeben = maxLeben + 10;
                    leben = maxLeben;
                    angriff = angriff + 2;
                    Console.WriteLine("*** LEVEL UP! Du bist jetzt Level " + level + " ***");
                }
            }
        }
        else if (ereignis == 3)
        {
            int truhenGold = rnd.Next(5, 21);
            gold = gold + truhenGold;
            traenke = traenke + 1;
            Console.WriteLine("Eine Truhe! +" + truhenGold + " Gold und ein Heiltrank!");
        }
        else if (ereignis == 4)
        {
            int fallenSchaden = rnd.Next(3, 8);
            leben = leben - fallenSchaden;
            Console.WriteLine("Eine Falle! Du verlierst " + fallenSchaden + " Leben.");
        }
        else
        {
            Console.WriteLine("Der Raum ist leer.");
        }
    }
}

Console.WriteLine();
Console.WriteLine("SPIEL VORBEI! Räume: " + raum + "  Gold: " + gold + "  Level: " + level);
Console.ReadKey();