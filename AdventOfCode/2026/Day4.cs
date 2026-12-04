using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode
{
    internal class Y2026D4
    {
        public static string[] Lines = File.ReadAllLines(".\\2026\\Input\\inputDay4.txt");

        static int GetMinimumInstructions(string barcode)
        {
            for (int length = 1; length <= barcode.Length; length++)
            {
                Dictionary<int, char> instructions = new();
                bool valid = true;

                for (int i = 0; i < barcode.Length; i++)
                {
                    if (barcode[i] == '?')
                        continue;

                    int index = i % length;

                    if (!instructions.ContainsKey(index))
                    {
                        instructions[index] = barcode[i];
                    }
                    else if (instructions[index] != barcode[i])
                    {
                        valid = false;
                        break;
                    }
                }

                if (valid)
                    return length;
            }

            return barcode.Length;
        }
        public int Part1() 
        {





            return Lines.Sum(barcode => GetMinimumInstructions(barcode));
        }

        public int Part2()
        {

            string barcode = string.Concat(Lines);


            return GetMinimumInstructions(barcode);
            ;
        }

    }
}
