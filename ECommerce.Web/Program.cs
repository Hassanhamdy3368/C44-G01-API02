
using Ecommarce.Abstraction.Isevices;
using Ecommarce.Domain.Contracts.seeds;
using Ecommarce.Domain.Contracts.UOW;
using Ecommarce.Persistance.Contexts;
using Ecommarce.Persistance.Seeds;
using Ecommarce.Persistance.UOW;
using Ecommarce.Service.Mapping_Proiles;
using Ecommarce.Service.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Threading.Tasks;

namespace ECommerce.Web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddDbContext<StoreDbContext>(Options =>
            {
                Options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            }

                );

            builder.Services.AddScoped<IDataseeding, DataSeeding>(); 

            builder.Services.AddScoped<IUnitofwork,UnitOfWork>();
            builder.Services.AddAutoMapper(m => m.AddProfile(new ProjectProfile()));
            builder.Services.AddScoped<IserviceManager,ServiceManager>();
            var app = builder.Build();

            var Scope=app.Services.CreateScope();

            var ObjectSeeding =Scope.ServiceProvider.GetRequiredService<IDataseeding>();
             ObjectSeeding.DataSeedAsync();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
