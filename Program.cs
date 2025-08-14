using System;
using RestSharp;
using System.Text.Json;
using System.Threading.Tasks;

class Program
{
    public class GitHubNickname
    {
        public string Name { get; set; }
        public string Bio { get; set; }
        public int Public_Repos { get; set; }
        public int Public_Gists { get; set; }
        public DateTime Created_At { get; set; }
    }

    static async Task Main()
    {
        Console.Write("Введите GitHub ник: ");
        string username = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(username))
        {
            Console.WriteLine("Ник не указан.");
            return;
        }

        var client = new RestClient("https://api.github.com");
        var request = new RestRequest($"users/{username}", Method.Get);
        request.AddHeader("User-Agent", "RestSharp");

        var response = client.Execute(request);

        if (!response.IsSuccessful)
        {
            Console.WriteLine($"Ошибка: {response.StatusCode}");
            return;
        }

        var user = JsonSerializer.Deserialize<GitHubNickname>(response.Content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        Console.WriteLine($"Имя: {user?.Name ?? "нет"}");
        Console.WriteLine($"Описание: {user?.Bio ?? "нет"}");
        Console.WriteLine($"Публичные репозитории: {user?.Public_Repos}");
        Console.WriteLine($"Публичные гисты: {user?.Public_Gists}");
        Console.WriteLine($"Дата регистрации: {user?.Created_At}");
    }
}
