using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020753.Models.Common;
using SV22T1020753.Models.Partner;

namespace SV22T1020753.Admin.Controllers
{
    [Authorize]
    public class SupplierController : Controller
    {
        private const int PAGESIZE = 10;
        private const string SUPPLIER_SEARCH = "SupplierSearchInput";
        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>(SUPPLIER_SEARCH);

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
            var result = await PartnerDataService.ListSuppliersAsync(input);
            ApplicationContext.SetSessionData(SUPPLIER_SEARCH, input);
            return View(result);
        }
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung nhà cung cấp";
            var model = new Supplier()
            {
                SupplierID = 0
            };
            return View("Edit",model);
        }
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật thông tin khách hàng";
            var model = await PartnerDataService.GetSupplierAsync(id);
            if (model == null)
            {
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveData(Supplier data)
        {
            ViewBag.Title = data.SupplierID == 0 ? "Bổ sung Nhà Cung Cấp" : "Cập nhật thông tin Nhà Cung Cấp";
            //Kiểm tra tính đúng của dữ liệu
            //Sử dụng ModelState để lưu thông tin lỗi và chuyển thông báo lỗi ra view
            //Giả thiết: yêu cầu phải nhập tên, email và tỉnh thành 
            if (string.IsNullOrWhiteSpace(data.SupplierName))
                ModelState.AddModelError(nameof(data.SupplierName), "Vui lòng nhập tên Nhà Cung Cấp");
            if (string.IsNullOrWhiteSpace(data.Email))

                ModelState.AddModelError(nameof(data.Email), "Email không được để trống");
            if (string.IsNullOrEmpty(data.Province))
                ModelState.AddModelError(nameof(data.Province), "Vui lòng chọn tỉnh/thành");

            //Nếu dữ liệu không hợp lệ thì trả lại (cho view) để nhập lại 
            if (!ModelState.IsValid)
            {
                return View("Edit", data);
            }

            //(TÙY CHỌN) Hiệu chỉnh dữ liệu theo qui định của hệ thống
            if (string.IsNullOrWhiteSpace(data.ContactName)) data.ContactName = data.SupplierName;
            if (string.IsNullOrEmpty(data.Phone)) data.Phone = "";
            if (string.IsNullOrEmpty(data.Address)) data.Address = "";

            //Lưu dữ liệu vao ID
            if (data.SupplierID == 0)
            {
                await PartnerDataService.AddSupplierAsync(data);
            }
            else
            {
                await PartnerDataService.UpdateSupplierAsync(data);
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
                await PartnerDataService.DeleteSupplierAsync(id);
                return RedirectToAction("Index");
            }
            //GET: lấy dữ liệu cần xóa để hiển thị
            var model = await PartnerDataService.GetSupplierAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            ViewBag.CanDelete = !await PartnerDataService.IsUsedSupplierAsync(id);

            return View(model);
        }

    }
}
