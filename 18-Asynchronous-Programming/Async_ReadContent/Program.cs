using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Async_ReadContent
{
    class Program
    {
        static async Task Main(string[] args)
        {
            string content = await ReadContentAsync("https://jsonplaceholder.typicode.com/posts/1");
            Console.WriteLine(content);
        }

        static async Task<string> ReadContentAsync(string url)
        {
            var client = new HttpClient();

            var content = await client.GetStringAsync(url);

            return content;
        }
    }
}