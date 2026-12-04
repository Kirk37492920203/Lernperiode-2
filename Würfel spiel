using System;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Random rnd = new Random();
        int spielerPunkte = 0;
        int computerPunkte = 0;

        Console.WriteLine("=== WÜRFELSPIEL ===");

        while (true)
        {
            Console.WriteLine();
            Console.Write("Enter = würfeln, q = beenden: ");
            string eingabe = Console.ReadLine();

            if (eingabe != null && eingabe.ToLower() == "q")
                break;

            int spieler = rnd.Next(1, 7);   // Zahl von 1 bis 6
            int computer = rnd.Next(1, 7);

            Console.WriteLine("Du würfelst:      " + spieler);
            Console.WriteLine("Computer würfelt: " + computer);

            if (spieler > computer)
            {
                Console.WriteLine("Du gewinnst die Runde!");
                spielerPunkte++;
            }
            else if (computer > spieler)
            {
                Console.WriteLine("Der Computer gewinnt die Runde!");
                computerPunkte++;
            }
            else
            {
                Console.WriteLine("Unentschieden!");
            }

            Console.WriteLine("Punkte -> Du: " + spielerPunkte + " | Computer: " + computerPunkte);
        }

        Console.WriteLine();
        Console.WriteLine("Endstand -> Du: " + spielerPunkte + " | Computer: " + computerPunkte);
        Console.WriteLine("Danke fürs Spielen!");
        Console.ReadKey();
    }
}
