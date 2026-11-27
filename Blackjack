using System;

namespace Blackjack
{
    class Program
    {
        static Random random = new Random();

        static int KarteZiehen()
        {
            int karte = random.Next(1, 14);

            if (karte > 10)
            {
                karte = 10;
            }

            if (karte == 1)
            {
                karte = 11;
            }

            return karte;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("BLACKJACK");
            Console.WriteLine();

            int spieler = KarteZiehen() + KarteZiehen();
            int dealer = KarteZiehen();

            Console.WriteLine("Deine Punkte: " + spieler);
            Console.WriteLine("Dealer zeigt: " + dealer);
            Console.WriteLine();

            while (spieler < 21)
            {
                Console.Write("Noch eine Karte? (j/n): ");
                string antwort = Console.ReadLine();

                if (antwort == "j")
                {
                    int karte = KarteZiehen();

                    if (karte == 11 && spieler + karte > 21)
                    {
                        karte = 1;
                    }

                    spieler = spieler + karte;
                    Console.WriteLine("Du ziehst eine " + karte + ". Deine Punkte: " + spieler);
                }
                else
                {
                    break;
                }
            }

            if (spieler > 21)
            {
                Console.WriteLine("Über 21! Du hast verloren.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine();
            Console.WriteLine("Dealer ist dran.");

            while (dealer < 17)
            {
                int karte = KarteZiehen();

                if (karte == 11 && dealer + karte > 21)
                {
                    karte = 1;
                }

                dealer = dealer + karte;
                Console.WriteLine("Dealer zieht eine " + karte + ". Dealer Punkte: " + dealer);
            }

            Console.WriteLine();
            Console.WriteLine("Deine Punkte: " + spieler);
            Console.WriteLine("Dealer Punkte: " + dealer);

            if (dealer > 21)
            {
                Console.WriteLine("Dealer hat über 21! Du hast gewonnen!");
            }
            else if (spieler > dealer)
            {
                Console.WriteLine("Du hast gewonnen!");
            }
            else if (spieler < dealer)
            {
                Console.WriteLine("Du hast verloren.");
            }
            else
            {
                Console.WriteLine("Unentschieden");
            }

            Console.ReadKey();
        }
    }
}
