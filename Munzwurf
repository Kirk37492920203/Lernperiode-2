using System;

namespace Muenzwurf
{
    class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();

            Console.WriteLine("MÜNZWURF STATISTIK");
            Console.WriteLine();

            Console.Write("Wie oft soll die Münze geworfen werden? ");
            int anzahl = Convert.ToInt32(Console.ReadLine());

            int kopf = 0;
            int zahl = 0;

            for (int i = 1; i <= anzahl; i++)
            {
                int wurf = random.Next(0, 2);

                if (wurf == 0)
                {
                    kopf++;
                    Console.WriteLine("Wurf " + i + ": Kopf");
                }
                else
                {
                    zahl++;
                    Console.WriteLine("Wurf " + i + ": Zahl");
                }
            }

            double prozentKopf = (double)kopf / anzahl * 100;
            double prozentZahl = (double)zahl / anzahl * 100;

            Console.WriteLine();
            Console.WriteLine("STATISTIK");
            Console.WriteLine("Würfe total: " + anzahl);
            Console.WriteLine("Kopf: " + kopf + " (" + Math.Round(prozentKopf, 1) + "%)");
            Console.WriteLine("Zahl: " + zahl + " (" + Math.Round(prozentZahl, 1) + "%)");

            if (kopf > zahl)
            {
                Console.WriteLine("Kopf kam öfter.");
            }
            else if (zahl > kopf)
            {
                Console.WriteLine("Zahl kam öfter.");
            }
            else
            {
                Console.WriteLine("Beide kamen gleich oft.");
            }

            Console.ReadKey();
        }
    }
}
