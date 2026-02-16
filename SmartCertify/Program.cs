
using Microsoft.EntityFrameworkCore;
using SmartCertify.Infrastructure;

namespace SmartCertify
{
    public class Program
    {
        public static void Main(string[] args)
        {
            #region Configurating Services starts here
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddDbContext<SmartCertifyContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DbContext"), 
                    providerOptions => providerOptions.EnableRetryOnFailure());
            });

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            #endregion Configurating Services ends here

            #region Configurating Middlewares starts here
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseSwaggerUi(options =>
            {
                options.DocumentPath = "/openapi/v1.json";
            });

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();

            #endregion Configurating Middlewares ends here
        }
    }
}
