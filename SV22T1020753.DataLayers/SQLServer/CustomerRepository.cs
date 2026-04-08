using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020753.DataLayers.Interfaces;
using SV22T1020753.Models.Common;
using SV22T1020753.Models.Partner;

namespace SV22T1020753.DataLayers.SQLServer
{
    /// <summary>
    /// Lớp thực hiện các thao tác truy xuất dữ liệu đối với bảng Customers
    /// trong CSDL SQL Server sử dụng thư viện Dapper.
    /// </summary>
    public class CustomerRepository : ICustomerRepository
    {
        private readonly string _connectionString;

        /// <summary>
        /// Khởi tạo đối tượng CustomerRepository
        /// </summary>
        /// <param name="connectionString">
        /// Chuỗi kết nối đến cơ sở dữ liệu SQL Server
        /// </param>
        public CustomerRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        //kiểm tra Đăng nhập (shop)
        public async Task<Customer?> AuthorizeAsync(string email, string password)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = @"
            SELECT *
            FROM Customers
            WHERE Email = @Email 
              AND Password = @Password 
              AND IsLocked = 0";

                return await connection.QueryFirstOrDefaultAsync<Customer>(sql, new
                {
                    Email = email,
                    Password = password
                });
            }
        }

        //Lấy thông tin khách hàng theo Email (shop)
        public Customer? GetByEmail(string email)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                string sql = "SELECT * FROM Customers WHERE Email = @Email";
                return connection.QueryFirstOrDefault<Customer>(sql, new { Email = email });
            }
        }

        //Đăng ký tài khoản (shop)
        public int Add(Customer data)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                // Kiểm tra xem Email đã tồn tại chưa
                string checkSql = "SELECT COUNT(*) FROM Customers WHERE Email = @Email";
                int count = connection.ExecuteScalar<int>(checkSql, new { Email = data.Email });
                if (count > 0) return 0; // Trả về 0 nếu Email đã bị người khác dùng

                string sql = @"
                    INSERT INTO Customers (CustomerName, ContactName, Province, Address, Phone, Email, Password, IsLocked)
                    VALUES (@CustomerName, @ContactName, @Province, @Address, @Phone, @Email, @Password, 0);
                    
                    SELECT CAST(SCOPE_IDENTITY() as int);"; // Trả về ID của user vừa tạo

                return connection.ExecuteScalar<int>(sql, data);
            }
        }

        // Cập nhật thông tin hồ sơ (shop)
        public bool Update(Customer data)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                // Lưu ý: Cập nhật hồ sơ thì không được phép đổi Email và Password ở hàm này
                string sql = @"
                    UPDATE Customers
                    SET CustomerName = @CustomerName,
                        ContactName = @ContactName,
                        Province = @Province,
                        Address = @Address,
                        Phone = @Phone
                    WHERE CustomerID = @CustomerID";

                return connection.Execute(sql, data) > 0;
            }
        }
        // lấy thông tin email khách hàng shop 
        public async Task<Customer?> GetCustomerByEmailAsync(string email)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = @"SELECT * FROM Customers WHERE Email = @Email";

                return await connection.QueryFirstOrDefaultAsync<Customer>(sql, new
                {
                    Email = email
                });
            }
        }
        /// <summary>
        /// đổi mật khẩu khách hàng (shop)
        /// </summary>
        /// <param name="email"></param>
        /// <param name="newPassword"></param>
        /// <returns></returns>
        public async Task<bool> ChangePasswordAsync(string email, string newPassword)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = @"UPDATE Customers 
SET Password = @Password 
WHERE LOWER(LTRIM(RTRIM(Email))) = LOWER(LTRIM(RTRIM(@Email)))";

                int rows = await connection.ExecuteAsync(sql, new
                {
                    Email = email,
                    Password = newPassword
                });

                return rows > 0;
            }
        }
        public bool ChangePassword(string email, string oldPassword, string newPassword)
        {
            bool result = false;
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = @"UPDATE Customers 
                            SET Password = @NewPassword 
                            WHERE Email = @Email AND Password = @OldPassword";

                var parameters = new
                {
                    Email = email,
                    OldPassword = oldPassword,
                    NewPassword = newPassword
                };

                result = connection.Execute(sql, parameters) > 0;
            }
            return result;
        }


        /// <summary>
        /// Bổ sung một khách hàng mới vào CSDL
        /// </summary>
        /// <param name="data">Thông tin khách hàng</param>
        /// <returns>Mã CustomerID vừa được tạo</returns>
        public async Task<int> AddAsync(Customer data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"INSERT INTO Customers
                           (CustomerName, ContactName, Province, Address, Phone, Email)
                           VALUES
                           (@CustomerName, @ContactName, @Province, @Address, @Phone, @Email);
                           SELECT CAST(SCOPE_IDENTITY() AS INT);";

            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        /// <summary>
        /// Xóa khách hàng theo mã
        /// </summary>
        /// <param name="id">Mã CustomerID</param>
        /// <returns>True nếu xóa thành công</returns>
        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"DELETE FROM Customers
                           WHERE CustomerID = @CustomerID";

            int rows = await connection.ExecuteAsync(sql, new { CustomerID = id });
            return rows > 0;
        }

        /// <summary>
        /// Lấy thông tin một khách hàng theo mã
        /// </summary>
        /// <param name="id">Mã CustomerID</param>
        /// <returns>Đối tượng Customer nếu tồn tại, ngược lại trả về null</returns>
        public async Task<Customer?> GetAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT *
                           FROM Customers
                           WHERE CustomerID = @CustomerID";

            return await connection.QueryFirstOrDefaultAsync<Customer>(sql, new { CustomerID = id });
        }

        /// <summary>
        /// Kiểm tra khách hàng có đang được sử dụng
        /// trong bảng Orders hay không
        /// </summary>
        /// <param name="id">Mã CustomerID</param>
        /// <returns>True nếu có dữ liệu liên quan</returns>
        public async Task<bool> IsUsed(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT COUNT(*)
                           FROM Orders
                           WHERE CustomerID = @CustomerID";

            int count = await connection.ExecuteScalarAsync<int>(sql, new { CustomerID = id });
            return count > 0;
        }

        /// <summary>
        /// Truy vấn danh sách khách hàng có phân trang và tìm kiếm
        /// </summary>
        /// <param name="input">Thông tin phân trang và tìm kiếm</param>
        /// <returns>Kết quả truy vấn dạng phân trang</returns>
        public async Task<PagedResult<Customer>> ListAsync(PaginationSearchInput input)
        {
            using var connection = new SqlConnection(_connectionString);

            var result = new PagedResult<Customer>()
            {
                Page = input.Page,
                PageSize = input.PageSize
            };

            string countSql = @"SELECT COUNT(*)
                                FROM Customers
                                WHERE CustomerName LIKE @SearchValue
                                   OR ContactName LIKE @SearchValue";

            result.RowCount = await connection.ExecuteScalarAsync<int>(
                countSql,
                new { SearchValue = $"%{input.SearchValue}%" }
            );

            if (input.PageSize == 0)
            {
                string sql = @"SELECT *
                               FROM Customers
                               WHERE CustomerName LIKE @SearchValue
                                  OR ContactName LIKE @SearchValue
                               ORDER BY CustomerName";

                var data = await connection.QueryAsync<Customer>(
                    sql,
                    new { SearchValue = $"%{input.SearchValue}%" });

                result.DataItems = data.ToList();
            }
            else
            {
                string sql = @"SELECT *
                               FROM Customers
                               WHERE CustomerName LIKE @SearchValue
                                  OR ContactName LIKE @SearchValue
                               ORDER BY CustomerName
                               OFFSET @Offset ROWS
                               FETCH NEXT @PageSize ROWS ONLY";

                var data = await connection.QueryAsync<Customer>(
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
        /// Cập nhật thông tin khách hàng
        /// </summary>
        /// <param name="data">Thông tin cần cập nhật</param>
        /// <returns>True nếu cập nhật thành công</returns>
        public async Task<bool> UpdateAsync(Customer data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"UPDATE Customers
                           SET CustomerName = @CustomerName,
                               ContactName = @ContactName,
                               Province = @Province,
                               Address = @Address,
                               Phone = @Phone,
                               Email = @Email
                           WHERE CustomerID = @CustomerID";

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

    }
}