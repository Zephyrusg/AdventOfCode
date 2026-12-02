using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode
{
    internal class Y2026D2
    {
        public static string waypoints = File.ReadAllText(".\\2026\\Input\\inputDay2.txt").Trim();
        static public Dictionary<(char From, char To), int> Distances = new() // roygbv
        {
            { ('r', 'r'), 6 },
            { ('r', 'o'), 1 },
            { ('r', 'y'), 2 },
            { ('r', 'g'), 3 },
            { ('r', 'b'), 4 },
            { ('r', 'v'), 5 },
            { ('o', 'y'), 1 },
            { ('o', 'g'), 2 },
            { ('o', 'b'), 3 },
            { ('o', 'v'), 4 },
            { ('o', 'r'), 5 },
            { ('o', 'o'), 6 },
            { ('y', 'g'), 1 },
            { ('y', 'b'), 2 },
            { ('y', 'v'), 3 },
            { ('y', 'r'), 4 },
            { ('y', 'o'), 5 },
            { ('y', 'y'), 6 },
            { ('g', 'b'), 1 },
            { ('g', 'v'), 2 },
            { ('g', 'r'), 3 },
            { ('g', 'o'), 4 },
            { ('g', 'y'), 5 },
            { ('g', 'g'), 6 },
            { ('b', 'v'), 1 },
            { ('b', 'r'), 2 },
            { ('b', 'o'), 3 },
            { ('b', 'y'), 4 },
            { ('b', 'g'), 5 },
            { ('b', 'b'), 6 },
            { ('v', 'r'), 1 },
            { ('v', 'o'), 2 },
            { ('v', 'y'), 3 },
            { ('v', 'g'), 4 },
            { ('v', 'b'), 5 },
            { ('v', 'v'), 6 }
        };
        public int Part1() 
        {
            char current = 'r';
            int totalDistance = 0;

            for (int i = 0; i < waypoints.Length; i++)
            {

                char waypoint = waypoints[i];
                var distance = Distances[(current, waypoint)];
                totalDistance += distance;
                current = waypoint;
            }



            return totalDistance;
        }

        public int Part2()
        {
            int answer = 0;
            char current = 'r';
            int totalDistance = 0;
            var instructions = waypoints.GroupBy(c => c).ToDictionary(g => g.Key, g => g.Count());
            while (instructions.Count > 0)
            {
                int times = instructions[current];
                totalDistance += times * Distances[(current, current)];
                instructions.Remove(current);
                if (instructions.Count == 0)
                    break;
                var next = instructions.MaxBy(x => Distances[(current, x.Key)]);
                totalDistance += Distances[(current, next.Key)];
                current = next.Key;
                instructions[current]--;


            }

            return totalDistance;
        }

    }
}
