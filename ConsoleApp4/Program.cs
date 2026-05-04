using StrandCica;
using System.Security.Cryptography.X509Certificates;

namespace StrandC
{
    public class furdo
    {
        public String nev { get; set; }

        public int ar { get; set; }

        public String cim { get; set; }

        public int vizhofok { get; private set; }

        public furdo(String sor)
        {
            string[] adatok = sor.Split(';');
            nev = adatok[0];
            cim = adatok[1];
            ar = int.Parse(adatok[2]);
            vizhofok = int.Parse(adatok[3]);
        }

        public String IRSZ()
        {
            return cim.Split(' ')[0];
        }


        public String telepules()
        {
            return cim.Split(' ')[1].Split(",")[0];
        }
    }



    internal class Program
    {
        static void Main(string[] args)
        {
            List<furdo> list = new List<furdo>();
            string[] sorok = File.ReadAllLines("C:\\Users\\szabob\\source\\repos\\StrandC\\strandadatok.txt").Skip(1).ToArray();
            foreach (string s in sorok)
            {
                list.Add(new furdo(s));

            }
            Console.WriteLine("7. feladat");
            Console.WriteLine($"furdok szama: {list.Count}");

            int osszeg = 0;
            foreach (var item in list)
            {
                osszeg += item.ar;
            }
            double atlag = (double)osszeg / list.Count;
            Console.WriteLine($"8.feladat \r\n A furdobelepok atlagos ara: {atlag:F1}\r\n");

            furdo min = list[0];
            foreach (var item in list)
            {
                if (item.vizhofok < min.vizhofok)
                {
                    min = item;
                }
            }
            Console.WriteLine($"9.feladat \r\n A legkisebb vizhofoku viz a(z): {min.nev} nevu furdobe van. \r\n");
            Console.WriteLine($"A leghidegebb víz a(z) {min.nev}nevű fürdőben van. \r\n");

            Console.WriteLine($"10. feladat\r\nkerem, adja meg a furdő nevet!");
            string nev = Console.ReadLine();
            furdo valasz = null;
            foreach (var item in list)
            {
                if (item.nev == nev)

                    valasz = item;

            }
            if (valasz != null)
                Console.WriteLine($"A {valasz.telepules()} településen van, "+ $"az irányítószáma: " +
                $"{valasz.IRSZ()}\r\n");
            else Console.WriteLine("Nincs ilyen nevu fürdő!");
        }

    }
}