using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode
{

    class ImageTile
    {
        public int Id { get; }
        public char[,] Data { get; } // 10x10

        public ImageTile(int id, char[,] data)
        {
            Id = id;
            Data = data;
        }

        // Returns 8 strings: top, top^R, bottom, bottom^R, left, left^R, right, right^R
        public List<string> GetSides()
        {
            var sides = new List<string>(8);

            string top = "";
            string bottom = "";
            string left = "";
            string right = "";

            for (int x = 0; x < 10; x++)
            {
                top += Data[0, x];
                bottom += Data[9, x];
                left += Data[x, 0];
                right += Data[x, 9];
            }

            sides.Add(top);
            sides.Add(Reverse(top));
            sides.Add(bottom);
            sides.Add(Reverse(bottom));
            sides.Add(left);
            sides.Add(Reverse(left));
            sides.Add(right);
            sides.Add(Reverse(right));

            return sides;
        }

        public static string Reverse(string s)
        {
            var arr = s.ToCharArray();
            Array.Reverse(arr);
            return new string(arr);
        }
    }
           

    internal class Y2020D20
    {

        static List<ImageTile> ParseTiles()
        {
            var tiles = new List<ImageTile>();

         
            int idx = 0;

            while (idx < Lines.Length)
            {
                var line = Lines[idx].Trim();
                if (string.IsNullOrEmpty(line))
                {
                    idx++;
                    continue;
                }

                if (!line.StartsWith("Tile"))
                    throw new InvalidOperationException($"Expected 'Tile' header at line {idx + 1}");

                // "Tile 2311:"
                int id = int.Parse(line.Split(' ', ':', StringSplitOptions.RemoveEmptyEntries)[1]);
                idx++;

                var data = new char[10, 10];
                for (int r = 0; r < 10; r++, idx++)
                {
                    var row = Lines[idx];
                    for (int c = 0; c < 10; c++)
                    {
                        data[r, c] = row[c];
                    }
                }

                // Optional blank line after each tile
                if (idx < Lines.Length && string.IsNullOrWhiteSpace(Lines[idx])) idx++;

                tiles.Add(new ImageTile(id, data));
            }

            return tiles;
        }


        public static string[] Lines = File.ReadAllLines(".\\2020\\Input\\inputDay20.txt");
        static int Height = Lines.Count();
        static int Width = Lines[0].Length;
        public int Part1() 
        {
            var tiles = ParseTiles();
            int answer = 0;

       


            return answer;
        }

        public int Part2()
        {
            var tiles = ParseTiles();
            int answer = 0;




            return answer;
        }

    }
}
