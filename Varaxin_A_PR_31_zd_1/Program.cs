using System;
using System.IO;

namespace Varaxin_A_PR_31_zd_1
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] k_n = Console.ReadLine().Split(' ');

            int k = Convert.ToInt32(k_n[0]);
            int n = Convert.ToInt32(k_n[1]);

            int ans = Convert.ToInt32(Math.Floor((decimal)(n / k)));

            Console.WriteLine(ans);
        }
    }
}
