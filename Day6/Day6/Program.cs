using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Day6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StreamReader sr = new StreamReader(@"..\..\PuzzleInput.txt");
            Map lighting = new Map();
            string line;
            char[] splitters = {'-', ','};
            int currentPoint = 0, previousConnection1 = 0, previousConnection2 = 0;
            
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
                    currentPoint = node.ID;
                    break;
                }
            }

            for (int i = 0; i < 20; i++)
            {
                currentPoint = FindNextPoint(lighting, currentPoint, ref previousConnection1, ref previousConnection2);
            }

            Console.WriteLine(currentPoint);
        }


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
    }
}
