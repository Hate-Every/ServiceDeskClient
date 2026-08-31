using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ServiceDeskClient.Models;

namespace ServiceDeskClient.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;

        // Конструктор по умолчанию (для реального использования)
        public ApiService()
        {
            System.Net.ServicePointManager.ServerCertificateValidationCallback =
                (sender, certificate, chain, sslPolicyErrors) => true;

            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("http://localhost:5041/api");
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
        }

        // Конструктор для тестов (принимает готовый HttpClient)
        public ApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<User> Login(string login, string password)
        {
            try
            {
                var json = JsonConvert.SerializeObject(new { login, password });
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("api/Auth/login", content);
                var result = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    return JsonConvert.DeserializeObject<User>(result);
                }

                throw new Exception($"Ошибка: {response.StatusCode} - {result}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка подключения: {ex.Message}");
            }
        }

        public async Task<User> Register(string login, string password, string fullName, string department, string role)
        {
            try
            {
                var registerData = new
                {
                    login,
                    password,
                    fullName,
                    department,
                    role
                };

                var json = JsonConvert.SerializeObject(registerData);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("api/Auth/register", content);
                var result = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    return JsonConvert.DeserializeObject<User>(result);
                }

                throw new Exception($"Ошибка регистрации: {result}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка подключения: {ex.Message}");
            }
        }

        public async Task<List<Ticket>> GetTickets()
        {
            var response = await _httpClient.GetAsync("api/Tickets");
            var result = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode) throw new Exception($"Ошибка: {response.StatusCode} - {result}");
            return JsonConvert.DeserializeObject<List<Ticket>>(result) ?? new List<Ticket>();
        }

        public async Task<bool> UpdateTicket(int id, int? statusId, int? executorId, int? priorityId, string comment)
        {
            try
            {
                var updateData = new
                {
                    statusId = statusId,
                    executorId = executorId,
                    priorityId = priorityId,
                    comment = comment
                };

                var json = JsonConvert.SerializeObject(updateData);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"api/Tickets/{id}", content);
                var result = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    return true;
                }

                throw new Exception($"Ошибка обновления: {result}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка: {ex.Message}");
            }
        }

        public async Task<Ticket> GetTicket(int id)
        {
            var response = await _httpClient.GetAsync($"api/Tickets/{id}");
            var result = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode) return null;
            return JsonConvert.DeserializeObject<Ticket>(result);
        }

        public async Task<Ticket> CreateTicket(string title, string description, int priorityId, DateTime? deadline)
        {
            var json = JsonConvert.SerializeObject(new { title, description, priorityId, deadline });
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("api/Tickets", content);
            var result = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode) throw new Exception($"Ошибка: {response.StatusCode} - {result}");
            return JsonConvert.DeserializeObject<Ticket>(result);
        }

        public async Task<List<Priority>> GetPriorities()
        {
            var response = await _httpClient.GetAsync("api/Priorities");
            var result = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode) throw new Exception($"Ошибка: {response.StatusCode} - {result}");
            return JsonConvert.DeserializeObject<List<Priority>>(result) ?? new List<Priority>();
        }

        public async Task<List<Status>> GetStatuses()
        {
            var response = await _httpClient.GetAsync("api/Statuses");
            var result = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode) throw new Exception($"Ошибка: {response.StatusCode} - {result}");
            return JsonConvert.DeserializeObject<List<Status>>(result) ?? new List<Status>();
        }

        public void SetAuthHeaders(string login, string password)
        {
            _httpClient.DefaultRequestHeaders.Remove("X-Login");
            _httpClient.DefaultRequestHeaders.Remove("X-Password");
            _httpClient.DefaultRequestHeaders.Add("X-Login", login);
            _httpClient.DefaultRequestHeaders.Add("X-Password", password);
        }

        public void ClearAuthHeaders()
        {
            _httpClient.DefaultRequestHeaders.Remove("X-Login");
            _httpClient.DefaultRequestHeaders.Remove("X-Password");
        }

        public async Task<List<User>> GetUsers()
        {
            var response = await _httpClient.GetAsync("api/Auth/users");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<User>>(content) ?? new List<User>();
            }
            throw new Exception($"Ошибка загрузки пользователей: {response.StatusCode}");
        }
    }
}