
using Ecommarce.Domain.Contracts.seeds;
using Ecommarce.Persistance.Contexts;
using Ecommarce.Persistance.Seeds;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ECommerce.Web
{
    public class Program
    {
        public static void Main(string[] args)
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

            var app = builder.Build();

            var Scope=app.Services.CreateScope();

            var ObjectSeeding =Scope.ServiceProvider.GetRequiredService<IDataseeding>();
            ObjectSeeding.DataSeed();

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
