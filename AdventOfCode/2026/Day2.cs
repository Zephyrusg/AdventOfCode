using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode
{
    internal class Y2026D2
    {
        public static string waypoints = File.ReadAllText(".\\2026\\Input\\inputDay2.txt");
        static string WaypointOrder = "roygbv";

        static int GetDistance(char from, char to)
        {
            int distance = WaypointOrder.IndexOf(to) - WaypointOrder.IndexOf(from);

            return distance <= 0 ? distance + WaypointOrder.Length : distance;
        }
        public int Part1()
        {
            char current = 'r';
            int totalDistance = 0;

            for (int i = 0; i < waypoints.Length; i++)
            {

                char waypoint = waypoints[i];
                var distance = GetDistance(current, waypoint);
                totalDistance += distance;
                current = waypoint;
            }

            return totalDistance;
        }

        public int Part2()
        {
            char current = 'r';
            int totalDistance = 0;
            var WaypointCounts = waypoints.GroupBy(c => c).ToDictionary(g => g.Key, g => g.Count());
            while (WaypointCounts.Count > 0)
            {
                int times = WaypointCounts[current];
                totalDistance += times * GetDistance(current, current);
                WaypointCounts.Remove(current);
                if (WaypointCounts.Count == 0)
                    break;
                var next = WaypointCounts.MaxBy(x => GetDistance(current, x.Key));
                totalDistance += GetDistance(current, next.Key);
                current = next.Key;
                WaypointCounts[current]--;
            }

            return totalDistance;
        }

    }
}
