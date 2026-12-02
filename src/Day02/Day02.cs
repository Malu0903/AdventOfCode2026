using System.ComponentModel;

namespace AdventOfCode2026.Day02;

internal class Day02
{
    private static char[] program;

    internal static void Solve()
    {
        program = File.ReadAllText("Day02/input.txt").Trim().ToCharArray();
        char[] pattern = ['r', 'o', 'y', 'g', 'b', 'v'];
        int sum = 0;
        int oldPositon = 0;
        int newPositon = 0;

       //Sort(); // Part 2

        for (int i = 0; i < program.Length; i++)
        {        
            newPositon++;
            char waypoint = program[i];
            while (pattern[newPositon % pattern.Length] != waypoint)
            {
                newPositon++;
            }
            sum = sum + (newPositon - oldPositon);
            oldPositon = newPositon;
        }
        Console.WriteLine(sum);
    }

    internal static void Sort()
    {
        Array.Sort(program, new WaypointComparer());

    }

}

