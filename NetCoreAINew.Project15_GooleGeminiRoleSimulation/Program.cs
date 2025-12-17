using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

class Program
{
    static async Task Main(string[] args)
    {
        string apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
        string model = "gemini-2.5-flash";
        string endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={apiKey}";

        Console.WriteLine("Rolünüzü Seçin");
        Console.WriteLine("1-Psikolog");
        Console.WriteLine("2-Maç Yorumcusu");
        Console.WriteLine("3-Finansal Yatırım Uzmanı");
        Console.WriteLine("4-Tarihçi");
        Console.WriteLine("5-Turist Rehberi");
        Console.WriteLine();

        Console.Write("Seçiminiz: ");
        string roleChoice = Console.ReadLine();

        string rolePromt = roleChoice switch
        {
            "1" => "Sen bir psikologsun. İnsanlara duygusal destek ve rehberlik sağlıyorsun.",
            "2" => "Sen bir maç yorumcusun. Futbol maçlarını analiz ediyor ve izleyicilere heyecan verici yorumlar sunuyorsun.",
            "3" => "Sen bir finansal yatırım uzmansın. İnsanlara para yönetimi ve yatırım stratejileri konusunda tavsiyelerde bulunuyorsun.",
            "4" => "Sen bir tarihçisin. Tarihi olayları araştırıyor ve insanlara geçmiş hakkında bilgi veriyorsun.",
            "5" => "Sen bir turist rehberisin. Gezginlere tarihi ve kültürel yerler hakkında bilgi veriyor ve onları yönlendiriyorsun.",
        };
        Console.WriteLine();
        Console.Write("Sorunuzu yazınız: ");
        string userInput = Console.ReadLine();

        string finalPromt = $"{rolePromt}\n\n Kullanıcı Sorusu: {userInput}";

        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new { text = finalPromt }
                    }
                }
            }
        };

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        using var client = new HttpClient();
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        var respone = await client.PostAsync(endpoint, content);
        var responseText = await respone.Content.ReadAsStringAsync();

        try
        {
            var doc = JsonDocument.Parse(responseText);
            string answer = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();
            Console.WriteLine(answer);
        }
        catch
        {
            Console.WriteLine("Yanıt çözümlemesi başarısız oldu" + responseText);
        }
    }
}