using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using System.Linq;

namespace final_proje.Services
{
    public class FreeToGameService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://www.freetogame.com/api";

        public FreeToGameService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "GameVault-App/1.0");
        }

        public async Task<List<FreeToGameGameDto>> GetGamesAsync()
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<List<FreeToGameGameDto>>($"{BaseUrl}/games");
                return response ?? new List<FreeToGameGameDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching games from FreeToGame API: {ex.Message}");
                return new List<FreeToGameGameDto>();
            }
        }

        public async Task<List<FreeToGameGameDto>> GetTopGamesAsync(int count = 100)
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<List<FreeToGameGameDto>>($"{BaseUrl}/games?sort-by=popularity");
                if (response != null)
                {
                    return response.Take(count).ToList();
                }
                return new List<FreeToGameGameDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching top games from FreeToGame API: {ex.Message}");
                return new List<FreeToGameGameDto>();
            }
        }

        public async Task<FreeToGameDetailsDto?> GetGameDetailsAsync(int apiId)
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<FreeToGameDetailsDto>($"{BaseUrl}/game?id={apiId}");
                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching game details ({apiId}) from FreeToGame API: {ex.Message}");
                return null;
            }
        }
    }

    public class FreeToGameGameDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Thumbnail { get; set; } = string.Empty;
        public string Short_Description { get; set; } = string.Empty;
        public string Game_Url { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public string Platform { get; set; } = string.Empty;
        public string Publisher { get; set; } = string.Empty;
        public string Developer { get; set; } = string.Empty;
        public string Release_Date { get; set; } = string.Empty;
        public string Freetogame_Profile_Url { get; set; } = string.Empty;
    }

    public class FreeToGameDetailsDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Thumbnail { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Short_Description { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Game_Url { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public string Platform { get; set; } = string.Empty;
        public string Publisher { get; set; } = string.Empty;
        public string Developer { get; set; } = string.Empty;
        public string Release_Date { get; set; } = string.Empty;
        public string Freetogame_Profile_Url { get; set; } = string.Empty;
    }
}
