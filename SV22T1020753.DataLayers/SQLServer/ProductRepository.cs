using Dapper;
using Microsoft.Data.SqlClient;

using SV22T1020753.DataLayers.Interfaces;
using SV22T1020753.Models.Catalog;
using SV22T1020753.Models.Common;

namespace SV22T1020753.DataLayers.SQLServer
{
    /// <summary>
    /// Lớp thực hiện truy xuất dữ liệu cho bảng Products và các bảng liên quan
    /// (ProductAttributes, ProductPhotos) trong SQL Server.
    /// </summary>
    public class ProductRepository : IProductRepository
    {
        private readonly string _connectionString;

        /// <summary>
        /// Khởi tạo ProductRepository
        /// </summary>
        /// <param name="connectionString">Chuỗi kết nối SQL Server</param>
        public ProductRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Tìm kiếm và lấy danh sách mặt hàng theo điều kiện và phân trang
        /// </summary>
        // Đếm tổng số sản phẩm dựa vào điều kiện lọc
        public async Task<int> CountAsync(ProductSearchInput input)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                // Truy vấn đúng vào bảng Products của LiteCommerceDB
                string sql = @"
                    SELECT COUNT(*) 
                    FROM Products 
                    WHERE 
                        (@SearchValue = N'' OR ProductName LIKE N'%' + @SearchValue + N'%')
                        AND (@CategoryID = 0 OR CategoryID = @CategoryID)
                        AND (@MinPrice = 0 OR Price >= @MinPrice)
                        AND (@MaxPrice = 0 OR Price <= @MaxPrice)";

                var parameters = new
                {
                    SearchValue = input.SearchValue ?? "",
                    CategoryID = input.CategoryID, // Dùng CategoryID kiểu int
                    MinPrice = input.MinPrice,
                    MaxPrice = input.MaxPrice
                };

                return await connection.ExecuteScalarAsync<int>(sql, parameters);
            }
        }

        public async Task<PagedResult<Product>> ListAsync(ProductSearchInput input)
        {
            var result = new PagedResult<Product>
            {
                Page = input.Page,
                PageSize = input.PageSize
            };

            result.RowCount = await CountAsync(input);

            if (result.RowCount > 0)
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    // Lấy các cột đúng chuẩn tên trong bảng Products
                    string sql = @"
                        SELECT 
                            ProductID, 
                            ProductName, 
                            ProductDescription, 
                            SupplierID, 
                            CategoryID, 
                            Unit, 
                            Price, 
                            Photo, 
                            IsSelling
                        FROM Products
                        WHERE 
                            (@SearchValue = N'' OR ProductName LIKE N'%' + @SearchValue + N'%')
                            AND (@CategoryID = 0 OR CategoryID = @CategoryID)
                              AND (@SupplierID = 0 OR SupplierID = @SupplierID)
                            AND (@MinPrice = 0 OR Price >= @MinPrice)
                            AND (@MaxPrice = 0 OR Price <= @MaxPrice)
                        ORDER BY ProductID DESC
                        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

                    var parameters = new
                    {
                        SearchValue = input.SearchValue ?? "",
                        CategoryID = input.CategoryID,
                        SupplierID = input.SupplierID,
                        MinPrice = input.MinPrice,
                        MaxPrice = input.MaxPrice,
                        PageSize = input.PageSize,
                        Offset = (input.Page - 1) * input.PageSize
                    };

                    result.DataItems = (await connection.QueryAsync<Product>(sql, parameters)).ToList();
                }
            }
            else
            {
                result.DataItems = new List<Product>();
            }

            return result;
        }
        

        /// <summary>
        /// Lấy thông tin 1 mặt hàng
        /// </summary>
        public async Task<Product?> GetAsync(int productID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT *
                           FROM Products
                           WHERE ProductID = @productID";

            return await connection.QueryFirstOrDefaultAsync<Product>(sql, new { productID });
        }

        /// <summary>
        /// Thêm mặt hàng mới
        /// </summary>
        public async Task<int> AddAsync(Product data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"INSERT INTO Products
                           (ProductName, ProductDescription, SupplierID, CategoryID,
                            Unit, Price, Photo, IsSelling)
                           VALUES
                           (@ProductName, @ProductDescription, @SupplierID, @CategoryID,
                            @Unit, @Price, @Photo, @IsSelling);
                           SELECT CAST(SCOPE_IDENTITY() as int);";

            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        /// <summary>
        /// Cập nhật mặt hàng
        /// </summary>
        public async Task<bool> UpdateAsync(Product data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"UPDATE Products
                           SET ProductName = @ProductName,
                               ProductDescription = @ProductDescription,
                               SupplierID = @SupplierID,
                               CategoryID = @CategoryID,
                               Unit = @Unit,
                               Price = @Price,
                               Photo = @Photo,
                               IsSelling = @IsSelling
                           WHERE ProductID = @ProductID";

            return await connection.ExecuteAsync(sql, data) > 0;
        }

        /// <summary>
        /// Xóa mặt hàng
        /// </summary>
        public async Task<bool> DeleteAsync(int productID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"DELETE FROM Products WHERE ProductID = @productID";

            return await connection.ExecuteAsync(sql, new { productID }) > 0;
        }

        /// <summary>
        /// Kiểm tra mặt hàng có được sử dụng trong OrderDetails hay không
        /// </summary>
        public async Task<bool> IsUsedAsync(int productID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT COUNT(*)
                           FROM OrderDetails
                           WHERE ProductID = @productID";

            int count = await connection.ExecuteScalarAsync<int>(sql, new { productID });

            return count > 0;
        }

        /// <summary>
        /// Lấy danh sách thuộc tính của mặt hàng
        /// </summary>
        public async Task<List<ProductAttribute>> ListAttributesAsync(int productID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT *
                           FROM ProductAttributes
                           WHERE ProductID = @productID
                           ORDER BY DisplayOrder";

            return (await connection.QueryAsync<ProductAttribute>(sql, new { productID })).ToList();
        }

        /// <summary>
        /// Lấy thông tin 1 thuộc tính
        /// </summary>
        public async Task<ProductAttribute?> GetAttributeAsync(long attributeID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT *
                           FROM ProductAttributes
                           WHERE AttributeID = @attributeID";

            return await connection.QueryFirstOrDefaultAsync<ProductAttribute>(sql, new { attributeID });
        }

        /// <summary>
        /// Thêm thuộc tính cho mặt hàng
        /// </summary>
        public async Task<long> AddAttributeAsync(ProductAttribute data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"INSERT INTO ProductAttributes
                           (ProductID, AttributeName, AttributeValue, DisplayOrder)
                           VALUES
                           (@ProductID, @AttributeName, @AttributeValue, @DisplayOrder);
                           SELECT CAST(SCOPE_IDENTITY() as bigint);";

            return await connection.ExecuteScalarAsync<long>(sql, data);
        }

        /// <summary>
        /// Cập nhật thuộc tính
        /// </summary>
        public async Task<bool> UpdateAttributeAsync(ProductAttribute data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"UPDATE ProductAttributes
                           SET AttributeName = @AttributeName,
                               AttributeValue = @AttributeValue,
                               DisplayOrder = @DisplayOrder
                           WHERE AttributeID = @AttributeID";

            return await connection.ExecuteAsync(sql, data) > 0;
        }

        /// <summary>
        /// Xóa thuộc tính
        /// </summary>
        public async Task<bool> DeleteAttributeAsync(long attributeID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"DELETE FROM ProductAttributes
                           WHERE AttributeID = @attributeID";

            return await connection.ExecuteAsync(sql, new { attributeID }) > 0;
        }

        /// <summary>
        /// Lấy danh sách ảnh của mặt hàng
        /// </summary>
        public async Task<List<ProductPhoto>> ListPhotosAsync(int productID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT *
                           FROM ProductPhotos
                           WHERE ProductID = @productID
                           ORDER BY DisplayOrder";

            return (await connection.QueryAsync<ProductPhoto>(sql, new { productID })).ToList();
        }

        /// <summary>
        /// Lấy thông tin 1 ảnh của mặt hàng
        /// </summary>
        public async Task<ProductPhoto?> GetPhotoAsync(long photoID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT *
                           FROM ProductPhotos
                           WHERE PhotoID = @photoID";

            return await connection.QueryFirstOrDefaultAsync<ProductPhoto>(sql, new { photoID });
        }

        /// <summary>
        /// Thêm ảnh cho mặt hàng
        /// </summary>
        public async Task<long> AddPhotoAsync(ProductPhoto data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"INSERT INTO ProductPhotos
                           (ProductID, Photo, Description, DisplayOrder, IsHidden)
                           VALUES
                           (@ProductID, @Photo, @Description, @DisplayOrder, @IsHidden);
                           SELECT CAST(SCOPE_IDENTITY() as bigint);";

            return await connection.ExecuteScalarAsync<long>(sql, data);
        }

        /// <summary>
        /// Cập nhật ảnh
        /// </summary>
        public async Task<bool> UpdatePhotoAsync(ProductPhoto data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"UPDATE ProductPhotos
                           SET Photo = @Photo,
                               Description = @Description,
                               DisplayOrder = @DisplayOrder,
                               IsHidden = @IsHidden
                           WHERE PhotoID = @PhotoID";

            return await connection.ExecuteAsync(sql, data) > 0;
        }

        /// <summary>
        /// Xóa ảnh
        /// </summary>
        public async Task<bool> DeletePhotoAsync(long photoID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"DELETE FROM ProductPhotos
                           WHERE PhotoID = @photoID";

            return await connection.ExecuteAsync(sql, new { photoID }) > 0;
        }
    }
}