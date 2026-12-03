using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Runtime.Remoting.Messaging;

namespace Day3
{
    internal class Program
    {
        static void Main()
        {
            Program obj = new Program();
            char[,] grid = new char[141, 141];
            StreamReader sr = new StreamReader(@"..\..\PuzzleInput.txt");
            int total = 0;

            for (int y = 0; y < 141; y++)
            {
                for (int x = 0; x < 141; x++)
                {
                    grid[y, x] = (char)sr.Read();
                }
                sr.Read();
                sr.Read();
            }
            
            for (int y = 0; y < 141; y++)
            {
                for (int x = 0; x < 141; x++)
                {
                    if (grid[y, x] == '#')
                    {
                        obj.SquareCheck(grid, y, x, ref total);
                    }
                }
            }

            Console.WriteLine("Total = {0}", total);
        }

        public void SquareCheck(char[,] grid, int y, int x, ref int total)
        {
            if (x < 141)
            {

                for (int i = 1; i < (x>=y? 141-x : 141-y); i++)
                {
                    if (grid[y, x + i] == '#')
                    {
                        if (SquareCheck(grid, y, x, i) && (SquareCheck(grid, y, x + i, i)))
                            ++total;
                    }
                }
            }
        }

        bool SquareCheck(char[,] grid, int y, int x, int i)
        {
                if (grid[y + i, x] == '#')
                    return true;

            return false;
        }
    }
}
