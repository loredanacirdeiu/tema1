using System;

namespace CalculSalariu
{
    class Program
    {
        static void Main(string[] args)
        {
            string inputOre;
            string inputTarif;

            int oreLucrate;
            double tarifOra;
            double salariu;

            Console.Write("Introduceti numarul de ore lucrate: ");
            inputOre = Console.ReadLine();

            Console.Write("Introduceti tariful pe ora: ");
            inputTarif = Console.ReadLine();

            // Conversie string -> int
            bool oreValide = int.TryParse(inputOre, out oreLucrate);

            // Conversie string -> double
            bool tarifValid = double.TryParse(inputTarif, out tarifOra);

            if (oreValide && tarifValid)
            {
                salariu = oreLucrate * tarifOra;

                Console.WriteLine($"\nSalariul este: {salariu} lei");

                if (salariu > 3000)
                {
                    Console.WriteLine("Salariu mare");
                }
                else
                {
                    Console.WriteLine("Ati lucrat prea putine ore pentru a avea un salariu mare!");
                }
            }
            else
            {
                Console.WriteLine("Date introduse incorect!");
            }

            Console.ReadKey();
        }
    }
}