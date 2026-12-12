using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode
{
    internal class Y2026D12
    {
        public static string[] input = File.ReadAllLines(".\\2026\\Input\\inputDay12.txt");

        private class Room
        {
            public char Name;
            public string[] Recursive;
            public string[] Mundane;
            public Dictionary<char, (int X, int Y)> Doors = new();
            public Dictionary<(char From, char To), long> Distances = new();
        }

        private Dictionary<char, Room> Rooms = new();

        private void ParseInput(string[] input)
        {
            Rooms.Clear();

            int i = 0;

            while (i < input.Length)
            {
                if (!input[i].StartsWith("Room"))
                {
                    i++;
                    continue;
                }

                char name = input[i].Split('"')[1][0];

                i++;

                List<string> recursive = new();
                List<string> mundane = new();

                while (i < input.Length &&
                       string.IsNullOrWhiteSpace(input[i]))
                {
                    i++;
                }

                while (i < input.Length &&
                       !string.IsNullOrWhiteSpace(input[i]))
                {
                    recursive.Add(input[i]);
                    i++;
                }

                while (i < input.Length &&
                       string.IsNullOrWhiteSpace(input[i]))
                {
                    i++;
                }

                while (i < input.Length &&
                       !string.IsNullOrWhiteSpace(input[i]))
                {
                    mundane.Add(input[i]);
                    i++;
                }

                Rooms.Add(name, new Room
                {
                    Name = name,
                    Recursive = recursive.ToArray(),
                    Mundane = mundane.ToArray()
                });
            }
        }

        private int BFS(Room room, (int X, int Y) start,(int X, int Y) end)
        {
            int size = room.Mundane.Length;

            Queue<(int X, int Y, int Steps)> queue = new();
            HashSet<(int X, int Y)> visited = new();

            queue.Enqueue((start.X, start.Y, 0));
            visited.Add(start);

            (int X, int Y)[] directions =
            {
                (0, -1),
                (0, 1),
                (-1, 0),
                (1, 0)
            };

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();

                if ((current.X, current.Y) == end)
                    return current.Steps;

                foreach (var direction in directions)
                {
                    int x = current.X + direction.X;
                    int y = current.Y + direction.Y;

                    if (x < 0 || x >= size || y < 0 || y >= size)
                        continue;

                    if (room.Mundane[y][x] == '#')
                        continue;

                    if (!visited.Add((x, y)))
                        continue;

                    queue.Enqueue((x, y, current.Steps + 1));
                }
            }

            return -1;
        }

        private void CalculateDistances()
        {
            foreach (var room in Rooms.Values)
            {
                room.Distances.Clear();

                foreach (var from in room.Doors)
                {
                    foreach (var to in room.Doors)
                    {
                        if (from.Key == to.Key)
                            continue;

                        if (room.Distances.ContainsKey((from.Key, to.Key)))
                            continue;

                        int distance = BFS(room, from.Value, to.Value);

                        room.Distances[(from.Key, to.Key)] = distance;
                        room.Distances[(to.Key, from.Key)] = distance;
                    }
                }
            }
        }

        private void FindDoors()
        {
            foreach (var room in Rooms.Values)
            {
                room.Doors.Clear();

                int size = room.Mundane.Length;

                for (int i = 0; i < size; i++)
                {
                    if (room.Mundane[0][i] == '.')
                        room.Doors['N'] = (i, 0);

                    if (room.Mundane[size - 1][i] == '.')
                        room.Doors['S'] = (i, size - 1);

                    if (room.Mundane[i][0] == '.')
                        room.Doors['W'] = (0, i);

                    if (room.Mundane[i][size - 1] == '.')
                        room.Doors['E'] = (size - 1, i);
                }
            }
        }

        private (int X, int Y, char Door) GetNeighbour(int x, int y, char door)
        {
            switch (door)
            {
                case 'N':
                    return (x, y - 1, 'S');

                case 'S':
                    return (x, y + 1, 'N');

                case 'W':
                    return (x - 1, y, 'E');

                case 'E':
                    return (x + 1, y, 'W');

                default:
                    throw new ArgumentException("Invalid door");
            }
        }

        private long Dijkstra(string[] grid)
        {
            int size = grid.Length;

            PriorityQueue<(int X, int Y, char Door), long> queue = new();

            Dictionary<(int X, int Y, char Door), long> distances = new();

            for (int y = 0; y < size; y++)
            {
                var start = (0, y, 'W');

                queue.Enqueue(start, 0);
                distances[start] = 0;
            }

            while (queue.TryDequeue(out var current, out long steps))
            {
                if (steps > distances[current])
                    continue;

                if (current.X == size - 1 && current.Door == 'E')
                    return steps;

                Room room = Rooms[grid[current.Y][current.X]];

                foreach (char door in room.Doors.Keys)
                {
                    if (door == current.Door)
                        continue;

                    if (!room.Distances.TryGetValue((current.Door, door), out long distance))
                        continue;

                    if (distance == -1)
                        continue;

                    var next = (current.X, current.Y, door);

                    AddToQueue(next, steps + distance);
                }

                var neighbour = GetNeighbour(
                    current.X, current.Y, current.Door);

                if (neighbour.X >= 0 && neighbour.X < size &&
                    neighbour.Y >= 0 && neighbour.Y < size)
                {
                    AddToQueue(neighbour, steps + 1);
                }
            }

            return -1;

            void AddToQueue((int X, int Y, char Door) next, long steps)
            {
                if (distances.TryGetValue(next, out long previous) &&
                    previous <= steps)
                    return;

                distances[next] = steps;
                queue.Enqueue(next, steps);
            }
        }
        private List<(int X, int Y, char Door)> GetOuterDoors(int size)
        {
            List<(int X, int Y, char Door)> doors = new();

            for (int i = 0; i < size; i++)
            {
                doors.Add((i, 0, 'N'));
                doors.Add((i, size - 1, 'S'));
                doors.Add((0, i, 'W'));
                doors.Add((size - 1, i, 'E'));
            }

            return doors;
        }
        private Dictionary<(int X, int Y, char Door), long> DijkstraFromDoor(string[] grid, (int X, int Y, char Door) start)
        {
            int size = grid.Length;

            PriorityQueue<(int X, int Y, char Door), long> queue = new();

            Dictionary<(int X, int Y, char Door), long> distances = new();

            queue.Enqueue(start, 0);
            distances[start] = 0;

            while (queue.TryDequeue(out var current, out long steps))
            {
                if (steps > distances[current])
                    continue;

                Room room = Rooms[grid[current.Y][current.X]];

                foreach (char door in room.Doors.Keys)
                {
                    if (door == current.Door)
                        continue;

                    if (!room.Distances.TryGetValue((current.Door, door), out long distance))
                        continue;

                    if (distance == -1)
                        continue;

                    var next = (current.X, current.Y, door);

                    AddToQueue(next, steps + distance);
                }

                var neighbour = GetNeighbour(
                    current.X, current.Y, current.Door);

                if (neighbour.X >= 0 && neighbour.X < size &&
                    neighbour.Y >= 0 && neighbour.Y < size)
                {
                    AddToQueue(neighbour, steps + 1);
                }
            }

            return distances;

            void AddToQueue((int X, int Y, char Door) next, long steps)
            {
                if (distances.TryGetValue(next, out long previous) &&
                    previous <= steps)
                    return;

                distances[next] = steps;
                queue.Enqueue(next, steps);
            }
        }
       
        private bool IsMiddleDoor((int X, int Y, char Door) door, int size)
        {
            int middle = size / 2;

            if (door.Door == 'N' || door.Door == 'S')
                return door.X == middle;

            return door.Y == middle;
        }
        private void ExpandDistances()
        {
            Dictionary<char, Dictionary<(char From, char To), long>>
                newDistances = new();

            foreach (Room room in Rooms.Values)
            {
                int size = room.Recursive.Length;

                var doors = GetOuterDoors(size);

                Dictionary<(char From, char To), long> distances = new();

                for (int i = 0; i < doors.Count; i++)
                {
                    var results = DijkstraFromDoor(
                        room.Recursive, doors[i]);

                    for (int j = i + 1; j < doors.Count; j++)
                    {
                        if (!results.TryGetValue(doors[j], out long distance))
                            continue;

                        var from = doors[i];
                        var to = doors[j];

                        if (!IsMiddleDoor(from, size) ||
                            !IsMiddleDoor(to, size))
                        {
                            throw new Exception("Unexpected door connection");
                        }

                        distances[(from.Door, to.Door)] = distance;
                        distances[(to.Door, from.Door)] = distance;
                    }
                }

                newDistances[room.Name] = distances;
            }

            foreach (Room room in Rooms.Values)
            {
                room.Distances = newDistances[room.Name];
            }
        }
        public long Part1() 
        {
            long answer = 0;

            ParseInput(input);
            FindDoors();
            CalculateDistances();

            for (int i = 0; i <= 8; i++)
            {
                answer = Dijkstra(Rooms['T'].Recursive);

                Console.WriteLine($"Expansion: {i}, Distance: {answer}");

                if (i < 8)
                    ExpandDistances();
            }

            return answer;

           
        }

        public int Part2()
        {
            int answer = 0;




            return answer;
        }

    }
}
