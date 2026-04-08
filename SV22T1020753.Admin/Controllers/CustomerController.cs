using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020753.Models.Common;
using SV22T1020753.Models.Partner;

namespace SV22T1020753.Admin.Controllers
{
    [Authorize]
    public class CustomerController : Controller
    {
        private const int PAGESIZE = 10;
        private const string CUSTOMER_SEARCH = "CustomerSearchInput";

        /// <summary>
        /// Trang danh sách khách hàng, kèm form tìm kiếm
        /// </summary>
        public IActionResult Index()
        {
            try
            {
                var input = ApplicationContext.GetSessionData<PaginationSearchInput>(CUSTOMER_SEARCH);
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
            catch (Exception ex) {
                return View();
            }
           
        }
        /// <summary>
        /// Tìm kiếm và trả về PartialView danh sách khách hàng
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Search(PaginationSearchInput input)
        {
            try
            {
                var result = await PartnerDataService.ListCustomersAsync(input);
                ApplicationContext.SetSessionData(CUSTOMER_SEARCH, input);

                return View(result);
            }
            catch (Exception ex) {
                return View();
            }
            
        }

        /// <summary>
        /// Bổ sung khách hàng
        /// </summary>
        public IActionResult Create()
        {
            try
            {
                ViewBag.Title = "Bổ sung khách hàng";
                var model = new Customer()
                {
                    CustomerID = 0

                };
                return View("Edit", model);
            }
            catch (Exception ex) {
                return View();
            }
           
        }

        /// <summary>
        /// Cập nhật thông tin khách hàng
        /// </summary>
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                ViewBag.Title = "Cập nhật thông tin khách hàng";
                var model = await PartnerDataService.GetCustomerAsync(id);
                if (model == null)
                {
                    return RedirectToAction("Index");
                }
                return View(model);
            }
            catch (Exception ex) {
                return View();
            }
            
        }

        [HttpPost]
        public async Task<IActionResult> SaveData(Customer data) 
        {
            try
            {
                ViewBag.Title = data.CustomerID == 0 ? "Bổ sung khách hàng" : "Cập nhật thông tin khách hàng";

                if (string.IsNullOrWhiteSpace(data.CustomerName))
                    ModelState.AddModelError(nameof(data.CustomerName), "Vui lòng nhập tên khách hàng");
                if (string.IsNullOrWhiteSpace(data.Email))

                    ModelState.AddModelError(nameof(data.Email), "Email không được để trống");
                else if (!await PartnerDataService.ValidatelCustomerEmailAsync(data.Email, data.CustomerID))
                    ModelState.AddModelError(nameof(data.Email), "Email đã có khách hàng sử dụng");
                if (string.IsNullOrEmpty(data.Province))
                    ModelState.AddModelError(nameof(data.Province), "Vui lòng chọn tỉnh/thành");

                if (!ModelState.IsValid)
                {
                    return View("Edit", data);
                }

                if (string.IsNullOrWhiteSpace(data.ContactName)) data.ContactName = data.CustomerName;
                if (string.IsNullOrEmpty(data.Phone)) data.Phone = "";
                if (string.IsNullOrEmpty(data.Address)) data.Address = "";

                if (data.CustomerID == 0)
                {
                    await PartnerDataService.AddCustomerAsync(data);
                }
                else
                {
                    await PartnerDataService.UpdateCustomerAsync(data);
                }
                return RedirectToAction("Index");

            }
            catch (Exception ex) {
                return View();
            }
            
        }

        /// <summary>
        /// Xóa thông tin khách hàng
        /// </summary>
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (Request.Method == "POST")
                {
                    await PartnerDataService.DeleteCustomerAsync(id);
                    return RedirectToAction("Index");
                }
                var model = await PartnerDataService.GetCustomerAsync(id);
                if (model == null)
                    return RedirectToAction("Index");

                ViewBag.CanDelete = !await PartnerDataService.IsUsedCustomerAsync(id);

                return View(model);
            }
            catch (Exception ex) {
                return View();
            }
            
        }

        /// <summary>
        /// Đổi mật khẩu khách hàng
        /// </summary>
        public IActionResult ChangePassword(int id)
        {
            return View();
        }
    }
}