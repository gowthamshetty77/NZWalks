using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace NZWalks.API.Controllers
{
    // Conventional Routing
    public class ProductsController : ControllerBase
    {
        public IActionResult GetAll()
        {
            return Ok(new[] { "Laptop", "Mobile", "Tablet" });
        }

        public IActionResult Details(int id)
        {
            return Ok($"Product {id}");
        }
    }
}
