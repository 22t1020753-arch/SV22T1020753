using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020753.BusinessLayers;
using SV22T1020753.Models.Common;
using SV22T1020753.Models.Sales;
using System.Linq;
using System.Threading.Tasks;

namespace SV22T1020753.Shop.Controllers 
{
    [Authorize] 
    public class OrderController : Controller
    {
        /// <summary>
        /// Hiển thị danh sách đơn hàng của khách hàng đang đăng nhập
        /// </summary>
        public async Task<IActionResult> Index()
        {
            try
            {
                // Lấy CustomerID từ người dùng đang đăng nhập
                var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value;
                if (string.IsNullOrEmpty(userIdClaim))
                {
                    return RedirectToAction("Login", "Account");
                }
                int customerID = Convert.ToInt32(userIdClaim);

                // GỌI HÀM LẤY ĐƠN HÀNG (Giả định bạn đã có hàm này trong SalesDataService)
                // Lưu ý: Nếu BusinessLayer chưa có hàm này, bạn sẽ cần phải viết thêm một hàm 
                // truy vấn Database lấy Order theo CustomerID.
                var orders = await SalesDataService.ListOrdersByCustomerAsync(customerID);

                return View(orders);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi lấy dữ liệu đơn hàng.";
                return View(new List<OrderViewInfo>());
            }
        }

        /// <summary>
        /// Hiển thị chi tiết 1 đơn hàng cụ thể
        /// </summary>
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0) return RedirectToAction("Index");

            var order = await SalesDataService.GetOrderAsync(id);
            if (order == null) return RedirectToAction("Index");

            // Bảo mật: Đảm bảo đơn hàng này đúng là của ông khách đang đăng nhập
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value;
            if (order.CustomerID.ToString() != userIdClaim)
            {
                return Forbid(); // Trả về lỗi 403 nếu cố tình xem đơn của người khác
            }

            var details = await SalesDataService.ListDetailsAsync(id);
            ViewBag.OrderDetails = details;

            return View(order);
        }
    }
}