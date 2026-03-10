using System.Net.Http.Json;
using Core.Domain.Interfaces;
using Core.Domain.Models;
using Infrastructure.Dtos;

namespace Infrastructure.Repositories;

public class CatRepository : ICatRepository
{
    private readonly HttpClient _httpClient;

    public CatRepository(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Cat> GetRandomCatAsync()
    {
        // 1. Llamada a MeowFacts
        var factResponse = await _httpClient.GetFromJsonAsync<MeowFactResponse>("https://meowfacts.herokuapp.com/");
        string fact = factResponse?.Data?.FirstOrDefault() ?? "No se encontró ningún dato curioso.";

        // 2. Definir la URL del GIF
        // La API cataas.com/cat/gif devuelve el archivo directamente. 
        // Usamos un timestamp para que el navegador no cachee la imagen y siempre muestre una nueva.
        string gifUrl = $"https://cataas.com/cat/gif?ts={DateTime.Now.Ticks}";

        return new Cat
        {
            Fact = fact,
            Url = gifUrl
        };
    }

    // Métodos requeridos por la interfaz pero no usados por ahora
    public Task<IEnumerable<Cat>> GetAllFavoritesAsync() => throw new NotImplementedException();
    public Task SaveFavoriteAsync(Cat cat) => throw new NotImplementedException();
}