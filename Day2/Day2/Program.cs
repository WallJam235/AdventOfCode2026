using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Day2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //order = r,o,y,g,b,v
            //nums  = 1,2,3,4,5,6 


            StreamReader wayPoints = new StreamReader(@"..\..\PuzzleInput.txt");
            int currentPoint = 0;
            char[] path = { 'r', 'o', 'y', 'g', 'b', 'v' };
            char[] optimalPath = { 'r', 'v', 'b', 'g', 'y', 'o' };
            List<int> fullPathInt = new List<int>();
            int totalDist = 0;
            char nextPoint;

            Program obj = new Program();
            
            while (wayPoints.Peek() >= 0)
            {
                nextPoint = (char)wayPoints.Read();
                if (nextPoint == 'r')
                    fullPathInt.Add(0);
                else if (nextPoint == 'o')
                    fullPathInt.Add(5);
                else if (nextPoint == 'y')
                    fullPathInt.Add(4);
                else if (nextPoint == 'g')
                    fullPathInt.Add(3);
                else if (nextPoint == 'b')
                    fullPathInt.Add(2);
                else if (nextPoint == 'v')
                    fullPathInt.Add(1);

            }

            obj.QuickSort(fullPathInt, 0, fullPathInt.Count()-1);
            

            foreach (int point in fullPathInt)
            {
                nextPoint = optimalPath[point];
                for (int i = 0; i < path.Length; i++)
                {
                    totalDist++;

                    if (path[++currentPoint > 5 ? (currentPoint = 0) : currentPoint] == nextPoint)
                        break;
                }
            }
            Console.WriteLine(totalDist);
        }

        public void QuickSort(List<int> arr, int low, int high)
        {
            if (low < high)
            {
                int pi = Partition(arr, low, high);

                QuickSort(arr, low, pi-1);
                QuickSort(arr, pi + 1, high);
            }
        }

        private int Partition(List<int> arr, int low, int high)
        {
            int pivot = arr[high];
            int i = low - 1;

            for (int j = low; j < high; j++)
            {
                if (arr[j] < pivot)
                {
                    i++;

                    int temp = arr[i];
                    arr[i] = arr[j];
                    arr[j] = temp; 
                }
            }

            int temp2 = arr[i+1];
            arr[i + 1] = arr[high];
            arr[high] = temp2;

            return i + 1;
        }
    }
}
