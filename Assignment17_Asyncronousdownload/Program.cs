using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
       
        var urls = new List<string>
        {
            "https://www.google.com",
            "https://www.microsoft.com",
            "https://www.github.com"
            
        };

        var httpClient = new HttpClient();
        var stopwatch = Stopwatch.StartNew();

        
        var downloadTasks = new List<Task<string>>();
        foreach (var url in urls)
        {
            downloadTasks.Add(Task.Run(async () =>
            {
                Console.WriteLine($"Starting download: {url}");
                var content = await httpClient.GetStringAsync(url);
                Console.WriteLine($"Finished download: {url}");
                return content;
            }));
        }

        
        var results = await Task.WhenAll(downloadTasks);

        stopwatch.Stop();

        
        Console.WriteLine($"\nAll downloads completed in {stopwatch.ElapsedMilliseconds} ms.");
    }
}
