using Core.Domain.Models;

namespace Core.Domain.Interfaces;

public interface ICatRepository
{
    // Obtiene un objeto Cat que contiene un hecho y una URL
    Task<Cat> GetRandomCatAsync();
    
    // Estos métodos los dejamos definidos por si el día de mañana 
    // quieres guardar tus favoritos en una DB (Requisito de abstracción)
    Task<IEnumerable<Cat>> GetAllFavoritesAsync();
    Task SaveFavoriteAsync(Cat cat);
}