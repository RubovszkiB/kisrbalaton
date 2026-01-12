using System;
using System.Collections.Generic;
using System.IO;

namespace ConsoleApp12
{
    public class Program
    {
        static int Akategoria;
        static int Bkategoria;
        static int Ckategoria;

        static List<Epitmeny> epitmenyek = new List<Epitmeny>();

        static public void Main(string[] args)
        {
            Feladat1();
            Feladat2();
            Feladat3();
            Feladat5();
        }

        public static void Feladat1()
        {
            using  (StreamReader sr = new StreamReader("epitmenyek.txt"))
            {
                string[] elsoSor = sr.ReadLine().Split(' ');
                Akategoria = int.Parse(elsoSor[0]);
                Bkategoria = int.Parse(elsoSor[1]);
                Ckategoria = int.Parse(elsoSor[2]);

                while (!sr.EndOfStream)
                {
                    string[] adat = sr.ReadLine().Split(' ');
                    int adoszam = int.Parse(adat[0]);
                    string utca = adat[1];
                    string hazszam = adat[2];
                    char sav = char.Parse(adat[3]);
                    int alapterulet = int.Parse(adat[4]);
                    Epitmeny epitmeny = new Epitmeny(adoszam, utca, hazszam, sav, alapterulet);
                    epitmenyek.Add(epitmeny);
                }
            }
        }

        private static void Feladat2()
        {
            Console.WriteLine("2. feladat");
            Console.WriteLine($"A telkek szama: {epitmenyek.Count}");
        }
        private static void Feladat5()
        {
            int dbA = 0, dbB = 0, dbC = 0;
            int adoA = 0, adoB = 0, adoC = 0;

            foreach (var e in epitmenyek)
            {
                int fizetendo = ado(e.Sav, e.Alapterulet);

                if (e.Sav == 'A')
                {
                    dbA++;
                    adoA += fizetendo;
                }
                else if (e.Sav == 'B')
                {
                    dbB++;
                    adoB += fizetendo;
                }
                else if (e.Sav == 'C')
                {
                    dbC++;
                    adoC += fizetendo;
                }
            }

            Console.WriteLine("5. feladat");
            Console.WriteLine($"A sáv: {dbA} építmény, fizetendő adó: {adoA} Ft");
            Console.WriteLine($"B sáv: {dbB} építmény, fizetendő adó: {adoB} Ft");
            Console.WriteLine($"C sáv: {dbC} építmény, fizetendő adó: {adoC} Ft");
        }

        private static void Feladat3()
        {
            Console.Write("3. feladat\nAdoszam: ");
            int keresettAdoszam = int.Parse(Console.ReadLine());

            bool talalat = false;

            foreach (var e in epitmenyek)
            {
                if (e.Adoszam == keresettAdoszam)
                {
                    Console.WriteLine($"{e.Utca} {e.Hazszam}");
                    talalat = true;
                }
            }

            

            if (!talalat)
            {
                Console.WriteLine("Nem szerepel az adatallomanyban.");
            }
        }

        public static int ado(char sav, int alapterulet)
        {
            int ar = 0;

            if (sav == 'A') ar = Akategoria;
            else if (sav == 'B') ar = Bkategoria;
            else if (sav == 'C') ar = Ckategoria;

            int fizetendo = alapterulet * ar;

            if (fizetendo < 10000)
                return 0;
            else
                return fizetendo;
        }
    }
}
