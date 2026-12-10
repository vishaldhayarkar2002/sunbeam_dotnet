using DemoMVCCRUD.Filters;

namespace DemoMVCCRUD
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddSession();
            builder.Services.AddExceptionHandler<SBExceptionFilter>();
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", builder =>
                {
                    builder.AllowAnyOrigin()
                           .AllowAnyMethod()
                           .AllowAnyHeader();
                });

                options.AddPolicy("CustomPolicy", builder =>
                {
                    builder.WithOrigins("http://xyz.com", "http://pqr.com")
                           .WithMethods("GET, POST")
                           .WithHeaders("Content-Type, Authorization");
                });

            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            //if (!app.Environment.IsDevelopment())
            //{
                app.UseExceptionHandler("/Error/HandleError");
            //}
            app.UseStaticFiles();

            app.UseRouting();

            app.UseSession();
            app.UseCors();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
