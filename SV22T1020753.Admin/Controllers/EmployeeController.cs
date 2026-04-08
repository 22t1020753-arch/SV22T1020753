using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020753.BusinessLayers;
using SV22T1020753.Models.Common;
using SV22T1020753.Models.HR;
using SV22T1020753.Models.Partner;

namespace SV22T1020753.Admin.Controllers
{
    [Authorize]
    public class EmployeeController : Controller
    {
        private const int PAGESIZE = 10;
        private const string EMPLOYEE_SEARCH = "EmployeeSearchInput";
        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>(EMPLOYEE_SEARCH);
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

            var result = await HRDataService.ListEmployeesAsync(input);
            ApplicationContext.SetSessionData(EMPLOYEE_SEARCH, input);
            return View(result);
        }
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung nhân viên";
            var model = new Employee()
            {
                EmployeeID = 0

            };
            return View("Edit", model);
        }

        /// <summary>
        /// Cập nhật thông tin khách hàng
        /// </summary>
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật thông tin nhân viên";
            var model = await HRDataService.GetEmployeeAsync(id);
            if (model == null)
            {
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveData(Employee data)
        {
            ViewBag.Title = data.EmployeeID == 0 ? "Bổ sung nhân viên" : "Cập nhật thông tin nhân viên";
            //Kiểm tra tính đúng của dữ liệu
            //Sử dụng ModelState để lưu thông tin lỗi và chuyển thông báo lỗi ra view
            //Giả thiết: yêu cầu phải nhập tên, email và tỉnh thành 
            if (string.IsNullOrWhiteSpace(data.FullName))
                ModelState.AddModelError(nameof(data.FullName), "Vui lòng nhập tên nhân viên");

            if (string.IsNullOrWhiteSpace(data.Email))

                ModelState.AddModelError(nameof(data.Email), "Email không được để trống");
            else if (!await HRDataService.ValidateEmployeeEmailAsync(data.Email, data.EmployeeID))
                ModelState.AddModelError(nameof(data.Email), "Email đã có nhân viên sử dụng");
            if (string.IsNullOrEmpty(data.Address))
                ModelState.AddModelError(nameof(data.Address), "Vui lòng chọn địa chỉ");

            //Nếu dữ liệu không hợp lệ thì trả lại (cho view) để nhập lại 
            if (!ModelState.IsValid)
            {
                return View("Edit", data);
            }

            //(TÙY CHỌN) Hiệu chỉnh dữ liệu theo qui định của hệ thống
            if (string.IsNullOrWhiteSpace(data.FullName)) data.FullName = data.FullName;
            if (string.IsNullOrEmpty(data.Phone)) data.Phone = "";
            if (string.IsNullOrEmpty(data.Address)) data.Address = "";

            //Lưu dữ liệu vao ID
            if  (data.EmployeeID == 0)
            {
                await HRDataService.AddEmployeeAsync(data);
            }
            else
            {
                await HRDataService.UpdateEmployeeAsync(data);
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
                await HRDataService.DeleteEmployeeAsync(id);
                return RedirectToAction("Index");
            }


            var model = await HRDataService.GetEmployeeAsync(id);

            if (model == null)
                return RedirectToAction("Index");

            ViewBag.CanDelete = !await HRDataService.IsUsedEmployeeAsync(id);
            return View(model);
        }

        // chua lam`:
        public ActionResult ChangePassword(int id) {
        return View();
        }
        public ActionResult ChangeRole(int id)
        {
            return View();
        }
    }
}
