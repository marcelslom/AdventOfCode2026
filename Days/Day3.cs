using System;
using System.Collections.Generic;
using System.Text;

namespace Days
{
    public class Day3 : ISolution
    {
        public string Part1(string[] input)
        {
            var map = input
                .Select(x => x.Select(xx => xx == '#').ToArray())
                .ToArray();

            var counter = 0;

            for (var y = 0; y < map.Length - 1; y++)
            {
                for (var x = 0; x < map[y].Length - 1; x++)
                {
                    if (!map[y][x])
                    {
                        continue;
                    }

                    for (var x1 = x + 1; x1 < map[y].Length; x1++)
                    {
                        var newY = y + x1 - x;
                        if (newY >= map.Length)
                        {
                            continue;
                        }

                        if (map[y][x1] && map[newY][x1] && map[newY][x])
                        {
                            counter++;
                        }
                    }              
                }
            }

            return counter.ToString();
        }

        public string Part2(string[] input)
        {
            var map = input
                .Select(x => x.Select(xx => xx == '#').ToArray())
                .ToArray();

            var counter = 0;

            for (var y = 0; y < map.Length - 1; y++)
            {
                for (var x = 0; x < map[y].Length - 1; x++)
                {
                    if (!map[y][x])
                    {
                        continue;
                    }

                    for (var vectorX = 1; vectorX < map[y].Length - x; vectorX++)
                    {
                        for(var vectorY = 0; vectorY < map.Length - y; vectorY++)
                        {
                            if (CheckSquare(map, x, y, vectorX, vectorY))
                            {
                                counter++;
                            }
                        }
                    }
                }
            }

            return counter.ToString();
        }

        private bool CheckSquare(bool[][] map, int x, int y, int vectorX, int vectorY)
        {
            x += vectorX;
            y += vectorY;
            if(y < 0 || x < 0 || y >= map.Length || x >= map[y].Length  || !map[y][x])
            {
                return false;
            }

            x -= vectorY;
            y += vectorX;
            if (y < 0 || x < 0 || y >= map.Length || x >= map[y].Length || !map[y][x])
            {
                return false;
            }

            x -= vectorX;
            y -= vectorY;
            if (y < 0 || x < 0 || y >= map.Length || x >= map[y].Length || !map[y][x])
            {
                return false;
            }

            return true;
        }
    }
}
