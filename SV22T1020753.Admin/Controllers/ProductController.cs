using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020753.BusinessLayers;
using SV22T1020753.Models.Catalog;

namespace SV22T1020753.Admin.Controllers
{
    [Authorize]

    //Cung cấp các chức năng quản lý dữ liệu liên quan đến mặt hàng
    public class ProductController : Controller
    {

        private const int PageSize = 10;
        private const String PRODUCT_SEARCH = "ProDuctsSearchInput";
        private const String PRODUCTAttribute_SEARCH = "ProDuctsAttributeSearchInput";
        private const String PRODUCTPhoto_SEARCH = "ProDuctsPhotoSearchInput";
        /// <summary>
        /// Hiển thị danh sách sản phẩm và tìm kiếm
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
            try
            {
                var input = ApplicationContext.GetSessionData<ProductSearchInput>(PRODUCT_SEARCH);
                if (input == null)
                {
                    input = new ProductSearchInput()
                    {
                        Page = 1,
                        PageSize = PageSize,
                        SearchValue = "",
                    };
                }


                return View(input);
            }
            catch (Exception ex) {
                return View();
            }
            
        }

        [HttpGet]
        public async Task<IActionResult> Search(ProductSearchInput input)
        {
            try
            {
                var result = await CatalogDataService.ListProductsAsync(input);
                ApplicationContext.SetSessionData(PRODUCT_SEARCH, input);
                return View(result);
            }
            catch (Exception ex) {
                return View();
            }
            
        }






        [HttpPost]
        public async Task<IActionResult> ToggleSelling(int id)
        {
            try
            {
                var product = await CatalogDataService.GetProductAsync(id);
                if (product != null)
                {
                    product.IsSelling = !product.IsSelling;
                    await CatalogDataService.UpdateProductAsync(product);
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex) {
                return View();
            }
           
        }


        /// <summary>
        /// Bổ sung sản phẩmm
        /// </summary>
        /// <returns></returns>
        public IActionResult Create()
        {
            try
            {
                ViewBag.Title = "Bổ sung mặt hàng";
                var model = new Product()
                {
                    ProductID = 0,
                    IsSelling = true
                };
                return View("Edit", model);
            }
            catch (Exception ex) {
                return View();
            }
           
        }
        public IActionResult Detail(int id)
        {
            return View();
        }
        /// <summary>
        /// Cập nhập thông tin của mặt hàng
        /// </summary>
        /// <param name="id"> Mã của mặt hàng cần cập nhập thông tin</param>
        /// <returns></returns>

        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                ViewBag.Title = "Cập nhật thông tin mặt hàng";
                var model = await CatalogDataService.GetProductAsync(id);
                if (model == null) return RedirectToAction("Index");

                return View(model);
            }
            catch (Exception ex) {
                return View();
            }
            
        }
        /// <summary>
        /// Xóa mặt hàng
        /// </summary>
        /// <param name="id">Mã mặt hàng cần xóa</param>
        /// <returns></returns>


        [HttpPost]
        public async Task<IActionResult> SaveData(Product data, IFormFile? uploadPhoto)
        {
            try
            {
                ViewBag.Title = data.ProductID == 0 ? "Bổ sung mặt hàng" : "Cập nhật thông tin mặt hàng";

                // Validation
                if (string.IsNullOrWhiteSpace(data.ProductName))
                    ModelState.AddModelError(nameof(data.ProductName), "Vui lòng nhập tên mặt hàng");

                if (string.IsNullOrWhiteSpace(data.Unit))
                    ModelState.AddModelError(nameof(data.Unit), "Vui lòng nhập đơn vị tính");

                if (data.CategoryID == 0 || data.CategoryID == null)
                    ModelState.AddModelError(nameof(data.CategoryID), "Vui lòng chọn loại hàng");

                if (data.SupplierID == 0 || data.SupplierID == null)
                    ModelState.AddModelError(nameof(data.SupplierID), "Vui lòng chọn nhà cung cấp");

                if (data.Price <= 0)
                    ModelState.AddModelError(nameof(data.Price), "Giá mặt hàng phải lớn hơn 0");

                if (!ModelState.IsValid)
                    return View("Edit", data);

                // Xử lý upload ảnh
                if (uploadPhoto != null)
                {
                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(uploadPhoto.FileName)}";
                    var filePath = Path.Combine(ApplicationContext.WWWRootPath, "images/products", fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await uploadPhoto.CopyToAsync(stream);
                    }
                    data.Photo = fileName;
                }

                // Tiền xử lý dữ liệu
                if (string.IsNullOrEmpty(data.ProductDescription)) data.ProductDescription = "";
                if (string.IsNullOrEmpty(data.Photo)) data.Photo = "macbook.png";

                // Save
                if (data.ProductID == 0)
                {
                    await CatalogDataService.AddProductAsync(data);
                }
                else
                {
                    await CatalogDataService.UpdateProductAsync(data);
                }

                return RedirectToAction("Index");
            }
            catch
            {
                ModelState.AddModelError("Error", "Hệ thống tạm thời đang bận, vui lòng thử lại sau");
                return View("Edit", data);
            }
        }


        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var model = await CatalogDataService.GetProductAsync(id);
                if (model == null) return RedirectToAction("Index");

                ViewBag.CanDelete = !await CatalogDataService.IsUsedProductAsync(id);
                return View(model);
            }
            catch (Exception ex) {
                return View();
            }
            
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, string dummy = "")
        {
            await CatalogDataService.DeleteProductAsync(id);
            return RedirectToAction("Index");
        }


        //Atribute
        /// <summary>
        /// Hiển thị dnah sách thuộc tính của mặt hàng
        /// </summary>
        /// <param name="id">Mã mặt hàng cần hiển thị thuộc tính</param>
        /// <returns></returns>

        [HttpGet]
        public async Task<IActionResult> SearchAttribute(ProductSearchInput input, int id)
        {
            try
            {
                var result = await CatalogDataService.ListAttributesAsync(id);
                ApplicationContext.SetSessionData(PRODUCTAttribute_SEARCH, input);
                return View(result);
            }
            catch (Exception ex) {
                return View();
            }
            
        }


        public IActionResult ListAttributes(int id)
        {
            try
            {
                ViewBag.ProductID = id;

                var input = new ProductSearchInput()
                {
                    Page = 1,
                    PageSize = PageSize,
                    SearchValue = "",
                };
                return View(input);
            }
            catch (Exception ex) {
                return View();
            }  
        }

        /// <summary>
        /// Bổ sung thuộc tính mới cho mặt hàng
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IActionResult CreateAttribute(int id)
        {
            return View("EditAttribute");
        }

        /// <summary>
        /// Cập nhập thuộc tính mặt hàng
        /// </summary>
        /// <param name="id">Mã mặt hàng có thuộc tính cần cập nhập</param>
        /// <param name="AttributeID">Mã thuộc tính cần cập nhập</param>
        /// <returns></returns>
        public IActionResult EditAttribute(int id, int AttributeID)
        {
            return View();
        }
        /// <summary>
        /// Xóa 1 thuộc tính của mặt hàng
        /// </summary>
        /// <param name="id">Mã mặt hàng cần  xóa</param>
        /// <param name="AttributeID">Mã thuộc tính của mặt hàng cần xóa</param>
        /// <returns></returns>
        public IActionResult DeleteAttribute(int id, int AttributeID)
        {
            return RedirectToAction("ListAttribute", new { id });
        }

        // Photo

        /// <summary>
        /// Hiển thị danh sách hình ảnh mặt hàng
        /// </summary>
        /// <returns></returns>
        public IActionResult ListPhotos(int id)
        {
            try
            {
                ViewBag.ProductID = id;

                var input = new ProductSearchInput()
                {
                    Page = 1,
                    PageSize = PageSize,
                    SearchValue = "",
                };



                return View(input);
            }
            catch (Exception ex) {
                return View();
            }
           
        }
        [HttpGet]
        public async Task<IActionResult> SearchPhotos(ProductSearchInput input, int id)
        {
            try
            {
                var result = await CatalogDataService.ListPhotosAsync(id);
                ApplicationContext.SetSessionData(PRODUCTPhoto_SEARCH, input);
                return View(result);
            }
            catch (Exception ex) {
                return View();
            }

           
        }


        /// <summary>
        /// Bổ sung hình ảnh của mặt hàng
        /// </summary>
        /// <param name="id">Mã mặt hàng cần bổ sung</param>
        /// <returns></returns>
        public IActionResult CreatePhoto(int id)
        {
            return View("Editphoto");
        }

        /// <summary>
        /// Cập nhập hình ảnh của mặt hàng
        /// </summary>
        /// <param name="id">Mã mặt hàng cần cập nhập lại hình ảnh</param>
        /// <param name="PhotoID">Mã hình ảnh cần thay đổi</param>
        /// <returns></returns>
        public IActionResult EditPhoto(int id, int PhotoID)
        {
            return View();
        }

        /// <summary>
        /// Xóa hình ảnh mặt hàng
        /// </summary>
        /// <param name="id">Mã mặt hàng cần xóa</param>
        /// <param name="PhotoID">Mã hình ảnh cần xóa</param>
        /// <returns></returns>
        public IActionResult DeletePhoto(int id, int PhotoID)
        {
            return RedirectToAction("ListPhoto", new { id });
        }





    }
}