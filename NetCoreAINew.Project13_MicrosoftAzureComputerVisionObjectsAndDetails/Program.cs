using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        string imagePath = "C:\\Users\\Acer\\OneDrive\\Masaüstü\\02.jpg";
        string subscriptionKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
        string endpoint = "";

        string apiUrl = $"{endpoint}/vision/v3.2/analyze";

  
        string requestParameters = "visualFeatures=Description,Objects&language=en";
        string uri = apiUrl + "?" + requestParameters;

        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Görsel dosyası bulunamadı: " + imagePath);
            return;
        }

        byte[] imageBytes = await File.ReadAllBytesAsync(imagePath);

        using (HttpClient client = new HttpClient())
        using (ByteArrayContent content = new ByteArrayContent(imageBytes))
        {
            client.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", subscriptionKey);
            content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");

            HttpResponseMessage response = await client.PostAsync(uri, content);
            string result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine("Bir hata oluştu!");
                Console.WriteLine($"Status {response.StatusCode}");
                Console.WriteLine("Yanıt: " + result);
                return;
            }

            JsonDocument json = JsonDocument.Parse(result);
            JsonElement root = json.RootElement;

            if (root.TryGetProperty("description", out JsonElement description))
            {
                if (description.TryGetProperty("captions", out JsonElement captions) && captions.GetArrayLength() > 0)
                {
                    var text = captions[0].GetProperty("text").GetString();
                    var confidence = captions[0].GetProperty("confidence").GetDouble();
                    Console.WriteLine($"Caption: {text} (Güven : %{confidence * 100:0.00})");
                }
                else
                {
                    Console.WriteLine("Caption bulunamadı.");
                }
            }

            if (root.TryGetProperty("objects", out JsonElement objects) && objects.GetArrayLength() > 0)
            {
                Console.WriteLine("\nNesneler:");
                foreach (var obj in objects.EnumerateArray())
                {
                    string name = obj.GetProperty("object").GetString();
                    double conf = obj.GetProperty("confidence").GetDouble();

                
                    Console.WriteLine($"Nesne: {name} (Güven : %{conf * 100:0.00})");
                }
            }
            else
            {
                Console.WriteLine("\nNesne bulunamadı.");
            }
        }
    }
}
