using System;
using System.Diagnostics;
using System.Threading;

namespace Reaktionstester
{
    class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            Stopwatch stoppuhr = new Stopwatch();

            int runden = 3;
            long total = 0;
            int gueltigeRunden = 0;

            Console.WriteLine("REAKTIONSTESTER");
            Console.WriteLine("Drücke Enter, sobald JETZT erscheint.");
            Console.WriteLine("Drücke Enter, um zu starten.");
            Console.ReadLine();

            for (int i = 1; i <= runden; i++)
            {
                Console.WriteLine();
                Console.WriteLine("Runde " + i + ": Warte...");

                int wartezeit = random.Next(2000, 5001);
                Thread.Sleep(wartezeit);

                bool zuFrueh = false;

                while (Console.KeyAvailable)
                {
                    Console.ReadKey(true);
                    zuFrueh = true;
                }

                if (zuFrueh)
                {
                    Console.WriteLine("Zu früh gedrückt! Diese Runde zählt nicht.");
                    continue;
                }

                Console.WriteLine("JETZT!");
                stoppuhr.Restart();
                Console.ReadLine();
                stoppuhr.Stop();

                long zeit = stoppuhr.ElapsedMilliseconds;
                total = total + zeit;
                gueltigeRunden++;

                Console.WriteLine("Deine Reaktionszeit: " + zeit + " ms");
            }

            Console.WriteLine();
            Console.WriteLine("ERGEBNIS");

            if (gueltigeRunden > 0)
            {
                long durchschnitt = total / gueltigeRunden;
                Console.WriteLine("Durchschnitt: " + durchschnitt + " ms");

                if (durchschnitt < 250)
                {
                    Console.WriteLine("Sehr schnell!");
                }
                else if (durchschnitt < 400)
                {
                    Console.WriteLine("Gut!");
                }
                else
                {
                    Console.WriteLine("Da geht noch mehr.");
                }
            }
            else
            {
                Console.WriteLine("Keine gültige Runde.");
            }

            Console.ReadKey();
        }
    }
}
