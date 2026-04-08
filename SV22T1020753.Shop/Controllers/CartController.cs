using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020753.BusinessLayers;
using SV22T1020753.Models.Catalog;
using SV22T1020753.Models.Sales;

namespace SV22T1020753.Shop.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        // 1. THÊM VÀO GIỎ HÀNG
        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity)
        {
            // Lấy giỏ hàng bằng ApplicationContext
            var cart = ApplicationContext.GetSessionData<List<Product>>(ApplicationContext.SHOPPING_CART) ?? new List<Product>();

            var itemInCart = cart.FirstOrDefault(p => p.ProductID == productId);

            if (itemInCart != null)
            {
                itemInCart.Quantity += quantity;
            }
            else
            {
                var product = await SV22T1020753.BusinessLayers.CatalogDataService.GetProductAsync(productId);
                if (product != null)
                {
                    product.Quantity = quantity;
                    cart.Add(product);
                }
            }

            // Lưu giỏ hàng bằng ApplicationContext
            ApplicationContext.SetSessionData(ApplicationContext.SHOPPING_CART, cart);

            TempData["SuccessMessage"] = "Đã thêm mặt hàng vào giỏ!";
            return RedirectToAction("Index");
        }

        // 2. LẤY GIỎ HÀNG TỪ SESSION RA VÀ HIỂN THỊ
        public async Task<IActionResult> Index()
        {
            // 1. Lấy giỏ hàng từ session
            var cart = ApplicationContext.GetSessionData<List<Product>>(ApplicationContext.SHOPPING_CART) ?? new List<Product>();

            // 2. Lấy danh sách tỉnh thành từ Database và nạp vào ViewBag
            ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();

            // 3. Trả về giao diện
            return View(cart);
        }

        // 3. CẬP NHẬT SỐ LƯỢNG SẢN PHẨM TRONG GIỎ
        [HttpPost]
        public IActionResult UpdateQuantityAjax(int productId, int quantity)
        {
            var cart = ApplicationContext.GetSessionData<List<Product>>(ApplicationContext.SHOPPING_CART) ?? new List<Product>();
            var item = cart.FirstOrDefault(p => p.ProductID == productId);

            if (item != null)
            {
                if (quantity <= 0)
                {
                    cart.Remove(item);
                }
                else
                {
                    item.Quantity = quantity;
                }
                ApplicationContext.SetSessionData(ApplicationContext.SHOPPING_CART, cart);
            }

            // Tính toán lại các con số
            var totalAmount = cart.Sum(p => p.Price * p.Quantity);
            var itemTotal = item != null ? (item.Price * item.Quantity) : 0;

            return Json(new
            {
                success = true,
                itemTotal = itemTotal.ToString("N0"),      // Ví dụ: "50.000"
                totalAmount = totalAmount.ToString("N0"),  // Ví dụ: "150.000"
                cartCount = cart.Count
            });
        }
        // 4. XÓA 1 SẢN PHẨM KHỎI GIỎ HÀNG
        public IActionResult RemoveFromCart(int productId)
        {
            // Lấy giỏ hàng hiện tại ra
            var cart = ApplicationContext.GetSessionData<List<Product>>(ApplicationContext.SHOPPING_CART) ?? new List<Product>();

            // Tìm sản phẩm cần xóa
            var itemInCart = cart.FirstOrDefault(p => p.ProductID == productId);

            if (itemInCart != null)
            {
                // Xóa khỏi danh sách
                cart.Remove(itemInCart);

                // Lưu lại giỏ hàng
                ApplicationContext.SetSessionData(ApplicationContext.SHOPPING_CART, cart);
                TempData["SuccessMessage"] = "Đã xóa sản phẩm khỏi giỏ hàng!";
            }

            return RedirectToAction("Index");
        }

        // 5. THANH TOÁN (ĐẶT HÀNG)
        [HttpPost]
        public async Task<IActionResult> Checkout(string deliveryProvince, string deliveryAddress)
        {
            try
            {
                // 1. Lấy giỏ hàng từ Session
                var cart = ApplicationContext.GetSessionData<List<Product>>(ApplicationContext.SHOPPING_CART) ?? new List<Product>();

                if (cart.Count == 0)
                {
                    TempData["ErrorMessage"] = "Giỏ hàng trống, không thể lập đơn hàng!";
                    return RedirectToAction("Index");
                }

                // 2. Kiểm tra thông tin giao hàng
                if (string.IsNullOrWhiteSpace(deliveryProvince) || string.IsNullOrWhiteSpace(deliveryAddress))
                {
                    TempData["ErrorMessage"] = "Vui lòng nhập đầy đủ Tỉnh/Thành và Địa chỉ giao hàng!";
                    return RedirectToAction("Index");
                }

                // 3. Lấy CustomerID của khách hàng đang đăng nhập
                // Trong hàm Login trước đó, bạn đã lưu UserId vào Claim, giờ ta lấy ra:
                int customerID = 0;
                var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value;

                if (!string.IsNullOrEmpty(userIdClaim))
                {
                    customerID = Convert.ToInt32(userIdClaim);
                }
                else
                {
                    // Nếu không có mã khách hàng thì bắt đăng nhập lại
                    return RedirectToAction("Login", "Account");
                }

                // 4. KHỞI TẠO ĐƠN HÀNG (Giống hệt cách làm bên Admin)
                var order = new Order()
                {
                    CustomerID = customerID,
                    DeliveryProvince = deliveryProvince,
                    DeliveryAddress = deliveryAddress
                };

                // Lưu đơn hàng vào bảng Orders và lấy mã OrderID vừa tạo ra
                int orderID = await SalesDataService.AddOrderAsync(order);

                if (orderID > 0)
                {
                    // 5. LƯU CHI TIẾT ĐƠN HÀNG (Duyệt qua giỏ hàng và lưu vào bảng OrderDetails)
                    foreach (var item in cart)
                    {
                        var detail = new OrderDetail()
                        {
                            OrderID = orderID,
                            ProductID = item.ProductID,
                            Quantity = item.Quantity,
                            SalePrice = item.Price // Lưu ý: Ở bảng Product là thuộc tính Price
                        };

                        await SalesDataService.AddDetailAsync(detail);
                    }

                    // 6. ĐẶT HÀNG THÀNH CÔNG -> XÓA TRỐNG GIỎ HÀNG
                    ApplicationContext.SetSessionData(ApplicationContext.SHOPPING_CART, new List<Product>());

                    TempData["SuccessMessage"] = $"Đã đặt hàng thành công! Mã đơn hàng của bạn là #{orderID}";
                    return RedirectToAction("Index", "Home"); // Hoặc chuyển hướng đến trang Xem lịch sử đơn hàng
                }
                else
                {
                    TempData["ErrorMessage"] = "Lỗi hệ thống: Không thể khởi tạo đơn hàng lúc này.";
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Có lỗi xảy ra: " + ex.Message;
                return RedirectToAction("Index");
            }
        }
    }
}