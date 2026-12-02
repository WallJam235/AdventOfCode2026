using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Day1
{
    internal class Program
    {
        static void Main()
        {
            List<int> list = new List<int>();
            StreamReader sr = new StreamReader(@"..\..\PuzzleInput.txt");
            int[] triedNums = new int[1000];
            int[] top3 = new int[3];
            int[] bot3 = new int[3];
            string line;
            int highest = 0;
            int lowest = 0;

            while ((line = sr.ReadLine()) != null)
            {
                triedNums[int.Parse(line)]++;
            }

            for (int i=0;i<3;i++)
            {
                highest = 0;
                lowest = 100;
                for (int j=0;j<triedNums.Length;j++)
                {
                    if (highest < triedNums[j])
                    {
                        highest = triedNums[j];
                        top3[i] = j;
                    }

                    if (lowest > triedNums[j] && triedNums[j] > 0)
                    {
                        lowest = triedNums[j];
                        bot3[i] = j;
                    }
                }
                triedNums[top3[i]] = 0;
                triedNums[bot3[i]] = 3;
            }

            Console.WriteLine("{0}, {1}, {2}", top3[0], top3[1], top3[2]);

            Console.WriteLine("Highest* is: {0}", (top3[0] * top3[1] * top3[2]));

            Console.WriteLine("{0}, {1}, {2}", bot3[0], bot3[1], bot3[2]);

            Console.WriteLine("Lowest* is: {0}", (bot3[0] * bot3[1] * bot3[2]));
        }
    }
}
