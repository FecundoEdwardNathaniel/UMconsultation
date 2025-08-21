using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using UM_Consultation_App_MAUI.Models;

namespace UM_Consultation_App_MAUI.APIServices
{
    public class MobileAPIServices
    {
        private readonly HttpClient _httpClient;

        public MobileAPIServices()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("http://10.0.2.2:7193")
            };
        }

        public async Task<string> LoginAsync(UserModels dto)
        {
            var json = JsonSerializer.Serialize(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("/api/login", content);
            return await response.Content.ReadAsStringAsync();
        }
    }
}
