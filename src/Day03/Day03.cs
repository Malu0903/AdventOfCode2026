using System.ComponentModel;
using System.Drawing;

namespace AdventOfCode2026.Day03;

internal class Day03
{
    internal static void Solve()
    {
        string[] map = File.ReadAllLines("Day03/input.txt");
        char[,] forest = new char[map.Length, map[0].Length];
        int squares = 0; 

        for (int x = 0; x < map.Length; x++)
        {
            for (int y = 0; y < map[0].Length; y++)
            {
                forest[x, y] = map[x][y];
            }
        }
        //Part1
        for (int x = 0; x < map.Length; x++)
        {
            for (int y = 0; y < map[0].Length; y++)
            {
                if (forest[x, y] != '#') continue;

                for (int between = 1; x + between < map.Length && y + between < map[0].Length; between++)
                {
                    if (forest[x, y + between] == '#' && forest[x + between, y] == '#' && forest[x + between, y + between] == '#')
                    {
                        squares++;
                    }
                }
            }
        }
        Console.WriteLine(squares);

        //Part 2
        var trees = new List<(int x, int y)>();
        int rotatedSquares = 0;

        for (int x = 0; x < map.Length; x++)
        {
            for (int y = 0; y < map[0].Length; y++)
            {
                if (forest[x, y] == '#')
                {
                    trees.Add((x, y));
                }
            }
        }

        for (int i = 0; i < trees.Count; i++)
        {
            var (x1, y1) = trees[i];

            for (int j = 0; j < trees.Count; j++)
            {
                if (i == j) continue;
                var (x2, y2) = trees[j];

                int distancex = x2 - x1;
                int distancey = y2 - y1;

                var (x3, y3) = (x2 - distancey, y2 + distancex);
                var (x4, y4) = (x1 - distancey, y1 + distancex);

                if (x3 >= 0 && x3 < map.Length && y3 >= 0 && y3 < map[0].Length && x4 >= 0 && x4 < map.Length && y4 >= 0 && y4 < map[0].Length && forest[x3, y3] == '#' && forest[x4, y4] == '#')
                {
                    rotatedSquares++;
                }
            }
        }
        Console.WriteLine(rotatedSquares / 4);
    }
}
