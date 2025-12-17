using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

class Program
{
    static async Task Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("🤖 Prompt'tan Görsel Üretici V1 - Stability AI");
        Console.Write("Lütfen prompt girin (örn: a wearing sunglasses on a beach): ");
        string prompt = Console.ReadLine();

        string apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");

        // **Yeni Stable Image API endpoint**
        string apiUrl = "https://api.stability.ai/v2beta/stable-image/generate/sd3";

        using var httpClient = new HttpClient();

        // Authorization header (Bearer token)
        httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", apiKey);

        // JSON base64 formatını almak için application/json kabul ediyoruz
        httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

        // Form‑data oluştur
        var formData = new MultipartFormDataContent();

        // **prompt kısmı**
        var promptPart = new StringContent(prompt, Encoding.UTF8);
        promptPart.Headers.ContentDisposition =
            new ContentDispositionHeaderValue("form-data") { Name = "\"prompt\"" };
        formData.Add(promptPart);

        // width parametresi (opsiyonel: 512px)
        var widthPart = new StringContent("512", Encoding.UTF8);
        widthPart.Headers.ContentDisposition =
            new ContentDispositionHeaderValue("form-data") { Name = "\"width\"" };
        formData.Add(widthPart);

        // height parametresi (opsiyonel: 512px)
        var heightPart = new StringContent("512", Encoding.UTF8);
        heightPart.Headers.ContentDisposition =
            new ContentDispositionHeaderValue("form-data") { Name = "\"height\"" };
        formData.Add(heightPart);

        // output format (isteğe bağlı: jpeg veya png)
        var formatPart = new StringContent("jpeg", Encoding.UTF8);
        formatPart.Headers.ContentDisposition =
            new ContentDispositionHeaderValue("form-data") { Name = "\"output_format\"" };
        formData.Add(formatPart);

        // POST isteğini gönderiyoruz
        var response = await httpClient.PostAsync(apiUrl, formData);

        if (!response.IsSuccessStatusCode)
        {
            Console.WriteLine("Hata: " + response.StatusCode);
            Console.WriteLine(await response.Content.ReadAsStringAsync());
            return;
        }

        var responseString = await response.Content.ReadAsStringAsync();
        var responseJson = JsonDocument.Parse(responseString);

        // Yeni API JSON’da base64 alanı “data[0].b64_json”
        string base64Image = responseJson
            .RootElement
            .GetProperty("data")[0]
            .GetProperty("b64_json")
            .GetString();

        byte[] imageBytes = Convert.FromBase64String(base64Image!);
        string fileName = $"generated_{DateTime.Now:yyyyMMdd_HHmmss}.jpg";
        await File.WriteAllBytesAsync(fileName, imageBytes);

        Console.WriteLine($"🎈 Görsel başarıyla oluşturuldu ve kaydedildi: {fileName}");
    }
}
//denemeeeeeasdasdsa