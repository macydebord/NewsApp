using NewsApp.Models;
using Newtonsoft.Json;

namespace NewsApp.Services
{
    public class ApiService
    {
        public async Task<Root> GetNews(string categoryName)
        {
            var httpClient = new HttpClient();

            var response = await httpClient.GetStringAsync(
                $"https://gnews.io/api/v4/top-headlines?category={categoryName.ToLower()}&apikey=1baf9ce0bc86a7b30ce8f62abcc4e86e&lang=en"
            );

            return JsonConvert.DeserializeObject<Root>(response);
        }
    }
}