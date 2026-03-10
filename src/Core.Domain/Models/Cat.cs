namespace Core.Domain.Models;

public class Cat
{
    public int Id { get; set; }
    
    // El dato curioso del gato
    public string Fact { get; set; } = string.Empty;
    
    // La URL del GIF o imagen
    public string Url { get; set; } = string.Empty;
}