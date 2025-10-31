using AutoMapper;
using Ecommarce.Domain.Models.Products;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommarce.Service.Mapping_Proiles
{
    public class ProjectProfile:Profile
    {
        public ProjectProfile()
        {

            CreateMap<Product, ProductDto>()
                .ForMember(dist => dist.BrandName,options =>options.MapFrom(src =>src.Brand.Name))
                .ForMember(dist=>dist.TypeName,options =>options.MapFrom(src=>src.Type.Name));

            CreateMap<ProductBrand, BrandDto>();

            CreateMap<ProductType, TypeDto>();

        }
    }
}
