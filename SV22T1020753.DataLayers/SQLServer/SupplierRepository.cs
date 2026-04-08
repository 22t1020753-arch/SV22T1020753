using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020753.DataLayers.Interfaces;
using SV22T1020753.Models.Common;
using SV22T1020753.Models.Partner;
using System.Data;

namespace SV22T1020753.DataLayers.SQLServer
{
    /// <summary>
    /// Lớp thực hiện các thao tác truy xuất dữ liệu đối với bảng Supplier
    /// trong cơ sở dữ liệu SQL Server.
    /// Lớp này sử dụng thư viện Dapper để thực hiện các truy vấn.
    /// </summary>
    public class SupplierRepository : IGenericRepository<Supplier>
    {
        private readonly string _connectionString;

        /// <summary>
        /// Khởi tạo đối tượng SupplierRepository
        /// </summary>
        /// <param name="connectionString">
        /// Chuỗi kết nối đến cơ sở dữ liệu SQL Server
        /// </param>
        public SupplierRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Truy vấn danh sách nhà cung cấp theo điều kiện tìm kiếm
        /// và trả về kết quả dưới dạng phân trang
        /// </summary>
        /// <param name="input">
        /// Thông tin đầu vào bao gồm: giá trị tìm kiếm, số trang và số dòng mỗi trang
        /// </param>
        /// <returns>
        /// Kết quả truy vấn dạng phân trang chứa danh sách Supplier
        /// </returns>
        public async Task<PagedResult<Supplier>> ListAsync(PaginationSearchInput input)
        {
            using var connection = new SqlConnection(_connectionString);

            var parameters = new
            {
                SearchValue = input.SearchValue,
                PageSize = input.PageSize,
                Offset = input.Offset
            };

            string sqlCount = @"SELECT COUNT(*) 
                                FROM Suppliers
                                WHERE SupplierName LIKE @SearchValue 
                                   OR ContactName LIKE @SearchValue";

            string sqlData = @"SELECT *
                               FROM Suppliers
                               WHERE SupplierName LIKE @SearchValue
                                  OR ContactName LIKE @SearchValue
                               ORDER BY SupplierName
                               OFFSET @Offset ROWS
                               FETCH NEXT @PageSize ROWS ONLY";

            parameters = new
            {
                SearchValue = $"%{input.SearchValue}%",
                PageSize = input.PageSize,
                Offset = input.Offset
            };

            int rowCount = await connection.ExecuteScalarAsync<int>(sqlCount, parameters);

            List<Supplier> data;

            if (input.PageSize == 0)
            {
                string sql = @"SELECT *
                               FROM Suppliers
                               WHERE SupplierName LIKE @SearchValue
                                  OR ContactName LIKE @SearchValue
                               ORDER BY SupplierName";

                data = (await connection.QueryAsync<Supplier>(sql, parameters)).ToList();
            }
            else
            {
                data = (await connection.QueryAsync<Supplier>(sqlData, parameters)).ToList();
            }

            return new PagedResult<Supplier>
            {
                Page = input.Page,
                PageSize = input.PageSize,
                RowCount = rowCount,
                DataItems = data
            };
        }

        /// <summary>
        /// Lấy thông tin một nhà cung cấp dựa trên mã SupplierID
        /// </summary>
        /// <param name="id">Mã nhà cung cấp cần lấy dữ liệu</param>
        /// <returns>
        /// Đối tượng Supplier nếu tồn tại, ngược lại trả về null
        /// </returns>
        public async Task<Supplier?> GetAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT *
                           FROM Suppliers
                           WHERE SupplierID = @SupplierID";

            return await connection.QueryFirstOrDefaultAsync<Supplier>(sql, new { SupplierID = id });
        }

        /// <summary>
        /// Thêm một nhà cung cấp mới vào cơ sở dữ liệu
        /// </summary>
        /// <param name="data">Thông tin nhà cung cấp cần thêm</param>
        /// <returns>
        /// Mã SupplierID của bản ghi vừa được thêm
        /// </returns>
        public async Task<int> AddAsync(Supplier data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"INSERT INTO Suppliers
                           (SupplierName, ContactName, Province, Address, Phone, Email)
                           VALUES
                           (@SupplierName, @ContactName, @Province, @Address, @Phone, @Email);
                           SELECT CAST(SCOPE_IDENTITY() as int);";

            int id = await connection.ExecuteScalarAsync<int>(sql, data);
            return id;
        }

        /// <summary>
        /// Cập nhật thông tin của một nhà cung cấp
        /// </summary>
        /// <param name="data">Thông tin nhà cung cấp cần cập nhật</param>
        /// <returns>
        /// true nếu cập nhật thành công, ngược lại false
        /// </returns>
        public async Task<bool> UpdateAsync(Supplier data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"UPDATE Suppliers
                           SET SupplierName = @SupplierName,
                               ContactName = @ContactName,
                               Province = @Province,
                               Address = @Address,
                               Phone = @Phone,
                               Email = @Email
                           WHERE SupplierID = @SupplierID";

            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        /// <summary>
        /// Xóa một nhà cung cấp khỏi cơ sở dữ liệu
        /// </summary>
        /// <param name="id">Mã nhà cung cấp cần xóa</param>
        /// <returns>
        /// true nếu xóa thành công, ngược lại false
        /// </returns>
        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"DELETE FROM Suppliers
                           WHERE SupplierID = @SupplierID";

            int rows = await connection.ExecuteAsync(sql, new { SupplierID = id });
            return rows > 0;
        }

        /// <summary>
        /// Kiểm tra xem nhà cung cấp có đang được sử dụng
        /// trong các bảng dữ liệu liên quan hay không
        /// </summary>
        /// <param name="id">Mã nhà cung cấp cần kiểm tra</param>
        /// <returns>
        /// true nếu có dữ liệu liên quan, ngược lại false
        /// </returns>
        public async Task<bool> IsUsed(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT COUNT(*)
                           FROM Products
                           WHERE SupplierID = @SupplierID";

            int count = await connection.ExecuteScalarAsync<int>(sql, new { SupplierID = id });
            return count > 0;
        }
    }
}