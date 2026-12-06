using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode
{
    internal class Y2026D6
    {
        public static string[] Lines = File.ReadAllLines(".\\2026\\Input\\inputDay6.txt");

        public class Light
        {
            public int Id { get; set; }
            public HashSet<int> Connections { get; set; } = new();
            public int X { get; set; }
            public int Y { get; set; }
        }

        private (Dictionary<int, (int X, int Y)> Positions, int TargetId) GetPuzzleSettings()
        {
            if (Lights.Count == 9)
            {
                return (new()
                {
                    { 1, (11, 20) },
                    { 2, (10, 22) },
                    { 3, (12, 20) }
                }, 7);
            }

            return (new()
            {
                { 1, (47, 30) },
                { 2, (29, 59) },
                { 3, (56, 35) }
            }, 2026);
        }

        private Dictionary<int, int> GetDistances(int startId)
        {
            Dictionary<int, int> distances = new();
            Queue<int> queue = new();

            distances[startId] = 0;
            queue.Enqueue(startId);

            while (queue.Count > 0)
            {
                int current = queue.Dequeue();

                foreach (var connection in Lights[current].Connections)
                {
                    if (distances.ContainsKey(connection))
                        continue;

                    distances[connection] = distances[current] + 1;
                    queue.Enqueue(connection);
                }
            }

            return distances;
        }

        private void SetCoordinates()
        {
            int gridSize = (int)Math.Sqrt(Lights.Count);

            var corners = Lights.Values
                .Where(x => x.Connections.Count == 2)
                .Select(x => x.Id)
                .ToList();

            int cornerA = corners.First();

            var distancesA = GetDistances(cornerA);

            int cornerB = corners.First(x =>
                distancesA[x] == gridSize - 1);

            var distancesB = GetDistances(cornerB);

            foreach (var light in Lights.Values)
            {
                int distanceA = distancesA[light.Id];
                int distanceB = distancesB[light.Id];

                light.X = (distanceA - distanceB + gridSize - 1) / 2;
                light.Y = distanceA - light.X;
            }
        }

        private (int X, int Y) Transform(int x, int y, int rotation, bool mirror)
        {
            if (mirror)
            {
                x = -x;
            }

            for (int i = 0; i < rotation; i++)
            {
                (x, y) = (-y, x);
            }

            return (x, y);
        }

        public void BuildGrid()
        {
            foreach (var line in Lines)
            {
                var parts = line.Split('-');

                int id = int.Parse(parts[0]);
                var connections = parts[1].Split(',');

                if (!Lights.ContainsKey(id))
                {
                    Lights[id] = new Light { Id = id };
                }

                foreach (var connection in connections)
                {
                    int connectionId = int.Parse(connection);

                    if (!Lights.ContainsKey(connectionId))
                    {
                        Lights[connectionId] = new Light { Id = connectionId };
                    }

                    Lights[id].Connections.Add(connectionId);
                    Lights[connectionId].Connections.Add(id);
                }
            }
        }

        public static Dictionary<int, Light> Lights = new();


        public int Part1() 
        {

            BuildGrid();

            //Console.WriteLine($"Lights: {Lights.Count}");
            //Console.WriteLine($"Grid size: {Math.Sqrt(Lights.Count)}");

            while (Lights.Count > 1)
            {
                var outerLights = Lights.Values
                    .Where(x => x.Connections.Count < 4)
                    .Select(x => x.Id)
                    .ToList();

                foreach (var id in outerLights)
                {
                    foreach (var connection in Lights[id].Connections)
                    {
                        Lights[connection].Connections.Remove(id);
                    }

                    Lights.Remove(id);
                }
            }

            return Lights.Keys.First();
            
        }

        public string Part2()
        {
            Lights.Clear();
            BuildGrid();

            var (knownPositions, targetId) = GetPuzzleSettings();

            SetCoordinates();

            foreach (bool mirror in new[] { false, true })
            {
                for (int rotation = 0; rotation < 4; rotation++)
                {
                    var start = Transform(
                        Lights[1].X, Lights[1].Y, rotation, mirror);

                    int offsetX = knownPositions[1].X - start.X;
                    int offsetY = knownPositions[1].Y - start.Y;

                    bool valid = true;

                    foreach (var known in knownPositions)
                    {
                        var light = Lights[known.Key];

                        var position = Transform(
                            light.X, light.Y, rotation, mirror);

                        if (position.X + offsetX != known.Value.X ||
                            position.Y + offsetY != known.Value.Y)
                        {
                            valid = false;
                            break;
                        }
                    }

                    if (valid)
                    {
                        var target = Lights[targetId];

                        var position = Transform(
                            target.X, target.Y, rotation, mirror);

                        return $"{position.X + offsetX},{position.Y + offsetY}";
                    }
                }
            }

            return "Something went wrong";
        }

    }
}
