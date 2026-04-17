using Newtonsoft.Json.Linq;

namespace BackendWizardsStage1.Services
{
    public class ProfileService
    {
        private readonly HttpClient _httpClient;

        public ProfileService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<JObject> GetGenderData(string name)
        {
            var response = await _httpClient.GetAsync($"https://api.genderize.io?name={name}");

            if (!response.IsSuccessStatusCode)
                throw new Exception("Genderize API failed");

            var content = await response.Content.ReadAsStringAsync();
            return JObject.Parse(content);
        }

        public async Task<JObject> GetAgeData(string name)
        {
            var response = await _httpClient.GetAsync($"https://api.agify.io?name={name}");

            if (!response.IsSuccessStatusCode)
                throw new Exception("Agify API failed");

            var content = await response.Content.ReadAsStringAsync();
            return JObject.Parse(content);
        }

        public async Task<JObject> GetCountryData(string name)
        {
            var response = await _httpClient.GetAsync($"https://api.nationalize.io?name={name}");

            if (!response.IsSuccessStatusCode)
                throw new Exception("Nationalize API failed");

            var content = await response.Content.ReadAsStringAsync();
            return JObject.Parse(content);
        }
    }
}