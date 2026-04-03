using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using ConsumoApi.Models;
using System.Net.Http.Headers;  

namespace ConsumoApi.Controllers;

public class MoviesController : Controller
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey = "a4d83ddfda26767f3d5f9ced71f61d1d";
    
    public MoviesController()
    {
        _httpClient = new HttpClient();
        _httpClient.BaseAddress = new Uri("https://api.themoviedb.org/3/");
    }

    public async Task<IActionResult> Index()
    {
        var response = await _httpClient.GetAsync($"movie/popular?api_key={_apiKey}&language=pt-BR&page=1");

        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<MovieResponse>(json);
            return View(data?.Results ?? new List<Filme>());
        }

        return View(new List<Filme>());
    }
}