using BeatStoreAPI.Infrastructure;
using BeatStoreAPI.Models;
using BeatStoreAPI.Repositories.Interfaces;

using Dapper;

using System.Data;

namespace BeatStoreAPI.Repositories
{
    public class GenereRepository : IGenreRepository
    {
        private readonly DapperContext _context;

        //Constructor
        public GenereRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Genre>> GetAllAsync()
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<Genre>(
                "sp_GetAllGenres",
                commandType: CommandType.StoredProcedure
            );
        }
    }
}
