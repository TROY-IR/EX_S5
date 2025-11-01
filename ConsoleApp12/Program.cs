using System;
using System.Linq;

namespace ConsoleApp12
{
    class Program
    {
        static void Main()
        {

            while (true)
            {
                bool b = true;

                Console.WriteLine("how many number?");
                string p = Console.ReadLine();

                while (b)
                {


                    if (p.All(char.IsDigit))
                    {
                        b = false;
                    }

                    if (!p.All(char.IsDigit))
                    {
                        Console.WriteLine("how many number?");
                        p = Console.ReadLine();
                    }
                }

                int pi = Convert.ToInt32(p);

                    int all = 0;
                    int all2 = 0;

                    for (int i = 0; i < pi; i++)
                    {

                    bool n = true;

                    Console.WriteLine($"levrage {i}:");
                    string pn = Console.ReadLine();

                    Console.WriteLine($"number {i}:");
                    string pn1 = Console.ReadLine();


                    while (n)
                    {

                        if (pn.All(char.IsDigit) && pn1.All(char.IsDigit))
                        {
                            n = false;
                        }

                        if (!pn.All(char.IsDigit))
                        {
                            Console.WriteLine($"levrage {i}:");
                            pn = Console.ReadLine();
                        }

                        if (!pn1.All(char.IsDigit))
                        {
                            Console.WriteLine($"number {i}:");
                            pn1 = Console.ReadLine();
                        }
                    }

                    int pni = Convert.ToInt32(pn);
                    int pn1i = Convert.ToInt32(pn1);

                    all += pni;
                        int all3 = pni * pn1i;

                        all2 += all3;


                    }

                    float Avrage = all2 / all;

                    Console.WriteLine(Avrage);
                
            }
        }
    }
}

