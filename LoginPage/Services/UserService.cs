using LoginPage.Models;
using System.Text.Json;


namespace LoginPage.Services;

public class UserService
{
    private readonly HttpClient _httpClient;

    public UserService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    public async Task<List<User2>> GetUsersAsync()
    {

        string json = await _httpClient.GetStringAsync("https://jsonplaceholder.typicode.com/users");



        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web); 


        List<User2>? users =
    JsonSerializer.Deserialize<List<User2>>(json, options);

        return users ?? new List<User2>();
    }
}
