using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Day6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //light 1 Coordinates: 47, 30
            //light 2 Coordinates: 29, 59
            //light 3 Coordinates: 56, 35

            StreamReader sr = new StreamReader(@"..\..\PuzzleInput.txt");
            Map lighting = new Map();
            string line;
            char[] splitters = {'-', ','};
            int currentPoint = 0, cornerCount = 0, previous1 = 0, previous2 = 0 ;
            int[,] grid = new int[41, 41];
            int[] cornerIDs = new int[4];

            while ((line = sr.ReadLine()) != null)
            {
                string[] seperated = line.Split(splitters);
                int[] numbers = new int[seperated.Length];
                int first = int.Parse(seperated[0]);

                if (lighting.GetNodeByID(first) == null)
                    lighting.AddNode(first);

                for (int i = 1; i < seperated.Length; i++)
                {
                    numbers[i] = int.Parse(seperated[i]);

                    if (lighting.GetNodeByID(numbers[i]) == null)
                        lighting.AddNode(numbers[i]);

                    lighting.MakeConnection(first, numbers[i]);
                }
            }

            foreach (Node node in lighting.GetAllNodes())
            {
                
                if (node.GetConnections().Count == 2)
                {
                    cornerIDs[cornerCount] = node.ID;
                    cornerCount++;
                }
            }

            grid[0, 40] = FindAdjCorner(lighting, cornerIDs[0], ref previous1, ref grid, 1);
            grid[40, 40] = FindAdjCorner(lighting, grid[0, 40], ref previous1, ref grid, 2);
            grid[40, 0] = FindAdjCorner(lighting, grid[40, 40], ref previous1, ref grid, 3);
            grid[0, 0] = FindAdjCorner(lighting, grid[40, 0], ref previous1, ref grid, 4);

            FillGrid(lighting, ref grid);
            //PrintGrid(grid);

            Console.Write("2026 is located at: ");
            FindPointOnGrid(grid, 2026);
            Console.Write("1 is located at: ");
            FindPointOnGrid(grid, 1);
            Console.Write("2 is located at: ");
            FindPointOnGrid(grid, 2);
            Console.Write("3 is located at: ");
            FindPointOnGrid(grid, 3);
            //currentPoint = FindAdjCorner(lighting, cornerIDs[0], ref previous1);

            //Console.WriteLine(currentPoint);

            //currentPoint = cornerIDs[0];
            //currentPoint = Part1(lighting, currentPoint, currentPoint, currentPoint);
            //Console.WriteLine(currentPoint);
        }

        static int Part1(Map lighting, int nodeID, int previous1, int previous2)
        {
            for (int i = 0; i < 20; i++)
            {
                nodeID = FindNextPoint(lighting, nodeID,ref previous1,ref previous2);
            }
            return nodeID;
        }

        //part 1
        static int FindNextPoint(Map lighting, int nodeID, ref int previous1, ref int previous2)
        {
            int next1 = 0, next2 = 0;
            int x = 0;
            foreach (int connection in lighting.GetNodeByID(nodeID).GetConnections())
            {
                if (connection != previous1 && connection != previous2)
                {
                    if (x == 0)
                    {
                        next1 = connection;
                        x++;
                    }
                    else
                    { 
                        next2 = connection;
                    }
                }
            }
            previous1 = next1;
            previous2 = next2;

            foreach (int connection in lighting.GetNodeByID(next1).GetConnections())
            {
                if (lighting.GetNodeByID(next2).GetConnections().Contains(connection) && connection != nodeID)
                {
                    return connection;
                }
            }

            return 0;
        }

        static int FindAdjCorner(Map lighting, int nodeID, ref int previous, ref int[,] grid, int count)
        {
            int next = nodeID;
            for (int i = 0; i < 40; i++)
            {
                foreach (int connection in lighting.GetNodeByID(next).GetConnections())
                {
                    if (connection != previous && lighting.GetNodeByID(connection).GetConnections().Count < 4)
                    {
                        previous = next;
                        next = connection;
                        if (count == 1)
                        {
                            grid[0, i + 1] = connection;
                        }
                        else if (count == 2)
                        {
                            grid[i + 1, 40] = connection;
                        }
                        else if (count == 3)
                        {
                            grid[40, 40 - i-1] = connection;
                        }
                        else if (count == 4)
                        {
                            grid[40 - i-1, 0] = connection;
                        }
                        if (i == 39)
                            return next;
                        break;
                    }
                }
            }
            return next;
        }

        static void FillGrid(Map lighting, ref int[,] grid)
        {
            int nodeID = grid[1, 0];
            for (int i = 1; i < grid.GetLength(0)-1; i++)
            {
                for (int j = 1; j < grid.GetLength(1)-1; j++)
                {
                    foreach (int connection in lighting.GetNodeByID(nodeID).GetConnections())
                    {
                        if (lighting.GetNodeByID(grid[i-1, j]).GetConnections().Contains(connection) && connection != grid[i-1, j-1])
                        {
                            grid[i, j] = connection;
                            nodeID = connection;
                            break;
                        }
                    }
                }
                nodeID = grid[i+1, 0];
            }
        }
        
        static void PrintGrid(int[,] grid)
        {
            for (int i = 0; i < grid.GetLength(0); i++)
            {
                for (int j = 0; j < grid.GetLength(0); j++)
                {
                    Console.Write(grid[i, j] + "|");
                }
                Console.WriteLine();
            }
        }

        static void FindPointOnGrid(int[,] grid, int target)
        {
            for (int i = 0; i < grid.GetLength(0); i++)
            {
                for (int j = 0; j < grid.GetLength(1); j++)
                {
                    if (grid[i, j] == target)
                        Console.WriteLine(i + ", " + j);
                }
            }
        }

    }
}
