using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode
{
    internal class Y2026D8
    {
        public static string[] Lines = File.ReadAllLines(".\\2026\\Input\\inputDay8.txt");
        static long GetLength(int seedLength, long step)
        {
            return seedLength + step * (step + 1) / 2;
        }

        static long GetStep(int seedLength, long position)
        {
            return (long)Math.Ceiling(
                (Math.Sqrt(1 + 8 * (position - seedLength)) - 1) / 2);
        }

        static char GetCharacter(string seed, long position)
        {
            while (position > seed.Length)
            {
                long step = GetStep(seed.Length, position);
                long previousLength = GetLength(seed.Length, step - 1);
                long offset = position - previousLength - 1;

                position = step * 2 - 1 - offset;
            }

            return seed[(int)(position - 1)];
        }


        public string Part1() 
        {
            string seed = Lines[0].Split(": ")[1];
            int passwordStart = int.Parse(Lines[1].Split(": ")[1]);
            int passwordLength = int.Parse(Lines[2].Split(": ")[1]);

            int step = 1;

            while (seed.Length < passwordStart + passwordLength - 1)
            {
                seed += new string(seed.Substring(step - 1, step).Reverse().ToArray());
                step++;
            }

            return seed.Substring(passwordStart - 1, passwordLength);
        }

        public string Part2()
        {
            string seed = Lines[0].Split(": ")[1];
            long passwordStart = long.Parse(Lines[1].Split(": ")[1]);
            int passwordLength = int.Parse(Lines[2].Split(": ")[1]);

            passwordStart += 100000000000000L;

            string password = "";

            for (int i = 0; i < passwordLength; i++)
            {
                password += GetCharacter(seed, passwordStart + i);
            }

            return password;
        }

    }
}
