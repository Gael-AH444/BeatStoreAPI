using BeatStoreAPI.Infrastructure;
using BeatStoreAPI.Models;
using BeatStoreAPI.Repositories.Interfaces;

using Dapper;

using System.Data;

namespace BeatStoreAPI.Repositories
{
    public class LicenseRepository : ILicenseRepository
    {
        private readonly DapperContext _context;

        public LicenseRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<License>> GetAllAsync()
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<License>(
                "sp_GetAllLicenses",
                commandType: CommandType.StoredProcedure
            );
        }
    }
}
