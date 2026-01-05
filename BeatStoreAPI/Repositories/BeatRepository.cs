using BeatStoreAPI.Infrastructure;
using BeatStoreAPI.Models;
using BeatStoreAPI.Repositories.Interfaces;

using Dapper;

using System.Data;

namespace BeatStoreAPI.Repositories
{
    public class BeatRepository : IBeatRepository
    {
        private readonly DapperContext _context;

        //Constructor
        public BeatRepository(DapperContext context)
        {
            _context = context;
        }

        //Obtiene todos los beats asincronamente 
        public async Task<IEnumerable<Beat>> GetAllAsync()
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<Beat>(
                "sp_GetAllBeats",
                commandType: CommandType.StoredProcedure
            );
        }

        //Obtiene un beat por su ID, incluyendo detalles adicionales como licencias asociadas
        public async Task<IEnumerable<BeatDetail?>> GetByIdAsync(int beatId)
        {
            using var connection = _context.CreateConnection();

            return await connection.QueryAsync<BeatDetail>(
                "sp_GetBeatById",
                new { BeatId = beatId },
                commandType: CommandType.StoredProcedure
            );
        }
    }
}
