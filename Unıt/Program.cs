using System;

namespace HesapMakinesiUygulamasi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            HesapMakinesi hm = new HesapMakinesi();

            Console.WriteLine("4 + 3 = " + hm.Topla(4, 3));
            Console.WriteLine("4 - 3 = " + hm.Cikar(4, 3));
            Console.WriteLine("4 * 3 = " + hm.Carp(4, 3));
            Console.WriteLine("10 / 2 = " + hm.Bol(10, 2));

            
            Console.ReadLine();
        }
    }
}
