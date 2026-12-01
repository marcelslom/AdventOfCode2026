using System;
using System.Collections.Generic;
using System.Text;

namespace Days
{
    public class Day1 : ISolution
    {
        public string Part1(string[] input)
        {
            var occurences = new Dictionary<string, int>();
            foreach (var item in input)
            {
                if (occurences.TryGetValue(item, out var value))
                {
                    occurences[item] = ++value;
                }
                else 
                { 
                    occurences[item] = 1; 
                }
            }

            var result = occurences
                .OrderByDescending(x => x.Value)
                .Take(3)
                .Select(x => x.Key)
                .Select(int.Parse)
                .Aggregate(1, (x, y) => x * y);
            
            return result.ToString();
        }

        public string Part2(string[] input)
        {
            var occurences = new Dictionary<string, int>();
            foreach (var item in input)
            {
                if (occurences.TryGetValue(item, out var value))
                {
                    occurences[item] = ++value;
                }
                else
                {
                    occurences[item] = 1;
                }
            }

            var result = occurences
                .OrderBy(x => x.Value)
                .Take(3)
                .Select(x => x.Key)
                .Select(int.Parse)
                .Aggregate(1, (x, y) => x * y);

            return result.ToString();
        }
    }
}
