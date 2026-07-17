using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Order_ManagementApi.DTOs.Product;
using Order_ManagementApi.Models;
using Order_ManagementApi.Services;

namespace Order_ManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductController(IProductService service)
        {
            _service = service;
        }

        [HttpGet("GetAllProdcuts")]
        public IActionResult Index()
        {
            return Ok(_service.GetAllProducts());
        }

        [HttpGet("GetProductById")]
        public IActionResult GetProductById(int id)
        {
            return Ok(_service.GetProductById(id));
        }

        [HttpGet("name/{name}")]
        public IActionResult GetProductByName(string name)
        {
            return Ok(_service.GetProductByName(name));
        }

        [HttpGet("GetProductCount")]
        public IActionResult GetProductCount()
        {
            return Ok(_service.GetProductCount());
        }

        [HttpGet("exit/{id}")]
        public IActionResult ProductExist(int id)
        {
            return Ok(_service.ProductExist(id));
        }


        [HttpPost]
        public IActionResult CreateProduct(CreateProductDto productdto)
        {
            var product = new Product
            {
                Price = productdto.Price,
                Name = productdto.Name
            };

            _service.CreateProduct(product);
            return Ok(product);

        }

        [HttpPut("edit/{id}")]
        public IActionResult UpdateProduct(int id, UpdateProductDto productdto)
        {
            var product = new Product
            {
                Name = productdto.Name,
                Price = productdto.Price
            };

            _service.UpdateProduct(id, product);
            return Ok(product);
        }


        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var result = _service.DeleteProduct(id);

            if (result)
                return Ok("Product deleted");

            return NotFound("Product not found");
        }

    }
}
