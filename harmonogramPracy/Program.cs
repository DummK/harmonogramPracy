using System.Collections.Generic;
using System.Numerics;

namespace harmonogramPracy
{
    internal class Program
    {
        static List<int> CzynnikiPierwsze(int liczba)
        {
            int k = 2;
            List<int> temp = new List<int>();

            while(liczba != 1)
            {
                if(liczba % k == 0)
                {
                    liczba /= k;
                    temp.Add(k);
                }
                else
                {
                    k++;
                    if (k % 2 == 0)
                    {
                        k++;
                    }
                }
            }
            return temp;
        }
         
        static int nwd(int a, int b, int c)
        {
            List<int> listAB = CzynnikiPierwsze(a).Intersect(CzynnikiPierwsze(b)).ToList();
            List<int> listABC = listAB.Intersect(CzynnikiPierwsze(c)).ToList();

            int result = 0;
            for (int i = 0; i < listABC.Count; i++)
            {
                if (i == 0)
                {
                    result = listABC[i];
                }
                else
                {
                    result *= listABC[i];
                }
                
            }

            if(result == 0){ return 1; }
            else{ return result; }
        }

        static int nww(int a, int b, int c)
        {
            List<int> listA = CzynnikiPierwsze(a);
            List<int> listB = CzynnikiPierwsze(b);
            List<int> listC = CzynnikiPierwsze(c);

            IGrouping<int, int> grupowanieCzynnikowA = listA
                .GroupBy(x => x)
                .OrderByDescending(g => g.Count())
                .ThenByDescending(g => g.Key)
                .First();

            int biggestA = grupowanieCzynnikowA.Key;
            int powerA = grupowanieCzynnikowA.Count();
            int resultA = Convert.ToInt32(Math.Pow(biggestA, powerA));

            IGrouping<int, int> grupowanieCzynnikowB = listB
                .GroupBy(x => x)
                .OrderByDescending(g => g.Count())
                .ThenByDescending(g => g.Key)
                .First();

            int biggestB = grupowanieCzynnikowB.Key;
            int powerB = grupowanieCzynnikowB.Count();
            int resultB = Convert.ToInt32(Math.Pow(biggestB, powerB));

            IGrouping<int, int> grupowanieCzynnikowC = listC
                .GroupBy(x => x)
                .OrderByDescending(g => g.Count())
                .ThenByDescending(g => g.Key)
                .First();

            int biggestC = grupowanieCzynnikowC.Key;
            int powerC = grupowanieCzynnikowC.Count();
            int resultC = Convert.ToInt32(Math.Pow(biggestC, powerC));

            return resultA * resultB * resultC;
        }
        


        static void Main(string[] args)
        {
            int godzinX = Convert.ToInt32(Console.ReadLine());
            int godzinY = Convert.ToInt32(Console.ReadLine());
            int godzinZ = Convert.ToInt32(Console.ReadLine());

            
        }
    }
}
