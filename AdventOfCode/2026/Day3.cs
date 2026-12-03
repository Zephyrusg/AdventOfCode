using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode
{
    internal class Y2026D3
    {
        public static string[] Lines = File.ReadAllLines(".\\2026\\Input\\inputDay3.txt");
        static  HashSet<(int X, int Y)> trees = new();

        public int Part1()
        { 
            int answer = 0;
            int height = Lines.Length;
            int width = Lines[0].Length;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (Lines[y][x] == '#')
                        trees.Add((x, y));
                }
            }

            foreach (var (x, y) in trees)
            {
                int maxDistance = Math.Min(width - x - 1, height - y - 1);

                for (int d = 1; d <= maxDistance; d++)
                {
                    if (trees.Contains((x, y + d)) &&
                        trees.Contains((x + d, y + d)) &&
                        trees.Contains((x + d, y)))
                    {
                        answer++;
                    }
                }
            }

            return answer;


        }

        public int Part2()
        {
        
            int answer = 0;

            foreach (var (x1, y1) in trees)
            {
                foreach (var (x2, y2) in trees)
                {
                    if (x1 == x2 && y1 == y2)
                        continue;

                    int dx = x2 - x1;
                    int dy = y2 - y1;

                    if (trees.Contains((x2 - dy, y2 + dx)) &&
                        trees.Contains((x1 - dy, y1 + dx)))
                    {
                        answer++;
                    }
                }
            }

            return answer / 4;
        }

    }
}
