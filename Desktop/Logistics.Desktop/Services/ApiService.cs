using System.Net.Http;
using System.Text;
using Logistics.Desktop.DTOs;
using Newtonsoft.Json;

namespace Logistics.Desktop.Services
{
    public class ApiService
    {
        private readonly HttpClient _client;
        private const string BaseUrl = "http://localhost:5110";

        public ApiService()
        {
            _client = new HttpClient();
            _client.BaseAddress = new Uri(BaseUrl);
        }

        public async Task<AuthResponse?> LoginAsync(string username, string password)
        {
            var loginData = new LoginRequest { Username = username, Password = password };
            var json = JsonConvert.SerializeObject(loginData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await _client.PostAsync("/api/auth/login", content);
                if (response.IsSuccessStatusCode)
                {
                    var responseString = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<AuthResponse>(responseString);
                }
            }
            catch { return null; }
            return null;
        }

        public async Task<bool> RegisterAsync(string username, string password, string fullName)
        {
            var data = new { Username = username, Password = password, FullName = fullName };
            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await _client.PostAsync("/api/auth/register", content);
                return response.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        public async Task<List<TariffDto>> GetTariffsAsync()
        {
            try
            {
                var response = await _client.GetAsync("/api/tariffs");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<TariffDto>>(json) ?? new List<TariffDto>();
                }
            }
            catch { }
            return new List<TariffDto>();
        }

        public async Task<bool> CreateTariffAsync(TariffDto tariff)
        {
            var json = JsonConvert.SerializeObject(tariff);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _client.PostAsync("/api/tariffs", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteTariffAsync(int id)
        {
            var response = await _client.DeleteAsync($"/api/tariffs/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<OrderDto>> GetOrdersAsync()
        {
            try
            {
                var response = await _client.GetAsync("/api/orders");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<OrderDto>>(json) ?? new List<OrderDto>();
                }
            }
            catch { }
            return new List<OrderDto>();
        }

        public async Task<bool> UpdateOrderStatusAsync(int id, int statusId)
        {
            var content = new StringContent(statusId.ToString(), Encoding.UTF8, "application/json");
            var response = await _client.PutAsync($"/api/orders/{id}/status", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteOrderAsync(int id)
        {
            var response = await _client.DeleteAsync($"/api/orders/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<UserDto>> GetUsersAsync()
        {
            try
            {
                var response = await _client.GetAsync("/api/users");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<UserDto>>(json) ?? new List<UserDto>();
                }
            }
            catch { }
            return new List<UserDto>();
        }

        public async Task<bool> ChangeUserRoleAsync(int userId, int roleId)
        {
            var content = new StringContent(roleId.ToString(), Encoding.UTF8, "application/json");
            var response = await _client.PutAsync($"/api/users/{userId}/role", content);
            return response.IsSuccessStatusCode;
        }
    }
}