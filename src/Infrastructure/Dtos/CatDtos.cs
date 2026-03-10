using System.Text.Json.Serialization;

namespace Infrastructure.Dtos;

// Para la API: https://meowfacts.herokuapp.com/
public class MeowFactResponse
{
    [JsonPropertyName("data")]
    public List<string> Data { get; set; } = new();
}

// Para la API: https://cataas.com/cat/gif (si devolviera un JSON complejo)
// Nota: cataas a veces devuelve el archivo directamente, pero el requisito 
// pide un endpoint que devuelva la URL.