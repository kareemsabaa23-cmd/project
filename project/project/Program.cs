namespace project
{
    class Program
    {
        static void Main()
        {
            double[] data = {
            115, 182, 191, 31, 196, 1099, 5, 172, 10, 179, 83, 21,
            20, 21, 186, 177, 195, 193, 188, 199, 62, 109, 105, 183, 110
        };

            Array.Sort(data);

            double q1 = GetPercentile(data, 25);
            double q3 = GetPercentile(data, 75);
            double iqr = q3 - q1;

            double lower = q1 - 1.5 * iqr;
            double upper = q3 + 1.5 * iqr;

            Console.WriteLine($"Lower Bound = {lower}");
            Console.WriteLine($"Upper Bound = {upper}");

            Console.WriteLine("\nOutliers:");
            foreach (var x in data)
            {
                if (x < lower || x > upper)
                    Console.WriteLine(x);
            }
        }

        static double GetPercentile(double[] sortedData, double percentile)
        {
            double index = (percentile / 100.0) * (sortedData.Length - 1);
            int lower = (int)Math.Floor(index);
            int upper = (int)Math.Ceiling(index);

            if (lower == upper)
                return sortedData[lower];

            return sortedData[lower] + (index - lower) * (sortedData[upper] - sortedData[lower]);
        }
    }
}
