using System;

namespace uzd4
{
    class Program
    {
        static void Main(string[] agrs)
        {
            int i = 0;
            double skaits = 0;
            int lielSkaitlis = 0;
            double summa = 0;
            int pozSkait = 0;
            int negSkait = 0;
            double vidAritm = 0;
            while (i != 1)
            {
                skaits += 1;
                Console.WriteLine("Ievadi " + skaits + ". veselu skaitli");
                int skaitlis = Convert.ToInt32(Console.ReadLine());
                if ((skaits == 1) && (skaitlis == 0))
                {
                        Console.WriteLine("Nav ievadīts neviens skaitlis");
                        i++;      
                }
                else if ((skaits == 1) && (skaitlis != 0))
                {
                    lielSkaitlis += skaitlis;
                    summa += skaitlis;
                    if (skaitlis > 0)
                    {
                        pozSkait++;
                    }
                    else if (skaitlis < 0)
                    {
                        negSkait++;
                    }
                }
                else if (skaits > 1)
                {
                    if (skaitlis == 0)
                    {
                        skaits -= 1;
                        vidAritm += Math.Round((summa / skaits), 2);

                        Console.WriteLine("Skaits: " + skaits);
                        Console.WriteLine("Summa: " + summa);
                        Console.WriteLine("Vidējais aritmētiskais: " + vidAritm);
                        Console.WriteLine("Pozitīvi: " + pozSkait);
                        Console.WriteLine("Negatīvi: " + negSkait);
                        Console.WriteLine("Lielākais: " + lielSkaitlis);
                        i++;
                    }
                    if ((skaitlis == lielSkaitlis) || (skaitlis < lielSkaitlis))
                    {
                        summa += skaitlis;
                        if (skaitlis > 0)
                        {
                            pozSkait++;
                        }
                        else if (skaitlis < 0)
                        {
                            negSkait++;
                        }
                    }
                    if (skaitlis > lielSkaitlis)
                    {
                        lielSkaitlis -= lielSkaitlis;
                        lielSkaitlis += skaitlis;
                        summa += skaitlis;
                        if (skaitlis > 0)
                        {
                            pozSkait++;
                        }
                        else if (skaitlis < 0)
                        {
                            negSkait++;
                        }

                    }
                }
            }
        }
    }
}