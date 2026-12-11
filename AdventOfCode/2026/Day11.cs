using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode
{
    internal class Y2026D11
    {
        public static string[] input = File.ReadAllLines(".\\2026\\Input\\inputDay11.txt");
        private bool CheckCondition(string[] instruction, long acc)
        {
            if (instruction.Length == 5)
                return true;

            long conditionValue = long.Parse(instruction[8]);

            switch (instruction[7])
            {
                case "<":
                    return acc < conditionValue;

                case ">":
                    return acc > conditionValue;
            }

            return false;
        }

        
        private (long Min, long Max) ReverseRange(string[] instruction, long min, long max)
        {
            switch (instruction[3])
            {
                case "+":
                    long addition = long.Parse(instruction[4]);
                    return (min - addition, max - addition);

                case "-":
                    long subtraction = long.Parse(instruction[2]);
                    return (subtraction - max, subtraction - min);
            }

            return (min, max);
        }
        private (long Min, long Max) ApplyCondition(string[] instruction, long min, long max, bool executed)
        {
            if (instruction.Length == 5)
            {
                if (executed)
                    return (min, max);

                return (1, 0);
            }

            long value = long.Parse(instruction[8]);

            switch (instruction[7])
            {
                case "<":
                    if (executed)
                        max = Math.Min(max, value - 1);
                    else
                        min = Math.Max(min, value);
                    break;

                case ">":
                    if (executed)
                        min = Math.Max(min, value + 1);
                    else
                        max = Math.Min(max, value);
                    break;
            }

            return (min, max);
        }
        private List<(long Min, long Max)> MergeRanges(List<(long Min, long Max)> ranges)
        {
            List<(long Min, long Max)> merged = new();

            foreach (var range in ranges.OrderBy(x => x.Min))
            {
                if (merged.Count == 0)
                {
                    merged.Add(range);
                    continue;
                }

                var last = merged[^1];

                if (range.Min <= last.Max + 1)
                {
                    merged[^1] = (last.Min, Math.Max(last.Max, range.Max));
                }
                else
                {
                    merged.Add(range);
                }
            }

            return merged;
        }
        public long Part1() 
        {
            long acc = 2026;

            for (int i = 0; i < input.Length; i++)
            {
                string[] instruction = input[i].Split(' ');

                if (!CheckCondition(instruction, acc))
                    continue;

                switch (instruction[3])
                {
                    case "+":
                        acc += long.Parse(instruction[4]);
                        break;

                    case "-":
                        acc = long.Parse(instruction[2]) - acc;
                        break;
                }
            }

            return acc;
        }

        public long Part2()
        {
            List<(long Min, long Max)> locations = new()
{
    (2026, 2026)
};

            for (int i = input.Length - 1; i >= 0; i--)
            {
                string[] instruction = input[i].Split(' ');

                List<(long Min, long Max)> previousLocations = new();

                foreach (var range in locations)
                {
                    // Instruction executed
                    var reversed = ReverseRange(
                        instruction, range.Min, range.Max);

                    var executed = ApplyCondition(
                        instruction, reversed.Min, reversed.Max, true);

                    if (executed.Min <= executed.Max)
                        previousLocations.Add(executed);

                    // Instruction skipped
                    var skipped = ApplyCondition(
                        instruction, range.Min, range.Max, false);

                    if (skipped.Min <= skipped.Max)
                        previousLocations.Add(skipped);
                }

                locations = MergeRanges(previousLocations);
            }

            long total = 0;

            foreach (var range in locations)
            {
                total += range.Max - range.Min + 1;
            }

            return total;
        }

    }
}
