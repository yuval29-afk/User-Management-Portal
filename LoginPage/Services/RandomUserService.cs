using LoginPage.Models.ViewModels;
using System.Text.Json;
using static LoginPage.Models.ApiModels.RandomUser;

namespace LoginPage.Services
{
    public class RandomUserService
    {
        public async Task<RandomUserViewModel> GetRandomUserAsync()
        {
            HttpClient client = new HttpClient();

            string response = await client.GetStringAsync("https://randomuser.me/api/");

            RandomUserResponse user =
                JsonSerializer.Deserialize<RandomUserResponse>(response);

            RandomUserViewModel model = new RandomUserViewModel
            {
                FirstName = user.results[0].name.first,
                LastName = user.results[0].name.last,
                Email = user.results[0].email,
                Phone = user.results[0].phone,
                Picture = user.results[0].picture.large
            };

            return model;
        }
    }
}
