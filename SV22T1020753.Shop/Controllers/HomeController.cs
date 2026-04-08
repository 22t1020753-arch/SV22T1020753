using Microsoft.AspNetCore.Mvc;
using SV22T1020753.BusinessLayers;
using SV22T1020753.Models.Catalog;
using SV22T1020753.Models.Common;
using System.Threading.Tasks;

namespace SV22T1020753.Shop.Controllers
{
    public class HomeController : Controller
    {
        private const int PageSize = 12;

        public async Task<IActionResult> Index(int page = 1, string searchValue = "", int categoryId = 0, decimal minPrice = 0, decimal maxPrice = 0)
        {
            // 1. Dữ liệu đầu vào để tìm kiếm Sản phẩm
            var input = new ProductSearchInput()
            {
                Page = page,
                PageSize = PageSize,
                SearchValue = searchValue ?? "",
                CategoryID = categoryId,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                SupplierID = 0
            };

            // 2. Lấy danh sách sản phẩm
            var result = await CatalogDataService.ListProductsAsync(input);

            // 3. Lấy danh sách Loại hàng (Categories) từ Database để đẩy ra Form tìm kiếm
            var categoryInput = new PaginationSearchInput { Page = 1, PageSize = 100, SearchValue = "" };
            var categories = await CatalogDataService.ListCategoriesAsync(categoryInput);
            ViewBag.Categories = categories.DataItems;

            // 4. Lưu lại các tham số trên ViewBag để giữ trạng thái Form
            ViewBag.SearchValue = input.SearchValue;
            ViewBag.CategoryID = input.CategoryID;
            ViewBag.MinPrice = input.MinPrice == 0 ? "" : input.MinPrice.ToString();
            ViewBag.MaxPrice = input.MaxPrice == 0 ? "" : input.MaxPrice.ToString();

            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id = 0)
        {
            var  product = await SV22T1020753.BusinessLayers.CatalogDataService.GetProductAsync(id);

            if (product == null)
            {
                return RedirectToAction("Index", "Home");
            }
             ViewBag.Photos = CatalogDataService.ListPhotosAsync(id);
             ViewBag.Attributes = CatalogDataService.ListAttributesAsync(id);
            return View(product);
        }

    }
}