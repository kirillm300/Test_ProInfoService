using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_ProInfoService
{
    public class DbConnectionCheck : ICheck
    {
        private readonly string _connectionString;
        public string Name => $"SQL: {_connectionString}";

        public DbConnectionCheck(string connectionString) => _connectionString = connectionString;

        public async Task<CheckResult> ExecuteAsync()
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();
                return new CheckResult { Name = Name, Success = true, Message = "Connection successful" };
            }
            catch (Exception ex)
            {
                return new CheckResult { Name = Name, Success = false, Message = ex.Message };
            }
        }
    }
}
