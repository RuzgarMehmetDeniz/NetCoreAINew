using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        Console.Write("Text to Image: ");
        string prompt = Console.ReadLine();

        string token = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
        string apiUrl = "https://api.replicate.com/v1/predictions";

        var requestBody = new
        {
            version = "stability-ai/stable-diffusion:db21e45d3f7023abc2a46ee38a23973f6dce16bb082a930b0c49861f96d1e5bf",
            input = new
            {
                prompt = prompt
            }
        };

        string json = JsonSerializer.Serialize(requestBody);

        using var client = new HttpClient();

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);  // Bearer token

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        Console.WriteLine("Image Creating...");
        var response = await client.PostAsync(apiUrl, content);
        string responseContent = await response.Content.ReadAsStringAsync();

        Console.WriteLine("API Response:");
        Console.WriteLine(responseContent);
    }
}
