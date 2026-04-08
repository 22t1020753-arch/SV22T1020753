using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020753.DataLayers.Interfaces;
using SV22T1020753.Models.DataDictionary;
using SV22T1020753.Models.Partner;

namespace SV22T1020753.DataLayers.SQLServer
{
    /// <summary>
    /// Lớp thực hiện truy xuất dữ liệu tỉnh/thành từ CSDL SQL Server
    /// sử dụng thư viện Dapper.
    /// </summary>
    public class ProvinceRepository : IDataDictionaryRepository<Province>
    {
        private readonly string _connectionString;

        /// <summary>
        /// Khởi tạo đối tượng ProvinceRepository
        /// </summary>
        /// <param name="connectionString">
        /// Chuỗi kết nối đến cơ sở dữ liệu SQL Server
        /// </param>
        public ProvinceRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Lấy danh sách toàn bộ tỉnh/thành trong CSDL
        /// </summary>
        /// <returns>Danh sách Province</returns>
        public async Task<List<Province>> ListAsync()
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT ProvinceName
                           FROM Provinces
                           ORDER BY ProvinceName";

            var data = await connection.QueryAsync<Province>(sql);
            return data.ToList();

        }
    }
}