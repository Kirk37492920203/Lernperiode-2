using System;

namespace BombeEntschaerfen
{
    class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();

            Console.WriteLine("BOMBE ENTSCHÄRFEN");
            Console.WriteLine("Du musst die Bombe in 2 Schritten entschärfen!");
            Console.WriteLine();

            // ---------- SCHRITT 1: Code erraten ----------
            int code = random.Next(1, 51);   // Zahl von 1 bis 50
            int versuche = 6;                // Anzahl Versuche = "Zeit"
            bool codeRichtig = false;

            Console.WriteLine("SCHRITT 1: Errate den Code (1-50).");

            while (versuche > 0)
            {
                Console.WriteLine("Timer: " + versuche + " Sekunden übrig");
                Console.Write("Dein Tipp: ");
                int tipp = Convert.ToInt32(Console.ReadLine());

                if (tipp == code)
                {
                    Console.WriteLine("Richtiger Code!");
                    codeRichtig = true;
                    break;
                }
                else if (tipp < code)
                {
                    Console.WriteLine("Der Code ist HÖHER.");
                }
                else
                {
                    Console.WriteLine("Der Code ist TIEFER.");
                }

                versuche--;
                Console.WriteLine();
            }

            if (codeRichtig == false)
            {
                Console.WriteLine("BOOM! Die Zeit ist abgelaufen. Der Code war " + code + ".");
                Console.ReadKey();
                return;
            }

            // ---------- SCHRITT 2: Richtigen Draht schneiden ----------
            Console.WriteLine();
            Console.WriteLine("SCHRITT 2: Schneide den richtigen Draht!");

            string[] draehte = { "Rot", "Blau", "Grün", "Gelb" };
            int richtigerDraht = random.Next(0, draehte.Length);

            // Alle Drähte anzeigen
            for (int i = 0; i < draehte.Length; i++)
            {
                Console.WriteLine((i + 1) + ") " + draehte[i]);
            }

            // Kleiner Tipp für den Spieler
            if (richtigerDraht < 2)
            {
                Console.WriteLine("Tipp: Der richtige Draht ist bei 1 oder 2.");
            }
            else
            {
                Console.WriteLine("Tipp: Der richtige Draht ist bei 3 oder 4.");
            }

            Console.Write("Welchen Draht schneidest du? (1-4): ");
            int wahl = Convert.ToInt32(Console.ReadLine()) - 1;

            if (wahl == richtigerDraht)
            {
                Console.WriteLine("Du hast den " + draehte[wahl] + "en Draht geschnitten...");
                Console.WriteLine("GESCHAFFT! Die Bombe ist entschärft!");
            }
            else
            {
                Console.WriteLine("BOOM! Falscher Draht! Richtig wäre " + draehte[richtigerDraht] + " gewesen.");
            }

            Console.ReadKey();
        }
    }
}
