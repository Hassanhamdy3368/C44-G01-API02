using Ecommarce.Abstraction.Isevices;
using Microsoft.AspNetCore.Mvc;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommarce.Presentation.Controllers
{
    [ApiController]
    [Route("api/[contoller]")]
    public class ProductConroller(IserviceManager servicemanager) : ControllerBase
    {
        [HttpGet]

        public async Task<ActionResult<IEnumerable<ProductDto>>> GetAllProducts()
        {
            var products = await servicemanager.ProductService.GetAllProductAsync();
            return Ok(products);
        }


        [HttpGet("Brands")]

        public async Task<ActionResult<IEnumerable<BrandDto>>> GetAllBrands()
        {
            var brands = await servicemanager.ProductService.GetAllBrandAsync();
            return Ok(brands);
        }


        [HttpGet("Types")]

        public async Task<ActionResult<IEnumerable<TypeDto>>> GetAllTypes()
        {
            var Types = await servicemanager.ProductService.GetAllTypeAsync();
            return Ok(Types);
        }

        [HttpGet("{id}")]

        public async Task<ActionResult<ProductDto>> GetProductById(int id)
        {
            var product = await servicemanager.ProductService.GetByIdAsync(id);
            return Ok(product);
        }
    }
}
