using Core.Application.Interfaces;
using Core.Domain.Interfaces;
using Core.Domain.Models;

namespace Core.Application.Services;

public class CatService : ICatService
{
    private readonly ICatRepository _catRepository;

    public CatService(ICatRepository catRepository)
    {
        _catRepository = catRepository;
    }

    public async Task<Cat> GetRandomCatDataAsync()
    {
        // Aquí podrías agregar lógica de negocio en el futuro
        var cat = await _catRepository.GetRandomCatAsync();
        
        // Ejemplo de lógica: Asegurarse de que el hecho no esté vacío
        if (string.IsNullOrEmpty(cat.Fact))
        {
            cat.Fact = "Los gatos son criaturas fascinantes (No se pudo cargar el dato real).";
        }

        return cat;
    }
}