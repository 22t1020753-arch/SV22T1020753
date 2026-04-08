using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020753.DataLayers.Interfaces;
using SV22T1020753.Models.Common;
using SV22T1020753.Models.Partner;

namespace SV22T1020753.DataLayers.SQLServer
{
    /// <summary>
    /// Lớp thực hiện các thao tác truy xuất dữ liệu đối với bảng Shippers
    /// trong CSDL SQL Server sử dụng thư viện Dapper.
    /// </summary>
    public class ShipperRepository : IGenericRepository<Shipper>
    {
        private readonly string _connectionString;

        /// <summary>
        /// Khởi tạo đối tượng ShipperRepository
        /// </summary>
        /// <param name="connectionString">
        /// Chuỗi kết nối đến cơ sở dữ liệu SQL Server
        /// </param>
        public ShipperRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Bổ sung một người giao hàng mới vào CSDL
        /// </summary>
        /// <param name="data">Thông tin người giao hàng</param>
        /// <returns>Mã ShipperID vừa được tạo</returns>
        public async Task<int> AddAsync(Shipper data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"INSERT INTO Shippers(ShipperName, Phone)
                           VALUES(@ShipperName, @Phone);
                           SELECT CAST(SCOPE_IDENTITY() AS INT);";

            int id = await connection.ExecuteScalarAsync<int>(sql, data);
            return id;
        }

        /// <summary>
        /// Xóa người giao hàng khỏi CSDL theo mã
        /// </summary>
        /// <param name="id">Mã ShipperID</param>
        /// <returns>True nếu xóa thành công</returns>
        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"DELETE FROM Shippers
                           WHERE ShipperID = @ShipperID";

            int rows = await connection.ExecuteAsync(sql, new { ShipperID = id });
            return rows > 0;
        }

        /// <summary>
        /// Lấy thông tin một người giao hàng theo mã
        /// </summary>
        /// <param name="id">Mã ShipperID</param>
        /// <returns>Đối tượng Shipper nếu tồn tại, ngược lại trả về null</returns>
        public async Task<Shipper?> GetAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT *
                           FROM Shippers
                           WHERE ShipperID = @ShipperID";

            return await connection.QueryFirstOrDefaultAsync<Shipper>(sql, new { ShipperID = id });
        }

        /// <summary>
        /// Kiểm tra người giao hàng có đang được sử dụng
        /// trong bảng Orders hay không
        /// </summary>
        /// <param name="id">Mã ShipperID</param>
        /// <returns>True nếu có dữ liệu liên quan</returns>
        public async Task<bool> IsUsed(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT COUNT(*)
                           FROM Orders
                           WHERE ShipperID = @ShipperID";

            int count = await connection.ExecuteScalarAsync<int>(sql, new { ShipperID = id });
            return count > 0;
        }

        /// <summary>
        /// Truy vấn danh sách người giao hàng có phân trang và tìm kiếm
        /// </summary>
        /// <param name="input">Thông tin phân trang và giá trị tìm kiếm</param>
        /// <returns>Kết quả truy vấn dạng phân trang</returns>
        public async Task<PagedResult<Shipper>> ListAsync(PaginationSearchInput input)
        {
            using var connection = new SqlConnection(_connectionString);

            var result = new PagedResult<Shipper>()
            {
                Page = input.Page,
                PageSize = input.PageSize
            };

            string countSql = @"SELECT COUNT(*)
                                FROM Shippers
                                WHERE ShipperName LIKE @SearchValue";

            result.RowCount = await connection.ExecuteScalarAsync<int>(countSql,
                new { SearchValue = $"%{input.SearchValue}%" });

            if (input.PageSize == 0)
            {
                string sql = @"SELECT *
                               FROM Shippers
                               WHERE ShipperName LIKE @SearchValue
                               ORDER BY ShipperName";

                var data = await connection.QueryAsync<Shipper>(sql,
                    new { SearchValue = $"%{input.SearchValue}%" });

                result.DataItems = data.ToList();
            }
            else
            {
                string sql = @"SELECT *
                               FROM Shippers
                               WHERE ShipperName LIKE @SearchValue
                               ORDER BY ShipperName
                               OFFSET @Offset ROWS
                               FETCH NEXT @PageSize ROWS ONLY";

                var data = await connection.QueryAsync<Shipper>(sql,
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
        /// Cập nhật thông tin người giao hàng
        /// </summary>
        /// <param name="data">Thông tin cần cập nhật</param>
        /// <returns>True nếu cập nhật thành công</returns>
        public async Task<bool> UpdateAsync(Shipper data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"UPDATE Shippers
                           SET ShipperName = @ShipperName,
                               Phone = @Phone
                           WHERE ShipperID = @ShipperID";

            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }
    }
}