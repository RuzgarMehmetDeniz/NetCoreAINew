using System.Net.Http.Headers;
using System.Text;

class Program
{
    static async Task Main(string[] args)
    {
        string subscriptionKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
        string region = "westeurope";
        string tokenEndpoint = $"https://{region}.api.cognitive.microsoft.com/sts/v1.0/issuetoken";

        var token = await GetTokenAsync(subscriptionKey, tokenEndpoint);
        string userText = "Merhaba arkadaşlar, bu bir deneme mesajıdır. Amacımız Microsoft Azure kullanarak metni sese dönüştürmektir. Umarım başarılı olabiliriz";
        await SynthesizeSpeechAsync(token, region, userText);
    }

    static async Task<string> GetTokenAsync(string key, string endPoint)
    {
        using var client = new HttpClient();

        client.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", key);
        var response = await client.PostAsync(endPoint, null);
        return await response.Content.ReadAsStringAsync();
    }

    static async Task SynthesizeSpeechAsync(string token, string region, string text)
    {
        using var client = new HttpClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        client.DefaultRequestHeaders.Add("User-Agent", "AzureTTSClient");
        client.DefaultRequestHeaders.Add("X-Microsoft-OutputFormat", "riff-16khz-16bit-mono-pcm");

        // Düzgün SSML formatı (xmlns eklendi)
        string ssml = $@"
<speak version='1.0' xmlns='http://www.w3.org/2001/10/synthesis' xml:lang='en-US'>
    <voice xml:lang='tr-TR' name='tr-TR-AhmetNeural'>
        {text}
    </voice>
</speak>";

        var content = new StringContent(ssml, Encoding.UTF8, "application/ssml+xml");
        var result = await client.PostAsync($"https://{region}.tts.speech.microsoft.com/cognitiveservices/v1", content);

        if (result.IsSuccessStatusCode)
        {
            var audioBytes = await result.Content.ReadAsByteArrayAsync();
            File.WriteAllBytes("output2.wav", audioBytes);
            Console.WriteLine("Ses dosyası oluşturuldu: output.wav");
        }
        else
        {
            // Hatalı isteklerde ayrıntı görmek için
            Console.WriteLine("Hata: " + result.StatusCode);
            Console.WriteLine(await result.Content.ReadAsStringAsync());
        }
    }
}
