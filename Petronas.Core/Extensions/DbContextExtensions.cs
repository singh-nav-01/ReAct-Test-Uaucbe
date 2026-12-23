using System.Data;
using System.Data.Common;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace Petronas.Core.Extensions
{
    public static class DbContextExtensions
    {
        public static async Task<int> ExecuteStoredProcedureNonQueryAsync(this DbContext ctx, string spName, params SqlParameter[] parameters)
        {
            var connection = ctx.Database.Connection;
            try
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = spName;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddRange(parameters);
                    command.CommandTimeout = 180;

                    return await command.ExecuteNonQueryAsync();
                }
            }
            catch
            {
                throw;
            }
            finally
            {
                connection.Close();
            }
        }

        public static async Task<int> ExecuteStoredProcedureNonQueryAsync(this DbContext ctx, string spName, DbTransaction transaction, params SqlParameter[] parameters)
        {
            var connection = ctx.Database.Connection;
            try
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = spName;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddRange(parameters);
                    command.CommandTimeout = 180;
                    command.Transaction = transaction;

                    return await command.ExecuteNonQueryAsync();
                }
            }
            catch
            {
                throw;
            }
            finally
            {
                connection.Close();
            }
        }
    }
}
