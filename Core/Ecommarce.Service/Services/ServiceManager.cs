using AutoMapper;
using Ecommarce.Abstraction.Isevices;
using Ecommarce.Domain.Contracts.UOW;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommarce.Service.Services
{
    public class ServiceManager(Mapper mapper , IUnitofwork unitofwork) : IserviceManager
    {
        private readonly Lazy<IProductService> LazyProductService = new Lazy<IProductService>(()=>new ProductService(unitofwork,mapper));
        public IProductService ProductService => LazyProductService.Value;
    }
}
