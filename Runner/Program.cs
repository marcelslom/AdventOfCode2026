using Days;

namespace Runner
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var daysAssembly = typeof(ISolution).Assembly;
            var day = daysAssembly
                .GetTypes()
                .Where(x => x.Name.StartsWith("Day"))
                .Select(x => new { Type = x, Number = int.Parse(x.Name.Replace("Day", string.Empty)) })
                .OrderByDescending(x => x.Number)
                .First();

            var instance = (ISolution)Activator.CreateInstance(day.Type);

            Console.WriteLine($"Running day {day.Number}...");
            var filename = args[1] == "example" ? "example.txt" : "input.txt";
            var part = args[0];

            if (part == "part1")
            {
                Run(filename, instance.Part1, 1);
            }
            else
            {
                Run(filename, instance.Part2, 2);
            }
        }

        private static void Run(string filename, Func<string[], string> func, int partNumber)
        {
            var input = File.ReadLines(filename).ToArray();
            try
            {
                var solution = func(input);
                Console.WriteLine($"Part {partNumber}: {solution}");
            }
            catch (NotImplementedException)
            {
                Console.WriteLine($"Part {partNumber} is not implemented.");
            }
        }
    }
}
