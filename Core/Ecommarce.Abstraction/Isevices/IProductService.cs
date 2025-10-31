using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommarce.Abstraction.Isevices
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllProductAsync();


        Task<IEnumerable<TypeDto>> GetAllTypeAsync();


        Task<IEnumerable<BrandDto>> GetAllBrandAsync();

        Task<ProductDto> GetByIdAsync(int id);

    }
}
