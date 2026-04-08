using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020753.Models.Common;
using SV22T1020753.Models.Partner;

namespace SV22T1020753.Admin.Controllers
{
    [Authorize]
    public class ShipperController : Controller
    {
        private const int PAGESIZE = 10;
        private const string SHIPPER_SEARCH = "ShipperSearchInput";
        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>(SHIPPER_SEARCH);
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
        public async Task<IActionResult> Search(PaginationSearchInput input)
        {

            var result = await PartnerDataService.ListShippersAsync(input);
            ApplicationContext.SetSessionData(SHIPPER_SEARCH, input);
            return View(result);
        }
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung Shipper";
            var model = new Shipper()
            {
                ShipperID = 0

            };
            return View("Edit", model);
        }

        /// <summary>
        /// Cập nhật thông tin khách hàng
        /// </summary>
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật thông tin Shipper";
            var model = await PartnerDataService.GetShipperAsync(id);
            if (model == null)
            {
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveData(Shipper data)
        {
            ViewBag.Title = data.ShipperID == 0 ? "Bổ sung Shipper" : "Cập nhật thông tin Shipper";
            //Kiểm tra tính đúng của dữ liệu
            //Sử dụng ModelState để lưu thông tin lỗi và chuyển thông báo lỗi ra view
            //Giả thiết: yêu cầu phải nhập tên, email và tỉnh thành 
            if (string.IsNullOrWhiteSpace(data.ShipperName))
                ModelState.AddModelError(nameof(data.ShipperName), "Vui lòng nhập tên Shipper");

            if (string.IsNullOrEmpty(data.Phone))
                ModelState.AddModelError(nameof(data.Phone), "Vui lòng nhập số điện thoại");


            //Nếu dữ liệu không hợp lệ thì trả lại (cho view) để nhập lại 
            if (!ModelState.IsValid)
            {
                return View("Edit", data);
            }

            //(TÙY CHỌN) Hiệu chỉnh dữ liệu theo qui định của hệ thống
            if (string.IsNullOrWhiteSpace(data.ShipperName)) data.ShipperName = data.ShipperName;
            if (string.IsNullOrEmpty(data.Phone)) data.Phone = "";

            //Lưu dữ liệu vao ID
            if (data.ShipperID == 0)
            {
                await PartnerDataService.AddShipperAsync(data);
            }
            else
            {
                await PartnerDataService.UpdateShipperAsync(data);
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
                await PartnerDataService.DeleteShipperAsync(id);
                return RedirectToAction("Index");
            }
            //GET: lấy dữ liệu cần xóa để hiển thị
            var model = await PartnerDataService.GetShipperAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            ViewBag.CanDelete = !await PartnerDataService.IsUsedShipperAsync(id);

            return View(model);
        }
    }
}
