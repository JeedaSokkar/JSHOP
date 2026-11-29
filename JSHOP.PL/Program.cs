using JSHOP.BLL.Mapping;
using JSHOP.PL.Extensions;
using Microsoft.Extensions.Options;

namespace JSHOP.PL
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            MapsterConfig.RegisterMappings();
            // Add services to the container
             builder.Services.AddApplicationServices(builder.Configuration);

            builder.Services.AddControllers();
            builder.Services.AddAuthorization();

            var app = builder.Build();
            app.UseExceptionHandler();
            // Configure the HTTP request pipeline
            app.UseHttpsRedirection();
            app.UseStaticFiles();
           
            app.UseRequestLocalization(
                app.Services
                    .GetRequiredService<IOptions<RequestLocalizationOptions>>()
                    .Value);

            app.UseAuthentication();
            app.UseAuthorization();

            await app.SeedDataBaseAsync();

            app.MapControllers();

            app.Run();
        }
    }
}