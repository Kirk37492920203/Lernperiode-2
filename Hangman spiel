
using System;

class Program
{
    static void Main()
    {
        string wort = "apfel";
        string geraten = "";
        int leben = 6;

        while (leben > 0)
        {
            bool gewonnen = true;

            foreach (char buchstabe in wort)
            {
                if (geraten.Contains(buchstabe))
                {
                    Console.Write(buchstabe + " ");
                }
                else
                {
                    Console.Write("_ ");
                    gewonnen = false;
                }
            }

            Console.WriteLine();

            if (gewonnen)
            {
                Console.WriteLine("Du hast gewonnen!");
                break;
            }

            Console.WriteLine("Leben: " + leben);
            Console.Write("Rate einen Buchstaben: ");
            string eingabe = Console.ReadLine().ToLower();

            geraten = geraten + eingabe;

            if (!wort.Contains(eingabe))
            {
                leben--;
                Console.WriteLine("Falsch!");
            }
        }

        if (leben == 0)
        {
            Console.WriteLine("Du hast verloren!");
            Console.WriteLine("Das Wort war: " + wort);
        }
    }
}
