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

        public string GetTop()
        {
            return GetSides()[0];
        }

        public string GetBottom()
        {
            return GetSides()[2];
        }

        public string GetLeft()
        {
            return GetSides()[4];
        }

        public string GetRight()
        {
            return GetSides()[6];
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
                int id = int.Parse(line.Replace("Tile ", "").Replace(":", ""));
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

        static char[,] Rotate(char[,] data)
        {
            int size = data.GetLength(0);
            char[,] rotated = new char[size, size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    rotated[x, size - 1 - y] = data[y, x];
                }
            }

            return rotated;
        }

        static char[,] Flip(char[,] data)
        {
            int size = data.GetLength(0);
            char[,] flipped = new char[size, size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    flipped[y, size - 1 - x] = data[y, x];
                }
            }

            return flipped;
        }
        static List<char[,]> GetOrientations(char[,] data)
        {
            var orientations = new List<char[,]>();

            var current = data;

            for (int i = 0; i < 4; i++)
            {
                orientations.Add(current);
                current = Rotate(current);
            }

            current = Flip(data);

            for (int i = 0; i < 4; i++)
            {
                orientations.Add(current);
                current = Rotate(current);
            }

            return orientations;
        }

        static bool IsOuterSide(string side, int tileId)
        {
            foreach (var tile in Tiles)
            {
                if (tile.Id == tileId)
                    continue;

                if (tile.GetSides().Contains(side))
                    return false;
            }

            return true;
        }

        static ImageTile FindTile(string top, string left, HashSet<int> usedTiles)
        {
            foreach (var tile in Tiles)
            {
                if (usedTiles.Contains(tile.Id))
                    continue;

                foreach (var orientation in GetOrientations(tile.Data))
                {
                    var candidate = new ImageTile(tile.Id, orientation);

                    if (top != null && candidate.GetTop() != top)
                        continue;

                    if (left != null && candidate.GetLeft() != left)
                        continue;

                    return candidate;
                }
            }

            throw new Exception("No matching tile found");
        }

        static char[,] BuildImage(ImageTile[,] grid)
        {
            int size = grid.GetLength(0);
            int tileSize = 8;

            char[,] image = new char[size * tileSize, size * tileSize];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    var tile = grid[y, x];

                    for (int ty = 0; ty < tileSize; ty++)
                    {
                        for (int tx = 0; tx < tileSize; tx++)
                        {
                            image[y * tileSize + ty, x * tileSize + tx] =
                                tile.Data[ty + 1, tx + 1];
                        }
                    }
                }
            }

            return image;
        }

        static bool IsSeaMonster(char[,] image, int y, int x)
        {
            for (int my = 0; my < 3; my++)
            {
                for (int mx = 0; mx < 20; mx++)
                {
                    if (SeaMonster[my][mx] == '#' &&
                        image[y + my, x + mx] != '#')
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        static HashSet<(int Y, int X)> FindSeaMonsters(char[,] image)
        {
            HashSet<(int Y, int X)> monsterPixels = new();

            int size = image.GetLength(0);

            for (int y = 0; y <= size - 3; y++)
            {
                for (int x = 0; x <= size - 20; x++)
                {
                    if (IsSeaMonster(image, y, x))
                    {
                        for (int my = 0; my < 3; my++)
                        {
                            for (int mx = 0; mx < 20; mx++)
                            {
                                if (SeaMonster[my][mx] == '#')
                                    monsterPixels.Add((y + my, x + mx));
                            }
                        }
                    }
                }
            }

            return monsterPixels;
        }

        public static string[] Lines = File.ReadAllLines(".\\2020\\Input\\inputDay20.txt");
        static int Height = Lines.Count();
        static int Width = Lines[0].Length;

        static List<ImageTile> Tiles = ParseTiles();
        static List<ImageTile> CornerTiles = new();
        public long Part1() 
        {
            long answer = 1;

            CornerTiles.Clear();

            foreach (var tile in Tiles)
            {
                int matchingSides = 0;
                var sides = tile.GetSides();

                for (int i = 0; i < sides.Count; i += 2)
                {
                    foreach (var otherTile in Tiles)
                    {
                        if (tile.Id == otherTile.Id)
                            continue;

                        if (otherTile.GetSides().Contains(sides[i]))
                        {
                            matchingSides++;
                            break;
                        }
                    }
                }

                if (matchingSides == 2)
                {
                    CornerTiles.Add(tile);
                    answer *= tile.Id;
                }
            }

            return answer;
        }

        static string[] SeaMonster =
        {
            "                  # ",
            "#    ##    ##    ###",
            " #  #  #  #  #  #   "
        };

        public int Part2()
        {
            int answer = 0;
            int size = (int)Math.Sqrt(Tiles.Count);
            ImageTile[,] grid = new ImageTile[size, size];

            var corner = CornerTiles[0];

            foreach (var orientation in GetOrientations(corner.Data))
            {
                var tile = new ImageTile(corner.Id, orientation);

                if (IsOuterSide(tile.GetTop(), tile.Id) &&
                    IsOuterSide(tile.GetLeft(), tile.Id))
                {
                    grid[0, 0] = tile;
                    break;
                }
            }

            HashSet<int> usedTiles = new();
            usedTiles.Add(grid[0, 0].Id);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    if (x == 0 && y == 0)
                        continue;

                    string top = null;
                    string left = null;

                    if (y > 0)
                        top = grid[y - 1, x].GetBottom();

                    if (x > 0)
                        left = grid[y, x - 1].GetRight();

                    var tile = FindTile(top, left, usedTiles);

                    grid[y, x] = tile;
                    usedTiles.Add(tile.Id);
                }
            }

            var image = BuildImage(grid);

            int totalHashes = 0;

            foreach (char pixel in image)
            {
                if (pixel == '#')
                    totalHashes++;
            }

            foreach (var orientation in GetOrientations(image))
            {
                var monsterPixels = FindSeaMonsters(orientation);

                if (monsterPixels.Count > 0)
                {
                    answer = totalHashes - monsterPixels.Count;
                    break;
                }
            }

            return answer;
        }

    }
}
