using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020753.BusinessLayers;
using SV22T1020753.Models.Catalog;
using SV22T1020753.Models.Common;
using SV22T1020753.Models.Partner;

namespace SV22T1020753.Admin.Controllers
{
    [Authorize]
    public class CategoryController : Controller
    {
        private const int PAGESIZE = 10;
        private const string CATEGORY_SEARCH = "CategorySearchInput";
        /// <summary>
        /// Hiển thị và tìm kiếm loại hàng
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>(CATEGORY_SEARCH);
            if (input == null)
            {
                input = new PaginationSearchInput()
                {
                    Page = 1,
                    PageSize = PAGESIZE,
                    SearchValue = ""
                };
            }

            return View(input);
        }
        /// <summary>
        /// Tìm kiếm và trả về PartialView danh sách khách hàng
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Search(PaginationSearchInput input)
        {

            var result = await CatalogDataService.ListCategoriesAsync(input);
            ApplicationContext.SetSessionData(CATEGORY_SEARCH, input);

            return View(result);
        }
        /// <summary>
        /// Bổ sung loại hàng
        /// </summary>
        /// <returns></returns>
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung khách hàng";
            var model = new Category()
            {
                CategoryID = 0

            };
            return View("Edit", model);
        }

        /// <summary>
        /// Cập nhật thông tin khách hàng
        /// </summary>
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật thông tin khách hàng";
            var model = await CatalogDataService.GetCategoryAsync(id);
            if (model == null)
            {
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveData(Category data)
        {
            ViewBag.Title = data.CategoryID == 0 ? "Bổ sung khách hàng" : "Cập nhật thông tin khách hàng";
            //Kiểm tra tính đúng của dữ liệu
            //Sử dụng ModelState để lưu thông tin lỗi và chuyển thông báo lỗi ra view
            //Giả thiết: yêu cầu phải nhập tên, email và tỉnh thành 
            if (string.IsNullOrWhiteSpace(data.CategoryName))
                ModelState.AddModelError(nameof(data.CategoryName), "Vui lòng nhập tên loại hàng");
            if (string.IsNullOrEmpty(data.Description))
                ModelState.AddModelError(nameof(data.Description), "Vui lòng nhập mô tả ");

            //Nếu dữ liệu không hợp lệ thì trả lại (cho view) để nhập lại 
            if (!ModelState.IsValid)
            {
                return View("Edit", data);
            }

            //(TÙY CHỌN) Hiệu chỉnh dữ liệu theo qui định của hệ thống
            if (string.IsNullOrWhiteSpace(data.CategoryName)) data.CategoryName = data.CategoryName;
            if (string.IsNullOrEmpty(data.Description)) data.Description = "";

            //Lưu dữ liệu vao ID
            if (data.CategoryID == 0)
            {
                await CatalogDataService.AddCategoryAsync(data);
            }
            else
            {
                await CatalogDataService.UpdateCategoryAsync(data);
            }
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Xóa thông tin khách hàng
        /// </summary>
        public async Task<IActionResult> Delete(int id)
        {
            //POST: Thực hiện xóa dữ liệu
            if (Request.Method == "POST")
            {
                await CatalogDataService.DeleteCategoryAsync(id);
                return RedirectToAction("Index");
            }
            //GET: lấy dữ liệu cần xóa để hiển thị
            var model = await CatalogDataService.GetCategoryAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            ViewBag.CanDelete = !await CatalogDataService.IsUsedCategoryAsync(id);
            return View(model);

        }
    }

}
