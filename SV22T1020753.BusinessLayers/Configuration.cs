using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SV22T1020753.BusinessLayers
{
    /// <summary>
    /// Lớp lưu giữ các thông tin cấu hình cần sử dụng cho BusinessLayer
    /// </summary>
    public static class Configuration
    {
        private static string _connectionString = "Server=VANTHINH;Database=LiteCommerceDB;Trusted_Connection=True;TrustServerCertificate=True;";

        /// <summary>
        /// khởi tạo cấu hình cho BusinessLayer
        /// (Hàm này phải được gọi trước khi chạy ứng dụng)
        /// </summary>
        /// <param name="connectionString"></param>
        public static void Initialize(String connectionString)
        {
            _connectionString = connectionString;   
        }


        /// <summary>
        /// thuộc tính trả về chuỗi tham số kết nối đến CSDL
        /// </summary>
        public static string connectionString => _connectionString;





        }
}
