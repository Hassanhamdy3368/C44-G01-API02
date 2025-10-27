using Ecommarce.Domain.Contracts.seeds;
using Ecommarce.Domain.Models.Products;
using Ecommarce.Persistance.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Ecommarce.Persistance.Seeds
{
    public class DataSeeding : IDataseeding
    {
        private readonly StoreDbContext context;

        public DataSeeding(StoreDbContext context) {
            this.context = context;
        }
        public void DataSeed()
        {

            if (context.Database.GetPendingMigrations().Any())
            
                context.Database.Migrate();

            if (!context.ProductBrands.Any())
            {
                var ProductBrandData = File.ReadAllText(@"..\Infrastructre\Ecommarce.Persistance\Data\brands.json");
                var ProductBrand = JsonSerializer.Deserialize<List<ProductBrand>>(ProductBrandData);
                if(ProductBrand != null && ProductBrand.Any())
                {
                    context.ProductBrands.AddRange(ProductBrand);
                }
            }


            if (!context.ProductTypes.Any())
            {
                var ProductTypeData = File.ReadAllText(@"..\Infrastructre\Ecommarce.Persistance\Data\types.json");
                var productType = JsonSerializer.Deserialize<List<ProductType>>(ProductTypeData);
                if (productType != null && productType.Any())
                {
                    context.ProductTypes.AddRange(productType);
                }
            }

            if (!context.Products.Any())
            {
                var ProductData = File.ReadAllText(@"..\Infrastructre\Ecommarce.Persistance\Data\products.json");
                var product = JsonSerializer.Deserialize<List<Product>>(ProductData);
                if (product != null && product.Any())
                {
                    context.Products.AddRange(product);
                }
            }


            context.SaveChanges();




        }
    }
}
