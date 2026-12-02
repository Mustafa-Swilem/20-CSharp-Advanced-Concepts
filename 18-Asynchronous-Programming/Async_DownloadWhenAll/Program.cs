using System;
using System.Net;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Starting tasks...");

        Task task1 = DownloadAndPrintAsync("https://www.google.com");
        Console.WriteLine("Task 1 started...");

        Task task2 = DownloadAndPrintAsync("https://www.microsoft.com");
        Console.WriteLine("Task 2 started...");

        Task task3 = DownloadAndPrintAsync("https://github.com");
        Console.WriteLine("Task 3 started...\n");

        await Task.WhenAll(task1, task2, task3);

        Console.WriteLine("\nDone, all tasks finished execution.");
        Console.ReadKey();
    }

    static async Task DownloadAndPrintAsync(string url)
    {
        string content;

        using (WebClient client = new WebClient())
        {
            client.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64)");

            await Task.Delay(100);

            content = await client.DownloadStringTaskAsync(url);
        }

        Console.WriteLine($"{url}: {content.Length} characters downloaded");
    }
}