using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;


namespace Day5
{
    //make all buttons as functions
    //run all iterations of buttons depth of 3
    //sum of ^ totals

    internal class Program
    {
        delegate void Operations(ref StringBuilder display);

        static void Main(string[] args)
        {
            
            Operations[] Buttons = new Operations[9]
            {
                Button0, Button1, Button2, Button3, Button4, Button5, Button6, Button7, Button8
            };

            StringBuilder display = new StringBuilder("0");
            float total = 0f;
            //string temp1 = "";
            //string temp2 = "";

            HashSet<int> possibleNumbers = new HashSet<int>();

            ////thsi is for 1 button combos
            //for (int i = 0; i < 9; i++)
            //{
            //    Reset(ref display);
            //    Buttons[i](ref display);

            //    possibleNumbers.Add(Int32.Parse(display.ToString()));
            //}

            ////this is for 2 button combos
            //for (int i = 0; i < 9; i++)
            //{
            //    Reset(ref display);
            //    Buttons[i](ref display);
            //    temp1 = display.ToString();

            //    for (int j = 0; j < 9; j++)
            //    {
            //        display.Clear();
            //        display.Append(temp1);

            //        Buttons[j](ref display);

            //        possibleNumbers.Add(Int32.Parse(display.ToString()));
            //    }
            //}

            ////this is for 3 button combos
            //for (int x = 0; x < 9; x++)
            //{
            //    Reset(ref display);
            //    Buttons[x](ref display);
            //    temp1 = display.ToString();

            //    for (int y = 0; y < 9; y++)
            //    {
            //        display.Clear();
            //        display.Append(temp1);

            //        Buttons[y](ref display);

            //        temp2 = display.ToString();

            //        for (int z = 0; z < 9; z++)
            //        {
            //            display.Clear();
            //            display.Append(temp2);

            //            Buttons[z](ref display);

            //            possibleNumbers.Add(Int32.Parse(display.ToString()));
            //        }
            //    }
            //}

            Search(Buttons, ref possibleNumbers, ref display);


            Console.WriteLine(possibleNumbers.Sum());
        }

        static void Search(Operations[] Buttons, ref HashSet<int> possibleNumbers, ref StringBuilder display)
        {
            string temp = display.ToString();
            int number = Int32.Parse(display.ToString());

            if (number < 10000)
            {
                for (int i = 0; i < 9; i++)
                {
                    display.Clear();
                    display.Append(temp);

                    Buttons[i](ref display);

                    number = Int32.Parse(display.ToString());

                    if (number < 10000)
                    {
                        if (possibleNumbers.Add(number))
                            Search(Buttons, ref possibleNumbers, ref display);
                    }
                }
            }
        }

        static void Reset(ref StringBuilder display)
        {
            display.Clear();
            display.Append("0");
        }


         static void Append(ref StringBuilder display, int num)
        {
            if (display.ToString() == "0")
            {
                display.Replace("0", num.ToString());
                return;
            }

            display.Append(num);
        }

        static void Multiply(ref StringBuilder display, int num)
        {
            if (display.ToString() == "0")
                return;

            int temp = Int32.Parse(display.ToString());
            temp *= num;
            display.Clear();
            display.Append(temp);
        }

        static void Divide(ref StringBuilder display, int num)
        {
            if (display.ToString() == "0")
                return;

            int temp = Int32.Parse(display.ToString());
            temp /= num;
            display.Clear();
            display.Append(temp);
        }

        static void ChangeOccurences(ref StringBuilder display, int old, int newer)
        {
            display.Replace(old.ToString(), newer.ToString());
        }

        static void Octal(ref StringBuilder display)
        {
            if (display.ToString() == "0")
                return;

            string temp = Convert.ToString(Int32.Parse(display.ToString()), 8);
            display.Clear();
            display.Append(temp);

            //float number = float.Parse(display.ToString());
            //int integer = (int)(number);
            //float dec = number - integer;
            //display.Clear();

            //int[] octal = new int[50];
            //int i = 0;

            //while (integer != 0)
            //{
            //    octal[i] = integer % 8;
            //    integer /= 8;
            //    i++;
            //}
            //for (int j = i - 1; j >= 0; j--)
            //{
            //    display.Append(octal[j].ToString());
            //}

            //if (dec > 0)
            //{
            //    i = 0;
            //    while (dec != 0)
            //    {
            //        octal[i] = integer % 8;
            //        integer /= 8;
            //        i++;
            //    }
            //    display.Append(".");
            //    for (int j = i - 1; j >= 0; j--)
            //    {
            //        display.Append(octal[j].ToString());
            //    }
            //}
        }

        static void BackSpace(ref StringBuilder display)
        {
            if (display.ToString() == "0" || display.Length == 1)
            {
                display.Clear();
                display.Append("0");
                return;
            }

            display.Remove(display.Length - 1, 1);
        }

        static void Button0(ref StringBuilder display) // /3
        {
            Divide(ref display, 3);
        }

        static void Button1(ref StringBuilder display)// *9
        {
            Multiply(ref display, 9);
        }

        static void Button2(ref StringBuilder display)// 9
        {
            Append(ref display, 9);
        }

        static void Button3(ref StringBuilder display)// *7
        {
            Multiply(ref display, 7);
        }

        static void Button4(ref StringBuilder display)// bksp
        {
            BackSpace(ref display);
        }

        static void Button5(ref StringBuilder display)// oct
        {
            Octal(ref display);
        }

        static void Button6(ref StringBuilder display)// 0->3
        {
            ChangeOccurences(ref display, 0, 3);
        }

        static void Button7(ref StringBuilder display)// 1->9
        {
            ChangeOccurences(ref display, 1, 9);
        }

        static void Button8(ref StringBuilder display)// 7
        {
            Append(ref display, 7);
        }
    }
}
