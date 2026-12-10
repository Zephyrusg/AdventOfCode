using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode
{
    internal class Y2026D9
    {
        public static string[] input = File.ReadAllLines(".\\2026\\Input\\inputDay9.txt");
        static Dictionary<char, int> PrintTimes = new()
        {
            { '|', 2 },
            { '-', 3 },
            { 'F', 5 },
            { '7', 7 },
            { 'L', 11 },
            { 'J', 13 }
        };

        static Dictionary<char, string> Connections = new()
        {
            { '|', "UD" },
            { '-', "LR" },
            { 'F', "DR" },
            { '7', "DL" },
            { 'L', "UR" },
            { 'J', "UL" }
        };

        static bool CanPlaceTrace(char[,] grid, int x, int y, char trace)
        {
            foreach (var direction in Directions)
            {
                bool hasConnection = Connections[trace].Contains(direction.Key);

                int nx = x + direction.Value.X;
                int ny = y + direction.Value.Y;

                // Outside the grid
                if (nx < 0 || nx >= grid.GetLength(0) ||
                    ny < 0 || ny >= grid.GetLength(1))
                {
                    if (hasConnection)
                        return false;

                    continue;
                }

                char neighbour = grid[nx, ny];

                // Obstruction
                if (neighbour == '#')
                {
                    if (hasConnection)
                        return false;

                    continue;
                }

                // Damaged trace
                if (neighbour == '.')
                    continue;

                // Known trace
                bool neighbourConnection = Connections[neighbour]
                    .Contains(direction.Value.Opposite);

                if (hasConnection != neighbourConnection)
                    return false;
            }

            return true;
        }

        static List<char> FindPossibleTraces(char[,] grid, int x, int y)
        {
            List<char> possibleTraces = new();

            foreach (char trace in Connections.Keys)
            {
                if (CanPlaceTrace(grid, x, y, trace))
                {
                    possibleTraces.Add(trace);
                }
            }

            return possibleTraces;
        }

        static bool RepairGrid(char[,] grid)
        {
            int width = grid.GetLength(0);
            int height = grid.GetLength(1);

            Queue<(int X, int Y)> queue = new();

            // Add all damaged traces to the queue
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (grid[x, y] == '.')
                        queue.Enqueue((x, y));
                }
            }

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();

                int x = current.X;
                int y = current.Y;

                if (grid[x, y] != '.')
                    continue;

                var possibleTraces = FindPossibleTraces(grid, x, y);

                if (possibleTraces.Count == 0)
                    return false;

                if (possibleTraces.Count != 1)
                    continue;

                grid[x, y] = possibleTraces[0];

                // Recheck neighbouring damaged traces
                foreach (var direction in Directions.Values)
                {
                    int nx = x + direction.X;
                    int ny = y + direction.Y;

                    if (nx < 0 || nx >= width ||
                        ny < 0 || ny >= height)
                        continue;

                    if (grid[nx, ny] == '.')
                        queue.Enqueue((nx, ny));
                }
            }

            return true;
        }

        static Dictionary<char, (int X, int Y, char Opposite)> Directions = new()
        {
            { 'U', (0, -1, 'D') },
            { 'D', (0, 1, 'U') },
            { 'L', (-1, 0, 'R') },
            { 'R', (1, 0, 'L') }
        };

        static long CalculatePrintTime(char[,] grid)
        {
            long total = 0;

            for (int y = 0; y < grid.GetLength(1); y++)
            {
                for (int x = 0; x < grid.GetLength(0); x++)
                {
                    char trace = grid[x, y];

                    if (!PrintTimes.ContainsKey(trace))
                        continue;

                    long positionFactor = 1 + y + (1000L * x);

                    total += PrintTimes[trace] * positionFactor;
                }
            }

            return total;
        }

        static char[,] BuildGrid()
        {
            int width = input[0].Length;
            int height = input.Length;

            char[,] grid = new char[width, height];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    grid[x, y] = input[y][x];
                }
            }

            return grid;
        }

        static bool HasInvalidCircuit(char[,] grid)
        {
            int width = grid.GetLength(0);
            int height = grid.GetLength(1);

            int totalTraces = 0;

            HashSet<(int X, int Y)> visited = new();

            foreach (char tile in grid)
            {
                if (tile != '#')
                    totalTraces++;
            }

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (!Connections.ContainsKey(grid[x, y]))
                        continue;

                    if (!visited.Add((x, y)))
                        continue;

                    Queue<(int X, int Y)> queue = new();

                    queue.Enqueue((x, y));

                    int circuitSize = 0;
                    bool closed = true;

                    while (queue.Count > 0)
                    {
                        var current = queue.Dequeue();

                        circuitSize++;

                        char trace = grid[current.X, current.Y];

                        foreach (char connection in Connections[trace])
                        {
                            var direction = Directions[connection];

                            int nx = current.X + direction.X;
                            int ny = current.Y + direction.Y;

                            if (nx < 0 || nx >= width ||
                                ny < 0 || ny >= height)
                                return true;

                            char neighbour = grid[nx, ny];

                            if (neighbour == '.')
                            {
                                closed = false;
                                continue;
                            }

                            if (neighbour == '#')
                                return true;

                            if (!Connections[neighbour]
                                .Contains(direction.Opposite))
                                return true;

                            if (visited.Add((nx, ny)))
                            {
                                queue.Enqueue((nx, ny));
                            }
                        }
                    }

                    if (closed && circuitSize < totalTraces)
                        return true;
                }
            }

            return false;
        }

        static bool SolveGrid(char[,] grid)
        {
            if (!RepairGrid(grid))
                return false;

            if (HasInvalidCircuit(grid))
                return false;

            int bestX = -1;
            int bestY = -1;

            List<char> bestTraces = new();

            for (int y = 0; y < grid.GetLength(1) && bestTraces.Count != 2; y++)
            {
                for (int x = 0; x < grid.GetLength(0); x++)
                {
                    if (grid[x, y] != '.')
                        continue;

                    var possibleTraces = FindPossibleTraces(grid, x, y);

                    if (bestX == -1 || possibleTraces.Count < bestTraces.Count)
                    {
                        bestX = x;
                        bestY = y;
                        bestTraces = possibleTraces;

                        if (bestTraces.Count == 2)
                            break;
                    }
                }
            }

            // No damaged traces remaining
            if (bestX == -1)
                return true;

            foreach (char trace in bestTraces)
            {
                char[,] copy = (char[,])grid.Clone();

                copy[bestX, bestY] = trace;

                if (SolveGrid(copy))
                {
                    Array.Copy(copy, grid, grid.Length);
                    return true;
                }
            }

            return false;
        }
        public long Part1() 
        {
            

            var grid = BuildGrid();

            RepairGrid(grid);

            return CalculatePrintTime(grid);



            
        }

        public long Part2()
        {

            var grid = BuildGrid();

            if (!SolveGrid(grid))
                throw new Exception("No solution found.");

            return CalculatePrintTime(grid);
        }

    }
}
