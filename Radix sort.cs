using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp32
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataGenerator.GenerateTestData();
            var results = new List<MeasurementResult>();
            for (int size = 100; size <= 10000; size += 200)
            {
                Console.WriteLine($"Testing size: {size}");
                int[] array = DataLoader.LoadArray($"data_array_{size}.txt");
                List<int> list = DataLoader.LoadList($"data_list_{size}.txt");
                var arrayResult = RadixSort.MeasureSort(array.ToArray(), "Array");
                results.Add(arrayResult);
                var listResult = RadixSort.MeasureSort(list.ToList(), "List");
                results.Add(listResult);
            }
            SaveResultsToCSV(results, "radix_sort_results.csv");
            Console.WriteLine("\nTesting completed! Results saved to radix_sort_results.csv");
        }

        static void SaveResultsToCSV(List<MeasurementResult> results, string filename)
        {
            using (var writer = new StreamWriter(filename))
            {
                writer.WriteLine("DataType,Size,Time(ms),Iterations");
                foreach (var result in results)
                {
                    writer.WriteLine($"{result.DataType};{result.Size};{result.TimeMs};{result.Iterations}");
                }
            }
        }
    }

    public static class RadixSort
    {
        public static MeasurementResult MeasureSort(int[] array, string dataType)
        {
            var stopwatch = Stopwatch.StartNew();
            long iterations = Sort(array);
            stopwatch.Stop();
            return new MeasurementResult
            {
                DataType = dataType,
                Size = array.Length,
                TimeMs = stopwatch.Elapsed.TotalMilliseconds,
                Iterations = iterations
            };
        }

        public static MeasurementResult MeasureSort(List<int> list, string dataType)
        {
            var array = list.ToArray();
            var stopwatch = Stopwatch.StartNew();
            long iterations = Sort(array);
            stopwatch.Stop();
            return new MeasurementResult
            {
                DataType = dataType,
                Size = array.Length,
                TimeMs = stopwatch.Elapsed.TotalMilliseconds,
                Iterations = iterations
            };
        }

        public static long Sort(int[] arr)
        {
            long iterations = 0;
            if (arr.Length == 0)
                return iterations;
            int max = arr.Max();
            for (int exp = 1; max / exp > 0; exp *= 10)
            {
                iterations += CountingSortByDigit(arr, exp);
            }
            return iterations;
        }

        private static long CountingSortByDigit(int[] arr, int exp)
        {
            long iterations = 0;
            int n = arr.Length;
            int[] output = new int[n];
            int[] count = new int[10];
            for (int i = 0; i < n; i++)
            {
                int digit = (arr[i] / exp) % 10;
                count[digit]++;
                iterations++;
            }
            for (int i = 1; i < 10; i++)
            {
                count[i] += count[i - 1];
                iterations++;
            }
            for (int i = n - 1; i >= 0; i--)
            {
                int digit = (arr[i] / exp) % 10;
                output[count[digit] - 1] = arr[i];
                count[digit]--;
                iterations++;
            }
            for (int i = 0; i < n; i++)
            {
                arr[i] = output[i];
                iterations++;
            }
            return iterations;
        }
    }

    public class MeasurementResult
    {
        public string DataType { get; set; }
        public int Size { get; set; }
        public double TimeMs { get; set; }
        public long Iterations { get; set; }
    }

    public static class DataGenerator
    {
        private static Random random = new Random();
        public static void GenerateTestData()
        {
            for (int size = 100; size <= 10000; size += 200)
            {
                GenerateArrayData(size);
                GenerateListData(size);
            }
        }

        private static void GenerateArrayData(int size)
        {
            int[] data = new int[size];
            for (int i = 0; i < size; i++)
            {
                data[i] = random.Next(1, 1000000);
            }
            File.WriteAllLines($"data_array_{size}.txt", data.Select(x => x.ToString()));
        }

        private static void GenerateListData(int size)
        {
            List<int> data = new List<int>();
            for (int i = 0; i < size; i++)
            {
                data.Add(random.Next(1, 1000000));
            }
            File.WriteAllLines($"data_list_{size}.txt", data.Select(x => x.ToString()));
        }
    }

    public static class DataLoader
    {
        public static int[] LoadArray(string filename)
        {
            return File.ReadAllLines(filename)
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Select(int.Parse)
                .ToArray();
        }

        public static List<int> LoadList(string filename)
        {
            return File.ReadAllLines(filename)
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Select(int.Parse)
                .ToList();
        }
    }
}
    

