using LiteCommerce.Admin;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020753.BusinessLayers;
using SV22T1020753.Models.Security;

namespace SV22T1020753.Admin.Controllers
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
        public async Task<IActionResult> Login(string username, string password)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(username))
                    return Json(new { success = false, message = "Vui lòng nhập Email." });

                if (string.IsNullOrWhiteSpace(password))
                    return Json(new { success = false, message = "Vui lòng nhập mật khẩu." });

                if (password.Length < 6)
                    return Json(new { success = false, message = "Mật khẩu >= 6 ký tự." });

                string hashedPassword = CryptHelper.HashMD5(password);
                var employee = await SecurityDataService.AuthorizeEmployeeAsync(username, hashedPassword);

                if (employee == null)
                    return Json(new { success = false, message = "Sai tài khoản hoặc mật khẩu!" });

                // Tạo cookie
                var userData = new WebUserData()
                {
                    UserId = employee.UserId,
                    UserName = employee.UserName,
                    DisplayName = employee.DisplayName,
                    Email = employee.Email,
                    Photo = employee.Photo,
                    Roles = employee.RoleNames.Split(',').ToList()

                };

                var principal = userData.CreatePrincipal();

                await HttpContext.SignInAsync( principal);

                return Json(new
                {
                    success = true,
                    message = "Đăng nhập thành công!",
                    redirectUrl = Url.Action("Index", "Home")
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        // ================= LOGOUT =================
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();

         
            await HttpContext.SignOutAsync();

            return RedirectToAction("Login");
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
        public async Task<IActionResult> ChangePassword(string oldPassword, string newPassword, string confirmPassword)
        {
            try
            {
                if (string.IsNullOrEmpty(oldPassword))
                    return Json(new { success = false, field = "oldPassword", message = "Nhập mật khẩu cũ" });

                if (string.IsNullOrEmpty(newPassword))
                    return Json(new { success = false, field = "newPassword", message = "Nhập mật khẩu mới" });

                if (string.IsNullOrEmpty(confirmPassword))
                    return Json(new { success = false, field = "confirmPassword", message = "Nhập lại mật khẩu" });

                if (newPassword != confirmPassword)
                    return Json(new { success = false, field = "confirmPassword", message = "Không khớp" });

                var userData = User.GetUserData();
                if (userData == null) {
                    return Json(new { success = false, redirect = "/Account/Login" });
                }
                    

                string hashedOld = CryptHelper.HashMD5(oldPassword);
                var user = await SecurityDataService.AuthorizeEmployeeAsync(userData.UserName, hashedOld);

                if (user == null)
                    return Json(new { success = false, field = "oldPassword", message = "Sai mật khẩu" });

                if (oldPassword == newPassword)
                    return Json(new { success = false, field = "newPassword", message = "Không được trùng mật khẩu cũ" });

                string hashedNew = CryptHelper.HashMD5(newPassword);
                bool result = await SecurityDataService.ChangePasswordEmployeeAsync(userData.UserName, hashedNew);

                if (!result)
                    return Json(new { success = false, message = "Không thể cập nhật" });

                return Json(new { success = true, message = "Đổi mật khẩu thành công!" });
            }
            catch
            {
                return Json(new { success = false, message = "Lỗi hệ thống" });
            }
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}