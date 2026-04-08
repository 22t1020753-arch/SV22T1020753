using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020753.DataLayers.Interfaces;
using SV22T1020753.Models.Common;
using SV22T1020753.Models.HR;
using SV22T1020753.Models.Partner;
using System.Net;
using System.Numerics;

namespace SV22T1020753.DataLayers.SQLServer
{
    /// <summary>
    /// Lớp thực hiện các thao tác truy xuất dữ liệu đối với bảng Employees
    /// trong CSDL SQL Server sử dụng thư viện Dapper.
    /// </summary>
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly string _connectionString;

        /// <summary>
        /// Khởi tạo đối tượng EmployeeRepository
        /// </summary>
        /// <param name="connectionString">
        /// Chuỗi kết nối đến cơ sở dữ liệu SQL Server
        /// </param>
        public EmployeeRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Bổ sung một nhân viên mới vào CSDL
        /// </summary>
        /// <param name="data">Thông tin nhân viên</param>
        /// <returns>Mã EmployeeID vừa được tạo</returns>
        public async Task<int> AddAsync(Employee data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"INSERT INTO Employees
               (FullName, BirthDate, Phone, Address,email)
               VALUES
               (@FullName, @BirthDate, @Phone, @Address,@email);
               SELECT CAST(SCOPE_IDENTITY() AS INT);";

            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        /// <summary>
        /// Xóa nhân viên theo mã
        /// </summary>
        /// <param name="id">Mã EmployeeID</param>
        /// <returns>True nếu xóa thành công</returns>
        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"DELETE FROM Employees
                           WHERE EmployeeID = @EmployeeID";

            int rows = await connection.ExecuteAsync(sql, new { EmployeeID = id });
            return rows > 0;
        }

        /// <summary>
        /// Lấy thông tin chi tiết của một nhân viên theo mã
        /// </summary>
        /// <param name="id">Mã EmployeeID</param>
        /// <returns>Đối tượng Employee nếu tồn tại, ngược lại trả về null</returns>
        public async Task<Employee?> GetAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT *
                           FROM Employees
                           WHERE EmployeeID = @EmployeeID";

            return await connection.QueryFirstOrDefaultAsync<Employee>(sql, new { EmployeeID = id });
        }

        /// <summary>
        /// Kiểm tra nhân viên có đang được sử dụng
        /// trong bảng Orders hay không
        /// </summary>
        /// <param name="id">Mã EmployeeID</param>
        /// <returns>True nếu có dữ liệu liên quan</returns>
        public async Task<bool> IsUsed(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT COUNT(*)
                           FROM Orders
                           WHERE EmployeeID = @EmployeeID";

            int count = await connection.ExecuteScalarAsync<int>(sql, new { EmployeeID = id });
            return count > 0;
        }

        /// <summary>
        /// Truy vấn danh sách nhân viên có phân trang và tìm kiếm
        /// </summary>
        /// <param name="input">Thông tin phân trang và tìm kiếm</param>
        /// <returns>Kết quả truy vấn dạng phân trang</returns>
        public async Task<PagedResult<Employee>> ListAsync(PaginationSearchInput input)
        {
            using var connection = new SqlConnection(_connectionString);

            var result = new PagedResult<Employee>()
            {
                Page = input.Page,
                PageSize = input.PageSize
            };

            // 1. Đếm số dòng
            string countSql = @"SELECT COUNT(*)
                   FROM Employees
                   WHERE FullName LIKE @SearchValue";

            result.RowCount = await connection.ExecuteScalarAsync<int>(
                countSql,
                new { SearchValue = $"%{input.SearchValue}%" }
            );

            // 2. Lấy toàn bộ (không phân trang)
            if (input.PageSize == 0)
            {
                string sql = @"SELECT *
                       FROM Employees
                       WHERE FullName LIKE @SearchValue
                       ORDER BY FullName";

                var data = await connection.QueryAsync<Employee>(
                    sql,
                    new { SearchValue = $"%{input.SearchValue}%" });

                result.DataItems = data.ToList();
            }
            else
            {
                // 3. Lấy theo trang
                string sql = @"SELECT *
                       FROM Employees
                       WHERE FullName LIKE @SearchValue
                       ORDER BY FullName
                       OFFSET @Offset ROWS
                       FETCH NEXT @PageSize ROWS ONLY";

                var data = await connection.QueryAsync<Employee>(
                    sql,
                    new
                    {
                        SearchValue = $"%{input.SearchValue}%",
                        Offset = input.Offset,
                        PageSize = input.PageSize
                    });

                result.DataItems = data.ToList();
            }

            return result;
        }

        /// <summary>
        /// Cập nhật thông tin nhân viên
        /// </summary>
        /// <param name="data">Thông tin nhân viên cần cập nhật</param>
        /// <returns>True nếu cập nhật thành công</returns>
        public async Task<bool> UpdateAsync(Employee data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"UPDATE Employees
               SET FullName = @FullName,
                   BirthDate = @BirthDate,
                    Phone = @Phone,
                   Address = @Address,
                    Email = @email
               WHERE EmployeeID = @EmployeeID";


            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        public async Task<bool> ValidateEmailAsync(string email, int id = 0)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql;

            if (id == 0)
            {
                sql = @"SELECT COUNT(*)
                        FROM Customers
                        WHERE Email = @email";
            }
            else
            {
                sql = @"SELECT COUNT(*)
                        FROM Customers
                        WHERE Email = @email
                        AND CustomerID <> @id";
            }

            int count = await connection.ExecuteScalarAsync<int>(sql, new { email, id });

            return count == 0;
        }
        // Trong file EmployeeRepository.cs
        // Đổi tên thành ChangePasswordAsync cho đồng bộ với các hàm khác
        public async Task<bool> ChangePasswordAsync(string email, string newHashedPassword)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"
        UPDATE Employees
        SET Password = @Password
        WHERE Email = @Email
    ";

            int rows = await connection.ExecuteAsync(sql, new
            {
                Email = email,
                Password = newHashedPassword
            });

            return rows > 0;
        }
        /// <summary>
        /// Kiểm tra thông tin đăng nhập của nhân viên
        /// </summary>
        public Employee? Authorize(string email, string hashedPassword)
        {
            using var connection = new SqlConnection(_connectionString);

            // Câu lệnh tìm nhân viên khớp Email và Mật khẩu (đã mã hóa)
            string sql = @"SELECT * FROM Employees 
                           WHERE Email = @Email AND Password = @Password";

            // Dùng Dapper để lấy dữ liệu
            return connection.QueryFirstOrDefault<Employee>(sql, new
            {
                Email = email,
                Password = hashedPassword
            });
        }
    }
}