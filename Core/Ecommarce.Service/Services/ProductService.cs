using AutoMapper;
using Ecommarce.Abstraction.Isevices;
using Ecommarce.Domain.Contracts.UOW;
using Ecommarce.Domain.Models.Products;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommarce.Service.Services
{
    public class ProductService(IUnitofwork unitofwork ,IMapper mapper ) : IProductService
    {
        public async Task<IEnumerable<BrandDto>> GetAllBrandAsync()
        {

            var repo = unitofwork.GetRepository<ProductBrand, int>();
            var brands = await repo.GetAllAsync();
            var brandsdto=mapper.Map<IEnumerable<ProductBrand>,IEnumerable<BrandDto>>(brands);
            return brandsdto;

            


        }

        public async Task<IEnumerable<ProductDto>> GetAllProductAsync()
        {
            var repo = unitofwork.GetRepository<Product, int>();
            var products = await repo.GetAllAsync();
            var productsdto = mapper.Map<IEnumerable<Product>,IEnumerable<ProductDto>>(products);
            return productsdto;


        }

        public async Task<IEnumerable<TypeDto>> GetAllTypeAsync()
        {
            var types = await unitofwork.GetRepository<ProductType ,int>().GetAllAsync(); 
            return mapper.Map<IEnumerable<ProductType>,IEnumerable<TypeDto>>(types);

        }

        public async Task<Product> GetByIdAsync(int id)
        {
            var products = await unitofwork.GetRepository<Product, int>().GetByIdAsync(id);
           return mapper.Map<Product, Product>(products);

        }
    }
}
