using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    public class furdok

        public string nev { get; set; }

    public string cim { get; set; }

    public int ar { get; set; }

    public int vizhofok { get, privat set; }
    }
    public Furdo(String sor) {

        string[] adatok = sor.Split(";");
        Nev = adatok[0];
        Cim = adatok[1];
        Ár = int.Parse(adatok[2]);
        Vizhőfok = int.Parse(adatok[3]);


    public String IRSZ() {
        return Cim.Split(" ")[0];
    }

    }
}