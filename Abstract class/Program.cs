
using System;

namespace Abstract_class
{
    internal class Program
    {
        abstract class Fiqur
        {
            public string Ad;

            public Fiqur(string ad)
            {
                Ad = ad;
            }

            public abstract double Sahe();

            public void MelumatVer()
            {
                Console.WriteLine($"{Ad} sahesi: {Sahe()}");
            }
        }

        class Duzbucaqli : Fiqur
        {
            int en, uzunluq;

            public Duzbucaqli(int en, int uzunluq)
                : base("Düzbucaqlı")
            {
                this.en = en;
                this.uzunluq = uzunluq;
            }

            public override double Sahe()
            {
                return en * uzunluq;
            }
        }

        static void Main(string[] args)
        {
            Duzbucaqli f = new Duzbucaqli(5, 10);

            f.MelumatVer();
        }
    }
}
