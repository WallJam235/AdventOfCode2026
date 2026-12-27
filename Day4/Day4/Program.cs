using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Day4
{
    internal class Program
    {
        static void Main()
        {
            StreamReader sr = new StreamReader(@"..\..\PuzzleInput.txt");
            string[] list = new string[4022];
            int total = 0;

            for (int i = 0; i < list.Length; i++)
            {
                list[i] = sr.ReadLine();
            }

            foreach (string line in list )
            {
                if (line.Length == 1 || (line.Length == 2 && line.Contains('?')))
                {
                    total++;
                    continue;
                }

                for (int i = 1; i < line.Length; i++)
                {
                    if (SmallestInstruction(line, i))
                    {
                        total += i;
                        break;
                    }
                    if (i == line.Length-1)
                        total += i+1;
                }
            }

            Console.WriteLine(total);

            bool SmallestInstruction(string line, int length)
            {
                for (int i = 0;i < length;i++)
                {
                    char? letter = null;
                    for (int j = i;  j < line.Length; j += length)
                    {
                        if (line[j] == '?')
                            continue;
                        else if (letter == null)
                            letter = line[j];
                        else if (letter != line[j])
                            return false;
                    }
                }

                return true;
            }
        }
    }
}
