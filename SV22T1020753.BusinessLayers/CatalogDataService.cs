using SV22T1020753.DataLayers.Interfaces;
using SV22T1020753.DataLayers.SQLServer;
using SV22T1020753.Models.Catalog;
using SV22T1020753.Models.Common;

namespace SV22T1020753.BusinessLayers
{
    public static class CatalogDataService
    {
        private static readonly IProductRepository productDB;
        private static readonly IGenericRepository<Category> categoryDB;

        static CatalogDataService()
        {
            categoryDB = new CategoryRepository(Configuration.connectionString);
            productDB = new ProductRepository(Configuration.connectionString);
        }

        #region Category
        public static async Task<PagedResult<Category>> ListCategoriesAsync(PaginationSearchInput input)
        {
            return await categoryDB.ListAsync(input);
        }
        public static async Task<Category?> GetCategoryAsync(int CategoryID)
        {
            return await categoryDB.GetAsync(CategoryID);
        }
        public static async Task<int> AddCategoryAsync(Category data)
        {
            return await categoryDB.AddAsync(data);
        }
        public static async Task<bool> UpdateCategoryAsync(Category data)
        {
            return await categoryDB.UpdateAsync(data);
        }
        public static async Task<bool> DeleteCategoryAsync(int CategoryID)
        {
            if (await categoryDB.IsUsed(CategoryID))
                return false;
            return await categoryDB.DeleteAsync(CategoryID);
        }
        public static async Task<bool> IsUsedCategoryAsync(int CategoryID)
        {
            return await categoryDB.IsUsed(CategoryID);
        }
        #endregion

        #region Product
        // HÀM NÀY ĐÃ BAO GỒM TÌM KIẾM VÀ PHÂN TRANG RỒI NHÉ
        public static async Task<PagedResult<Product>> ListProductsAsync(ProductSearchInput input)
        {
            return await productDB.ListAsync(input);
        }
        public static async Task<Product?> GetProductAsync(int productID)
        {
            return await productDB.GetAsync(productID);
        }
        public static async Task<int> AddProductAsync(Product data)
        {
            return await productDB.AddAsync(data);
        }
        public static async Task<bool> UpdateProductAsync(Product data)
        {
            return await productDB.UpdateAsync(data);
        }
        public static async Task<bool> DeleteProductAsync(int productID)
        {
            if (await productDB.IsUsedAsync(productID))
                return false;
            return await productDB.DeleteAsync(productID);
        }
        public static async Task<bool> IsUsedProductAsync(int productID)
        {
            return await productDB.IsUsedAsync(productID);
        }
        #endregion

        #region ProductAttribute
        public static async Task<List<ProductAttribute>> ListAttributesAsync(int productID)
        {
            return await productDB.ListAttributesAsync(productID);
        }
        public static async Task<ProductAttribute?> GetAttributeAsync(long attributeID)
        {
            return await productDB.GetAttributeAsync(attributeID);
        }
        public static async Task<long> AddAttributeAsync(ProductAttribute data)
        {
            return await productDB.AddAttributeAsync(data);
        }
        public static async Task<bool> UpdateAttributeAsync(ProductAttribute data)
        {
            return await productDB.UpdateAttributeAsync(data);
        }
        public static async Task<bool> DeleteAttributeAsync(long attributeID)
        {
            return await productDB.DeleteAttributeAsync(attributeID);
        }
        #endregion

        #region ProductPhoto
        public static async Task<List<ProductPhoto>> ListPhotosAsync(int productID)
        {
            return await productDB.ListPhotosAsync(productID);
        }
        public static async Task<ProductPhoto?> GetPhotoAsync(long photoID)
        {
            return await productDB.GetPhotoAsync(photoID);
        }
        public static async Task<long> AddPhotoAsync(ProductPhoto data)
        {
            return await productDB.AddPhotoAsync(data);
        }
        public static async Task<bool> UpdatePhotoAsync(ProductPhoto data)
        {
            return await productDB.UpdatePhotoAsync(data);
        }
        public static async Task<bool> DeletePhotoAsync(long photoID)
        {
            return await productDB.DeletePhotoAsync(photoID);
        }
        #endregion
    }
}