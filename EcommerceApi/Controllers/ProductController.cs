using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        static private List<Product> products = new List<Product>()
        {
            new Product
            {
                Id = 1,
                Name = "Bicycle",
                Type = "Sport",
                Price = 1
            },

            new Product
            {
                Id = 2,
                Name = "Smartphone",
                Type = "Tech",
                Price = 1
            },

            new Product
            {
                Id = 3,
                Name = "Laptop",
                Type = "Tech",
                Price = 1
            },

            new Product
            {
                Id = 4,
                Name = "Tshirt",
                Type = "Clothing",
                Price = 1
            },

            new Product
            {
                Id = 5,
                Name = "Table",
                Type = "House",
                Price = 1
            },

            new Product
            {
                Id = 6,
                Name = "SkiBoard",
                Type = "Sport",
                Price = 1
            }
        };
        [HttpGet]
        public ActionResult<List<Product>> GetProducts()
        {
            return Ok(products);
            //return products;
        }

        [HttpGet("{id}")]
        
        public ActionResult<Product> GetProductById(int id)
        {
            var prod = products.FirstOrDefault(g => g.Id == id);
            if (prod is null)
                return NotFound();
            return Ok(prod);
        }

        [HttpPost]

        public ActionResult<Product> AddProduct(Product newProduct)
        {
            if (newProduct is null)
                return BadRequest();

            newProduct.Id = products.Max(g => g.Id) + 1;
            products.Add(newProduct);
            return CreatedAtAction(nameof(GetProductById), new { id = newProduct.Id}, newProduct);
        }
    }
}
