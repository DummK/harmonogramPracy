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

            int biggestA = 0, biggestB = 0, biggestC = 0;
            for (int i = 0; i < listA.Count - 1; i++)
            {
                
            }
        }
        
        static void Main(string[] args)
        {
            //int godzinX = Convert.ToInt32(Console.ReadLine());
            //int godzinY = Convert.ToInt32(Console.ReadLine());
            //int godzinZ = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine(nwd(120, 420, 150));
        }
    }
}
