    using System.IdentityModel.Tokens.Jwt;
    using System.Net.Http.Json;
    using System.Security.Claims;
    using Blazored.LocalStorage;
    using MyBlazorApp.Model.DTOs;
    namespace MyBlazorApp.Service
    {
        public class UserService
        {
            private readonly HttpClient _http;
            private readonly ILocalStorageService _localStorage;

            public UserService(HttpClient http, ILocalStorageService localStorage)
            {
                _http = http;
                _localStorage = localStorage;
            }

            public async Task<bool> LoginAsync(LoginDTO login)
            {
                var response = await _http.PostAsJsonAsync("login", login);
                if (!response.IsSuccessStatusCode) return false;

                var token = await response.Content.ReadAsStringAsync();
                await _localStorage.SetItemAsync("authToken", token);
                return true;
            }
            public async Task<bool> RegisterAsync(UserDTO user)
            {
                var response = await _http.PostAsJsonAsync("register", user);
                return response.IsSuccessStatusCode;
            }
            }
    }