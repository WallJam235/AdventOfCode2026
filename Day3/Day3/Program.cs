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

            for (int y = 0; y < grid.GetLength(0); y++)
            {
                for (int x = 0; x < grid.GetLength(0); x++)
                {
                    grid[y, x] = (char)sr.Read();
                }
                sr.Read();
                sr.Read();
            }
            
            for (int y = 0; y < grid.GetLength(0); y++)
            {
                for (int x = 0; x < grid.GetLength(0); x++)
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
            for (int i = 1; i < (grid.GetLength(0) - Math.Max(x, y)); i++)
            {
                for (int j = 0; j <= (Math.Min(x,(grid.GetLength(0)-y-i-1))); j++)
                {
                    if (grid[y + j, x + i] == '#')
                    {
                        if (SquareCheck(grid, y, x, i, j) && (SquareCheck(grid, y + j, x + i, i, j)))
                        {
                            Console.WriteLine("{0}, {1}, {2}, {3}", y, x, i, j);
                            ++total;
                        }
                    }
                }
            }
        }

        bool SquareCheck(char[,] grid, int y, int x, int i, int j)
        {
            //if (i >= j)
            //{
                //if (y+i > grid.GetLength(0)-1 || x-j < 0)
                //    return false;
                if (grid[y + i, x - j] == '#')
                    return true;
            //}
            //else
            //{
            //    if (x-i < 0 || y+j >= grid.GetLength(0))
            //        return false;
            //    if (grid[y + j, x - i] == '#')
            //        return true;
            //}

            return false;
        }
    }
}
