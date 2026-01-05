using BeatStoreAPI.Models;

namespace BeatStoreAPI.Repositories.Interfaces
{
    public interface IGenreRepository
    {
        //Obtiene todos los generos
        Task<IEnumerable<Genre>> GetAllAsync(); 
    }
}
