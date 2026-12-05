using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode
{
    internal class Y2026D5
    {
        public static string[] Buttons = File.ReadAllText(".\\2026\\Input\\inputDay5.txt")
            .Trim()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim('[', ']'))
            .ToArray();

        static long PressButton(long number, string button)
        {
            switch (button)
            {
                case "oct":
                    return long.Parse(Convert.ToString(number, 8));

                case "bksp":
                    return number / 10;

                case string b when b.StartsWith("*"):
                    return number * long.Parse(b[1..]);

                case string b when b.StartsWith("/"):
                    return number / long.Parse(b[1..]);

                case string b when b.Contains("->"):
                    string[] parts = b.Split("->");
                    return long.Parse(number.ToString().Replace(parts[0], parts[1]));

                default:
                    return long.Parse(number.ToString() + button);
            }
        }
        public long Part1()
        {
            HashSet<long> numbers = new() { 0 };

            for (int i = 0; i < 3; i++)
            {
                HashSet<long> newNumbers = new(numbers);

                foreach (long number in numbers)
                {
                    foreach (string button in Buttons)
                    {
                        newNumbers.Add(PressButton(number, button));
                    }
                }

                numbers = newNumbers;
            }

            return numbers.Sum();
        }

        public long Part2()
        {
            HashSet<long> numbers = new() { 0 };
            Queue<long> queue = new();

            queue.Enqueue(0);

            while (queue.Count > 0)
            {
                long number = queue.Dequeue();

                foreach (string button in Buttons)
                {
                    long result = PressButton(number, button);

                    if (result > 9999)
                        continue;

                    if (numbers.Add(result))
                    {
                        queue.Enqueue(result);
                    }
                }
            }

            return numbers.Sum();
        }

    }
}
