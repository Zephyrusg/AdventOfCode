using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode
{
    internal class Y2026D10
    {
        public static string input = File.ReadAllText(".\\2026\\Input\\inputDay10.txt");

        private class RobotMap
        {
            public int StartId;
            public int ShelterId;
            public int Bits;

            public int[,] Moves;
            public int[] Distances;
        }

        static List<string[]> ParseRegions()
        {
            return input.Replace("\r", "")
                        .Trim()
                        .Split("\n\n")
                        .Select(region => region.Split('\n'))
                        .ToList();
        }

        static List<(int X, int Y)> FindRobots(string[] grid)
        {
            List<(int X, int Y)> robots = new();

            for (int y = 0; y < grid.Length; y++)
            {
                for (int x = 0; x < grid[y].Length; x++)
                {
                    if (grid[y][x] == '@')
                        robots.Add((x, y));
                }
            }

            return robots;
        }

        static (int X, int Y)[] directions =
        {
            (1, 0), (0, 1), (-1, 0), (0, -1)
        };

        static int FindShortestPath(string[] grid, (int X, int Y) start)
        {
            Queue<(int X, int Y, int Steps)> queue = new();
            HashSet<(int X, int Y)> visited = new();

            queue.Enqueue((start.X, start.Y, 0));
            visited.Add(start);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();

                if (grid[current.Y][current.X] == 'S')
                    return current.Steps;

                foreach (var direction in directions)
                {
                    int x = current.X + direction.X;
                    int y = current.Y + direction.Y;

                    if (y < 0 || y >= grid.Length ||
                        x < 0 || x >= grid[y].Length)
                        continue;

                    if (grid[y][x] == '#')
                        continue;

                    if (!visited.Add((x, y)))
                        continue;

                    queue.Enqueue((x, y, current.Steps + 1));
                }
            }

            throw new Exception("No shelter found");
        }

        


        public long Part1()
        {
            long answer = 1;

            var regions = ParseRegions();

            foreach (var region in regions)
            {
                int totalSteps = 0;

                var robots = FindRobots(region);

                foreach (var robot in robots)
                {
                    totalSteps += FindShortestPath(region, robot);
                }

                answer *= totalSteps;
            }

            return answer;
        }

        static RobotMap BuildRobotMap(
    string[] grid, (int X, int Y) start)
        {
            Dictionary<(int X, int Y), int> positionIds = new();
            List<(int X, int Y)> positions = new();
            Queue<(int X, int Y)> queue = new();

            positionIds.Add(start, 0);
            positions.Add(start);
            queue.Enqueue(start);

            int shelterId = -1;

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();

                if (grid[current.Y][current.X] == 'S')
                {
                    if (shelterId != -1)
                        throw new Exception("Multiple shelters found");

                    shelterId = positionIds[current];
                }

                if (current != start &&
                    grid[current.Y][current.X] == '@')
                    throw new Exception("Robots share a maze");

                foreach (var direction in directions)
                {
                    int x = current.X + direction.X;
                    int y = current.Y + direction.Y;

                    if (y < 0 || y >= grid.Length ||
                        x < 0 || x >= grid[y].Length ||
                        grid[y][x] == '#')
                        continue;

                    if (positionIds.ContainsKey((x, y)))
                        continue;

                    positionIds.Add((x, y), positions.Count);
                    positions.Add((x, y));
                    queue.Enqueue((x, y));
                }
            }

            if (shelterId == -1)
                throw new Exception("No shelter found");

            int bits = 1;

            while ((1UL << bits) < (ulong)positions.Count)
                bits++;

            int[,] moves = new int[positions.Count, directions.Length];

            for (int i = 0; i < positions.Count; i++)
            {
                for (int d = 0; d < directions.Length; d++)
                {
                    int x = positions[i].X + directions[d].X;
                    int y = positions[i].Y + directions[d].Y;

                    if (positionIds.TryGetValue((x, y), out int nextId))
                        moves[i, d] = nextId;
                    else
                        moves[i, d] = i;
                }
            }

            return new RobotMap
            {
                StartId = 0,
                ShelterId = shelterId,
                Bits = bits,
                Moves = moves,
                Distances = BuildDistanceMap(moves, shelterId)
            };
        }

        static int[] BuildDistanceMap(int[,] moves, int shelterId)
        {
            int[] distances = new int[moves.GetLength(0)];

            Array.Fill(distances, -1);

            Queue<int> queue = new();

            distances[shelterId] = 0;
            queue.Enqueue(shelterId);

            while (queue.Count > 0)
            {
                int current = queue.Dequeue();

                for (int d = 0; d < directions.Length; d++)
                {
                    int next = moves[current, d];

                    if (distances[next] != -1)
                        continue;

                    distances[next] = distances[current] + 1;
                    queue.Enqueue(next);
                }
            }

            return distances;
        }

        static int GetHeuristic(ulong state, List<RobotMap> maps)
        {
            int maxDistance = 0;
            int offset = 0;

            foreach (var map in maps)
            {
                ulong mask = (1UL << map.Bits) - 1;

                int positionId = (int)((state >> offset) & mask);

                maxDistance = Math.Max(
                    maxDistance, map.Distances[positionId]);

                offset += map.Bits;
            }

            return maxDistance;
        }

        static ulong MoveState(
    ulong state, List<RobotMap> maps, int direction)
        {
            ulong newState = 0;
            int offset = 0;

            foreach (var map in maps)
            {
                ulong mask = (1UL << map.Bits) - 1;

                int positionId = (int)((state >> offset) & mask);

                int nextId = map.Moves[positionId, direction];

                newState |= (ulong)nextId << offset;

                offset += map.Bits;
            }

            return newState;
        }

        static int FindShortestBroadcastPath(string[] grid)
        {
            List<RobotMap> maps = new();

            foreach (var robot in FindRobots(grid))
            {
                maps.Add(BuildRobotMap(grid, robot));
            }

            if (maps.Sum(map => map.Bits) > 64)
                throw new Exception("State exceeds 64 bits");

            ulong startState = 0;
            ulong goalState = 0;

            int offset = 0;

            foreach (var map in maps)
            {
                startState |= (ulong)map.StartId << offset;
                goalState |= (ulong)map.ShelterId << offset;

                offset += map.Bits;
            }

            PriorityQueue<(ulong State, int Steps), (int Cost, int Heuristic)>
                queue = new();

            Dictionary<ulong, int> visited = new();

            int startHeuristic = GetHeuristic(startState, maps);

            queue.Enqueue(
                (startState, 0),
                (startHeuristic, startHeuristic));

            visited[startState] = 0;

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();

                if (current.Steps > visited[current.State])
                    continue;

                if (current.State == goalState)
                    return current.Steps;

                for (int d = 0; d < directions.Length; d++)
                {
                    ulong newState = MoveState(current.State, maps, d);

                    int newSteps = current.Steps + 1;

                    if (visited.TryGetValue(newState, out int oldSteps)
                        && oldSteps <= newSteps)
                        continue;

                    visited[newState] = newSteps;

                    int heuristic = GetHeuristic(newState, maps);

                    queue.Enqueue(
                        (newState, newSteps),
                        (newSteps + heuristic, heuristic));
                }
            }

            throw new Exception("No solution found");
        }


        public long Part2()
        {
            long answer = 1;
            int regionNumber = 0;

            foreach (var region in ParseRegions())
            {
                regionNumber++;

                var stopwatch = System.Diagnostics.Stopwatch.StartNew();

                Console.WriteLine($"Starting region {regionNumber}");

                int steps = FindShortestBroadcastPath(region);

                stopwatch.Stop();

                Console.WriteLine(
                    $"Region {regionNumber}: {steps} steps, " +
                    $"{stopwatch.ElapsedMilliseconds} ms");

                answer *= steps;
            }

            return answer;
        }

    }
}
