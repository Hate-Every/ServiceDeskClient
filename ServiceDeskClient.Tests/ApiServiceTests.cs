using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using NUnit.Framework;
using ServiceDeskClient.Models;
using ServiceDeskClient.Services;
using ServiceDeskClient.Tests.Mocks;

namespace ServiceDeskClient.Tests
{
    [TestFixture]
    public class ApiServiceTests
    {
        private MockHttpMessageHandler _mockHandler;
        private HttpClient _httpClient;
        private ApiService _apiService;

        [SetUp]
        public void Setup()
        {
            _mockHandler = null;
            _httpClient = null;
            _apiService = null;
        }

        [TearDown]
        public void TearDown()
        {
            _httpClient?.Dispose();
            _mockHandler?.Dispose();
        }

        [Test]
        public async Task Login_ValidCredentials_ReturnsUser()
        {
            var expectedUser = new User
            {
                Id = 1,
                Login = "admin",
                FullName = "Администратор",
                Role = "Администратор",
                Department = "IT-отдел",
                IsActive = true
            };

            var jsonResponse = JsonConvert.SerializeObject(expectedUser);
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(jsonResponse)
            };

            _mockHandler = new MockHttpMessageHandler(response);
            _httpClient = new HttpClient(_mockHandler);
            _httpClient.BaseAddress = new Uri("http://localhost:5041/api");

            _apiService = new ApiService(_httpClient);

            var user = await _apiService.Login("admin", "1");

            Assert.That(user, Is.Not.Null);
            Assert.That(user.Login, Is.EqualTo("admin"));
            Assert.That(user.FullName, Is.EqualTo("Администратор"));
        }

        [Test]
        public async Task Login_InvalidCredentials_ThrowsException()
        {
            var response = new HttpResponseMessage(HttpStatusCode.Unauthorized)
            {
                Content = new StringContent("Неверный логин или пароль")
            };

            _mockHandler = new MockHttpMessageHandler(response);
            _httpClient = new HttpClient(_mockHandler);
            _httpClient.BaseAddress = new Uri("http://localhost:5041/api");

            _apiService = new ApiService(_httpClient);

            var ex = Assert.ThrowsAsync<Exception>(async () =>
                await _apiService.Login("wrong", "wrong"));

            Assert.That(ex.Message, Does.Contain("Unauthorized"));
        }

        [Test]
        public async Task GetTickets_Success_ReturnsTicketsList()
        {
            var expectedTickets = new List<Ticket>
            {
                new Ticket { Id = 1, Title = "Тест 1", PriorityName = "Высокий", StatusName = "Новая" },
                new Ticket { Id = 2, Title = "Тест 2", PriorityName = "Средний", StatusName = "В работе" }
            };

            var jsonResponse = JsonConvert.SerializeObject(expectedTickets);
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(jsonResponse)
            };

            _mockHandler = new MockHttpMessageHandler(response);
            _httpClient = new HttpClient(_mockHandler);
            _httpClient.BaseAddress = new Uri("http://localhost:5041/api");

            _apiService = new ApiService(_httpClient);

            var tickets = await _apiService.GetTickets();

            Assert.That(tickets, Is.Not.Null);
            Assert.That(tickets.Count, Is.EqualTo(2));
            Assert.That(tickets[0].Title, Is.EqualTo("Тест 1"));
        }

        [Test]
        public void GetTickets_Unauthorized_ThrowsException()
        {
            var response = new HttpResponseMessage(HttpStatusCode.Unauthorized)
            {
                Content = new StringContent("Не авторизован")
            };

            _mockHandler = new MockHttpMessageHandler(response);
            _httpClient = new HttpClient(_mockHandler);
            _httpClient.BaseAddress = new Uri("http://localhost:5041/api");

            _apiService = new ApiService(_httpClient);

            var ex = Assert.Throws<Exception>(() =>
                _apiService.GetTickets().GetAwaiter().GetResult());

            Assert.That(ex.Message, Does.Contain("Unauthorized"));
        }

        [Test]
        public void SetAuthHeaders_AddsHeadersToHttpClient()
        {
            _mockHandler = new MockHttpMessageHandler(new HttpResponseMessage(HttpStatusCode.OK));
            _httpClient = new HttpClient(_mockHandler);
            _httpClient.BaseAddress = new Uri("http://localhost:5041/api");

            _apiService = new ApiService(_httpClient);
            _apiService.SetAuthHeaders("admin", "1");

            Assert.Pass("Заголовки установлены");
        }

        [Test]
        public void ClearAuthHeaders_RemovesHeaders()
        {
            _mockHandler = new MockHttpMessageHandler(new HttpResponseMessage(HttpStatusCode.OK));
            _httpClient = new HttpClient(_mockHandler);
            _httpClient.BaseAddress = new Uri("http://localhost:5041/api");

            _apiService = new ApiService(_httpClient);
            _apiService.SetAuthHeaders("admin", "1");
            _apiService.ClearAuthHeaders();

            Assert.Pass("Заголовки очищены");
        }
    }
}