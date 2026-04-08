using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020753.BusinessLayers;
using SV22T1020753.Models.Partner;
using System.ComponentModel.DataAnnotations;
using LiteCommerce.Shop;
namespace SV22T1020753.Shop.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        // ================= LOGIN =================
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Login(string email, string password, string returnUrl = "")
        {
            try
            {
                // Validate
                if (string.IsNullOrWhiteSpace(email))
                {
                    ModelState.AddModelError("", "Vui lòng nhập email!");
                    return View();
                }

                var emailChecker = new EmailAddressAttribute();
                if (!emailChecker.IsValid(email))
                {
                    ModelState.AddModelError("", "Email không hợp lệ!");
                    return View();
                }

                if (string.IsNullOrWhiteSpace(password))
                {
                    ModelState.AddModelError("", "Vui lòng nhập mật khẩu!");
                    return View();
                }

                // HASH PASSWORD
                string hashedPassword = CryptHelper.HashMD5(password);

                // GỌI AUTHORIZE
                var customer = await PartnerDataService.AuthorizeCustomerAsync(email, hashedPassword);

                if (customer == null)
                {
                    ModelState.AddModelError("", "Sai tài khoản hoặc mật khẩu!");
                    return View();
                }

                // TẠO COOKIE
                var userData = new WebUserData()
                {
                    UserId = customer.CustomerID.ToString(),
                    UserName = customer.CustomerName,
                    DisplayName = customer.CustomerName,
                    Email = customer.Email,
                    Photo = "user.png",
                    Roles = new List<string> { "Customer" }
                };

                var principal = userData.CreatePrincipal();

                await HttpContext.SignInAsync(principal);

                // Redirect
                if (!string.IsNullOrWhiteSpace(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                return View();
            }
        }
        // ================= LOGOUT =================
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync();
            return RedirectToAction("Login");
        }

        // ================= REGISTER =================
        [HttpGet]
        public async Task<IActionResult> Register()
        {
            ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(Customer data)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(data.CustomerName) || string.IsNullOrWhiteSpace(data.Password))
                {
                    ModelState.AddModelError("", "Vui lòng nhập đầy đủ thông tin.");
                    ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
                    return View(data);
                }

                var emailValidator = new EmailAddressAttribute();
                if (!emailValidator.IsValid(data.CustomerName))
                {
                    ModelState.AddModelError("", "Email không hợp lệ!");
                    ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
                    return View(data);
                }

                // Đồng bộ email
                data.Email = data.CustomerName;

                // HASH PASSWORD (QUAN TRỌNG)
                data.Password = CryptHelper.HashMD5(data.Password);

                int id = await PartnerDataService.AddCustomerAsync(data);

                if (id <= 0)
                {
                    ModelState.AddModelError("", "Email đã tồn tại!");
                    ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
                    return View(data);
                }

                return RedirectToAction("Register");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi hệ thống: " + ex.Message);
                ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
                return View(data);
            }
        }
        // ================= PROFILE =================
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var user = User.GetUserData();
            if (user == null)
                return RedirectToAction("Login");

            var customer = await PartnerDataService.GetCustomerByEmailAsync(user.Email);

            ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
            return View(customer);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Profile(Customer data)
        {
            try
            {
                bool result = await PartnerDataService.UpdateCustomerAsync(data);

                if (result)
                {
                    // UPDATE COOKIE đúng chuẩn Admin
                    var userData = new WebUserData()
                    {
                        UserId = data.CustomerID.ToString(),
                        UserName = data.Email,
                        DisplayName = data.CustomerName,
                        Email = data.Email,
                        Photo = "user.png",
                        Roles = new List<string> { "Customer" }
                    };

                    var principal = userData.CreatePrincipal();
                    await HttpContext.SignInAsync(principal);

                    TempData["SuccessMessage"] = "Cập nhật thành công!";
                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError("", "Không thể cập nhật.");
                ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
                return View(data);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi: " + ex.Message);
                ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
                return View(data);
            }
        }

        // ================= CHANGE PASSWORD =================
        [Authorize]
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult>ChangePassword(string oldPassword, string newPassword, string confirmPassword)
        {
            try
            {
                // 1. Validate
                if (string.IsNullOrEmpty(oldPassword))
                    ModelState.AddModelError("oldPassword", "Nhập mật khẩu cũ");

                if (string.IsNullOrEmpty(newPassword))
                    ModelState.AddModelError("newPassword", "Nhập mật khẩu mới");

                if (string.IsNullOrEmpty(confirmPassword))
                    ModelState.AddModelError("confirmPassword", "Nhập lại mật khẩu");

                if (!string.IsNullOrEmpty(newPassword) && !newPassword.Equals(confirmPassword))
                    ModelState.AddModelError("confirmPassword", "Xác nhận mật khẩu không khớp");

                if (!ModelState.IsValid)
                    return View();

                // 2. Lấy user
                var user = User.GetUserData();
                if (user == null)
                    return RedirectToAction("Login");

                string email = user.Email;

                // 3. Kiểm tra mật khẩu cũ
                string hashedOld = CryptHelper.HashMD5(oldPassword);
                var customer = await PartnerDataService.AuthorizeCustomerAsync(email, hashedOld);

                if (customer == null)
                {
                    ModelState.AddModelError("oldPassword", "Mật khẩu cũ không đúng");
                    return View();
                }

                if (oldPassword == newPassword)
                {
                    ModelState.AddModelError("newPassword", "Mật khẩu mới không được trùng mật khẩu cũ");
                    return View();
                }

                // 4. Update password
                string hashedNew = CryptHelper.HashMD5(newPassword);
                bool result = await PartnerDataService.ChangePasswordCustomerAsync(email, hashedNew);

                if (result)
                {
                    TempData["SuccessMessage"] = "Đổi mật khẩu thành công!";
                    return RedirectToAction("ChangePassword"); 
                }

                ModelState.AddModelError("", "Không thể cập nhật mật khẩu.");
                return View();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi hệ thống: " + ex.Message);
                return RedirectToAction("ChangePassword");
            }
        }
    }
}