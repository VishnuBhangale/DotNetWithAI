using Demo1.DBContext;
using Demo1.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Demo1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProduct productRepo;

        public ProductsController(IProduct productRepo)
        {
            this.productRepo = productRepo;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Products>> GetProducts()
        {
            return productRepo.GetAllProducts();
        }

        [HttpGet("{id:int}")]
        public ActionResult<Products> GetProduct(int id)
        {
            var product = productRepo.GetByID(id);
            return product is null ? NotFound() : Ok(product);
        }

        [HttpPost]
        public ActionResult<Products> CreateProduct(Products product)
        {
            productRepo.AddProduct(product);

            return CreatedAtAction(nameof(GetProduct), new { id = product.ProductId }, product);
        }

        [HttpPut("{id:int}")]
        public IActionResult UpdateProduct(int id, Products product)
        {
            if (id != product.ProductId)
            {
                return BadRequest();
            }

            if (productRepo.GetByID(id) is null)
            {
                return NotFound();
            }

            productRepo.UpdateProduct(product);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteProduct(int id)
        {
            if (productRepo.GetByID(id) is null)
            {
                return NotFound();
            }

            productRepo.DeleteProduct(id);
            return NoContent();
        }

        public List<Products> GetAllProducts()
        {
            return productRepo.GetAllProducts();
        }
    }
}
