using AppBoda.Application.Interfaces;
using AppBoda.Application.Services;
using AppBoda.Data;
using AppBoda.Data.CloudStorage;
using AppBoda.Domain.Interfaces;
using AppBoda.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace AppBoda.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            // Cargar configuración secreta
            var secretSettingsPath = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.Secrets.json");
            if (File.Exists(secretSettingsPath))
            {
                builder.Configuration.AddJsonFile(secretSettingsPath, optional: true, reloadOnChange: true);
            }

            // Agregar el DbContext al contenedor de servicios
            // Configuración de la cadena de conexión
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
            //var connectionString = builder.Configuration.GetConnectionString("Somee");
            builder.Services.AddDbContext<AppBodaDbContext>(options =>
                options.UseSqlServer(connectionString));

            // Registro de servicios
            builder.Services.AddScoped<IUsuarioService, UsuarioService>();
            builder.Services.AddScoped<IPublicacionService, PublicacionService>();
            builder.Services.AddScoped<IPhotoService, GoogleCloudStorage>();

            // Registro de repositorios
            builder.Services.AddTransient(typeof(IRepository<>), typeof(Repository<>));
            builder.Services.AddScoped<DataInitializer>();

            builder.Services.Configure<GoogleCloudStorage>(builder.Configuration.GetSection("GoogleCloudStorageCredentials"));

            // Para el admin manejar estado
            builder.Services.AddSingleton<AppState>();

            // Añadir sesión
            builder.Services.AddSession();

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Ejecutar la inicialización de datos
            using (var scope = app.Services.CreateScope())
            {
                var dataInitializer = scope.ServiceProvider.GetRequiredService<DataInitializer>();
                dataInitializer.SeedDataAsync().Wait();
            }

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseSession();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Publicaciones}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
