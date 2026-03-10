using Core.Domain.Models;

namespace Core.Application.Interfaces;

public interface ICatService
{
    // El servicio devuelve el modelo de dominio listo para la vista
    Task<Cat> GetRandomCatDataAsync();
}