using System.Security.Cryptography.X509Certificates;

namespace StrandCica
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
            string[] sorok = File.ReadAllLines("C:\\Users\\szabob\\source\\repos\\StrandC\\strandadatok.txt");
            foreach (string s in sorok)
            {
                list.Add(new furdo(s));
            }
        }
    }
}