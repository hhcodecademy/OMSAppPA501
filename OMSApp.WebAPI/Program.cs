using Microsoft.EntityFrameworkCore;
using OMSApp.BLL.Mapper;
using OMSApp.BLL.Services;
using OMSApp.BLL.Services.Interfaces;
using OMSApp.DAL.Data;
using OMSApp.DAL.Repository;
using OMSApp.WebAPI.Filters;

namespace OMSApp.WebAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddDbContext<OMSDbContext>(options =>
          options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // Register open generic repository type
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddAutoMapper(x => x.AddProfile(typeof(CustomProfile)));
            builder.Services.AddScoped<ICustomerService, CustomerService>();

            // Register action filters so they can be injected via ServiceFilter
            builder.Services.AddScoped<CheckProductFilter>();
            builder.Services.AddScoped<LogFilter>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
