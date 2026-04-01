using System;
using System.Linq;
using System.Threading.Tasks;

namespace ArrayTask
{
    class Program
    {
        static async Task Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            int[] numbers = new int[20];
            Random rnd = new Random();
            for (int i = 0; i < numbers.Length; i++)
                numbers[i] = rnd.Next(1, 101); 

            Console.WriteLine("Колекція:");
            Console.WriteLine(string.Join(", ", numbers));
            Console.WriteLine();

            Task<int> minTask = Task.Run(() => numbers.Min());
            Task<int> maxTask = Task.Run(() => numbers.Max());
            Task<double> averageTask = Task.Run(() => numbers.Average());
            Task<int> sumTask = Task.Run(() => numbers.Sum());
            await Task.WhenAll(minTask, maxTask, averageTask, sumTask);
            int min = minTask.Result;
            int max = maxTask.Result;
            double average = averageTask.Result;
            int sum = sumTask.Result;

            Console.WriteLine($"Мінімальне значення: {min}");
            Console.WriteLine($"Максимальне значення: {max}");
            Console.WriteLine($"Середнє арифметичне: {average:F2}");
            Console.WriteLine($"Сума всіх елементів: {sum}");
        }
    }
}