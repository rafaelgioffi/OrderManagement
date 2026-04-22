
using OrderManager.API.Filters;
using OrderManager.API.Services;
using OrderManager.Domain.Entities.Interfaces;
using OrderManager.Infrastructure.Repositories;

namespace OrderManager.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //Dependencias...
            builder.Services.AddHttpContextAccessor();

            builder.Services.AddScoped<ITenantService, TenantService>();
            builder.Services.AddScoped<OrderRepository>();

            builder.Services.AddSwaggerGen(c =>
            {
                c.OperationFilter<TenantHeaderFilter>();
            });

            builder.Services.AddControllers();            
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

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
