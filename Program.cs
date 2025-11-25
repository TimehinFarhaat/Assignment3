
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Threading.Tasks;

public class Program
{
    
    private static readonly HttpClient httpClient = new HttpClient();
  
    public static async Task Main()
    {
       
        var stopwatch = Stopwatch.StartNew();

        try
        {
            var apiEndpoints = new List<string>
            {
                "https://maps.googleapis.com/maps/api/js",
                "https://freeapi.miniprojectideas.com/api/BigBasket/GetAllProducts"

            };

            var downloadTasks = new List<Task<string>>();
            foreach (var url in apiEndpoints)
            {
                downloadTasks.Add(DownloadApiDataAsync(url));
            }

          
            string[] results = await Task.WhenAll(downloadTasks);

            stopwatch.Stop();

            Console.WriteLine($"\n--- Results ---");
            Console.WriteLine($"All downloads completed in {stopwatch.ElapsedMilliseconds}ms.");

            // Process the results once all tasks are finished
            for (int i = 0; i < results.Length; i++)
            {
                Console.WriteLine($"\nResult {i + 1} (Snippet): {results[i].Substring(0, Math.Min(results[i].Length, 150))}...");
            }
        }
        catch (HttpRequestException error)
        {
            Console.WriteLine($"\nError when accessing the API: {error.Message}");
            Console.WriteLine($"\nError when accessing the API: {error.Message}");
            Console.WriteLine("Make sure the URLs start with http:// or https:// ");
        }
        catch (Exception error)
        {
            Console.WriteLine($"\nUnexpected error occurred: {error.Message}");
        }
    }

 
    private static async Task<string> DownloadApiDataAsync(string url)
    {
        Console.WriteLine($"\tStarting download for: {url}");

        HttpResponseMessage response = await httpClient.GetAsync(url);

        response.EnsureSuccessStatusCode();

        string data = await response.Content.ReadAsStringAsync();

        Console.WriteLine($"\tFinished download for: {url}");
        return data;
    }
}
