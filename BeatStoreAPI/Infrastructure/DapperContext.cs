using Microsoft.Data.SqlClient;

using System.Data;

namespace BeatStoreAPI.Infrastructure
{
    //Clase que establece conexion con la BD, haciendo uso de Dapper como ORM
    public class DapperContext
    {
        private readonly IConfiguration _config;

        public DapperContext(IConfiguration config)
        {
            _config = config;
        }

        public IDbConnection CreateConnection()
            => new SqlConnection(_config.GetConnectionString("DefaultConnection"));
    }
}
