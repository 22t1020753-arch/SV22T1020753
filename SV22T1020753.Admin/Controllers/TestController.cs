using Microsoft.AspNetCore.Mvc;
using SV22T1020753.DataLayers.SQLServer;
using SV22T1020753.Models.Common;

namespace SV22T1020753.Admin.Controllers
{
    public class TestController : Controller
    {
        public async Task<IActionResult> Index(int page = 1, int pagesize = 10 , String SearchValue = "")
        {
            var input = new PaginationSearchInput()
            {
                Page = page,
                PageSize = pagesize,
                SearchValue = SearchValue
            };
            String connectionString = "Server=.;Database=LiteCommerceDB;User Id=sa;Password=sa;TrustServerCertificate=True;";
            
            var repository = new SupplierRepository(connectionString);
            var result = await repository.ListAsync(input);
            return Json(result);
        }
    }
}
