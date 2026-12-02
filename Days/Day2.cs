using System;
using System.Collections.Generic;
using System.Text;

namespace Days
{
    public class Day2 : ISolution
    {
        private static string Waypoints = "roygbv";

        public string Part1(string[] input)
        {
            var distances = LoadDistances();

            var result = distances[('r', input[0][0])];
            for (var i = 0; i < input[0].Length - 1; i++)
            {
                result += distances[(input[0][i], input[0][i + 1])];
            }

            return result.ToString();
        }

        private static Dictionary<(char, char), int> LoadDistances()
        {
            var distances = new Dictionary<(char, char), int>();
            for (var i = 0; i < Waypoints.Length; i++)
            {
                for (var j = 0; j < Waypoints.Length; j++)
                {
                    var dist = j > i ? j - i : j - i + 6;
                    distances[(Waypoints[i], Waypoints[j])] = dist;
                }
            }

            return distances;
        }

        public string Part2(string[] input)
        {
            var distances = LoadDistances();
            var program = input[0];
            var waypoints = CountWaypoints(program);
            var current = 'r';
            var farthest = FindTheFarthest(current, distances, waypoints);
            var result = farthest.Item2;
            current = farthest.Item1;
            while (true)
            {
                result += (waypoints[farthest.Item1] - 1) * 6;
                waypoints.Remove(current);
                if (waypoints.Count == 0)
                {
                    break;
                }

                farthest = FindTheFarthest(current, distances, waypoints);
                result += farthest.Item2;
                current = farthest.Item1;
            }

            return result.ToString();
        }

        private static Dictionary<char, int> CountWaypoints(string program)
        {
            var result = new Dictionary<char, int>();
            foreach (var waypoint in program)
            {
                if (result.TryGetValue(waypoint, out var value))
                {
                    result[waypoint] = ++value;
                }
                else
                {
                    result.Add(waypoint, 1);
                }
            }

            return result;
        }

        private static (char, int) FindTheFarthest(char current, Dictionary<(char, char), int> distances, Dictionary<char, int> steps)
        {
            return steps
                .Select(x => x.Key)
                .Select(x => (current, x))
                .Select(x => (x.x, distances[x]))
                .MaxBy(x => x.Item2);
        }


    }
}
