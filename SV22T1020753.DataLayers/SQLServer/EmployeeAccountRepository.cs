using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020753.DataLayers.Interfaces;
using SV22T1020753.Models.HR;
using SV22T1020753.Models.Security;

namespace SV22T1020753.DataLayers.SQLServer
{
    public class EmployeeAccountRepository : IUserAccountRepository
    {
        private readonly string _connectionString;

        public EmployeeAccountRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<UserAccount> Authorize(string userName, string password)
        {
            //using var connection = new SqlConnection(_connectionString);

            //string sql = @"
            //    SELECT *
            //    FROM Employees
            //    WHERE Email = @userName
            //    AND Password = @password
            //    AND IsWorking = 1
            //";

            //return await connection.QueryFirstOrDefaultAsync<UserAccount>(sql, new
            //{
            //    userName,
            //    password
            //});
            using var connection = new SqlConnection(_connectionString);

            string sql = @"
     SELECT
         EmployeeID AS UserId,
         Email AS UserName,
         FullName AS DisplayName,
         Email,
         Photo,
         RoleNames
     FROM Employees
     WHERE Email = @userName AND Password = @password";

            return await connection.QueryFirstOrDefaultAsync<UserAccount>(
                sql,
                new { userName, password }
            );
        }


        public async Task<bool>ChangePassword(string username, string newPassword)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = @"UPDATE Employees 
                    SET Password = @newPassword 
                    WHERE Email = @username";

                int rows = await connection.ExecuteAsync(sql, new { username, newPassword });

                return rows > 0;
            }
        }
    }
}