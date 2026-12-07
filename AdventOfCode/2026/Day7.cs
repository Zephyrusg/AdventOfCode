using AdventOfCode._2015;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode
{
    internal class Y2026D7
    {
        public static string[] Lines = File.ReadAllLines(".\\2026\\Input\\inputDay7.txt");
        static Dictionary<string, (int X, int Y)> Locations = new();
        static List<string[]> Instructions = new();

        static void ParseInput()
        {
            foreach (var line in Lines)
            {
                var parts = line.Split(' ');

                if (parts[2] == "at")
                {
                    var coordinates = parts[3].Split(',');

                    Locations[parts[0]] = (
                        int.Parse(coordinates[0]),
                        int.Parse(coordinates[1])
                    );
                }
                else
                {
                    Instructions.Add(parts);
                }
            }
        }

        static string FindLocation(string target)
        {
            while (!Locations.ContainsKey(target))
            {
                bool progress = false;

                for (int i = 0; i < Instructions.Count; i++)
                {
                    var instruction = Instructions[i];
                    string name = instruction[0];

                    if (instruction[2] == "between")
                    {
                        string first = instruction[3];
                        string second = instruction[5];

                        if (Locations.ContainsKey(first) &&
                            Locations.ContainsKey(second))
                        {
                            var a = Locations[first];
                            var b = Locations[second];

                            Locations[name] = (
                                (a.X + b.X) / 2,
                                (a.Y + b.Y) / 2
                            );
                        }
                        else if (Locations.ContainsKey(name) &&
                                 Locations.ContainsKey(first))
                        {
                            var middle = Locations[name];
                            var a = Locations[first];

                            Locations[second] = (
                                2 * middle.X - a.X,
                                2 * middle.Y - a.Y
                            );
                        }
                        else if (Locations.ContainsKey(name) &&
                                 Locations.ContainsKey(second))
                        {
                            var middle = Locations[name];
                            var b = Locations[second];

                            Locations[first] = (
                                2 * middle.X - b.X,
                                2 * middle.Y - b.Y
                            );
                        }
                        else
                            continue;
                    }
                    else
                    {
                        string origin = instruction[4];
                        var offset = instruction[2].Split(',');

                        int offsetX = int.Parse(offset[0]);
                        int offsetY = int.Parse(offset[1]);

                        if (Locations.ContainsKey(origin))
                        {
                            var point = Locations[origin];

                            Locations[name] = (
                                point.X + offsetX,
                                point.Y + offsetY
                            );
                        }
                        else if (Locations.ContainsKey(name))
                        {
                            var point = Locations[name];

                            Locations[origin] = (
                                point.X - offsetX,
                                point.Y - offsetY
                            );
                        }
                        else
                            continue;
                    }

                    Instructions.RemoveAt(i);
                    i--;
                    progress = true;
                }



                if (!progress)
                { 
                    return SolveEquations(target);  
                }
            }

            return $"{Locations[target].X},{Locations[target].Y}";
        }

        static void GaussianElimination(
    double[,] matrix,
    int rows,
    int columns)
        {
            const double epsilon = 0.00000001;

            int pivotRow = 0;

            for (int col = 0; col < columns && pivotRow < rows; col++)
            {
                int bestRow = pivotRow;

                // Find the best pivot
                for (int row = pivotRow + 1; row < rows; row++)
                {
                    if (Math.Abs(matrix[row, col]) >
                        Math.Abs(matrix[bestRow, col]))
                    {
                        bestRow = row;
                    }
                }

                // Skip columns without a pivot
                if (Math.Abs(matrix[bestRow, col]) < epsilon)
                    continue;

                // Swap rows
                for (int j = 0; j < columns + 2; j++)
                {
                    (matrix[pivotRow, j], matrix[bestRow, j]) =
                        (matrix[bestRow, j], matrix[pivotRow, j]);
                }

                // Normalize pivot row
                double pivot = matrix[pivotRow, col];

                for (int j = col; j < columns + 2; j++)
                {
                    matrix[pivotRow, j] /= pivot;
                }

                // Eliminate this column from all other rows
                for (int row = 0; row < rows; row++)
                {
                    if (row == pivotRow)
                        continue;

                    double factor = matrix[row, col];

                    if (Math.Abs(factor) < epsilon)
                        continue;

                    for (int j = col; j < columns + 2; j++)
                    {
                        matrix[row, j] -= factor * matrix[pivotRow, j];
                    }
                }

                pivotRow++;
            }
        }

        static void AddCoefficient(double[,] matrix, Dictionary<string, int> indexes, int row, string name, int coefficient)
        {   
            int columns = indexes.Count;

            if (Locations.ContainsKey(name))
            {
                var location = Locations[name];

                matrix[row, columns] -= coefficient * location.X;
                matrix[row, columns + 1] -= coefficient * location.Y;
            }
            else
            {
                matrix[row, indexes[name]] += coefficient;
            }
        }
        static string SolveEquations(string target)
        {
            Dictionary<string, int> indexes = new();

            foreach (var instruction in Instructions)
            {
                AddLocation(instruction[0]);

                if (instruction[2] == "between")
                {
                    AddLocation(instruction[3]);
                    AddLocation(instruction[5]);
                }
                else
                {
                    AddLocation(instruction[4]);
                }
            }

            void AddLocation(string name)
            {
                if (!Locations.ContainsKey(name) &&
                    !indexes.ContainsKey(name))
                {
                    indexes.Add(name, indexes.Count);
                }
            }

            int columns = indexes.Count;
            int rows = Instructions.Count;

            double[,] matrix = new double[rows, columns + 2];

            for (int i = 0; i < rows; i++)
            {
                var instruction = Instructions[i];

                if (instruction[2] == "between")
                {
                    AddCoefficient(matrix, indexes, i, instruction[0], 2);
                    AddCoefficient(matrix, indexes, i, instruction[3], -1);
                    AddCoefficient(matrix, indexes, i, instruction[5], -1);
                }
                else
                {
                    var offset = instruction[2].Split(',');

                    matrix[i, columns] = int.Parse(offset[0]);
                    matrix[i, columns + 1] = int.Parse(offset[1]);

                    AddCoefficient(matrix, indexes, i, instruction[0], 1);
                    AddCoefficient(matrix, indexes, i, instruction[4], -1);
                }
            }

            GaussianElimination(matrix, rows, columns);

            int targetColumn = indexes[target];

            const double epsilon = 0.00000001;

            for (int row = 0; row < rows; row++)
            {
                if (Math.Abs(matrix[row, targetColumn]) < epsilon)
                    continue;

                bool solved = true;

                for (int col = 0; col < columns; col++)
                {
                    if (col != targetColumn &&
                        Math.Abs(matrix[row, col]) > epsilon)
                    {
                        solved = false;
                        break;
                    }
                }

                if (solved)
                {
                    int x = (int)Math.Round(
                        matrix[row, columns] / matrix[row, targetColumn]);

                    int y = (int)Math.Round(
                        matrix[row, columns + 1] / matrix[row, targetColumn]);

                    Locations[target] = (x, y);

                    return $"{x},{y}";
                }
            }

            throw new Exception($"Unable to solve {target}");
        }
        public string Part1()
        {
            ParseInput();
            return FindLocation("SHOVEL");
        }

        public string Part2()
        {
            return FindLocation("X");
        }

        

    }
}
