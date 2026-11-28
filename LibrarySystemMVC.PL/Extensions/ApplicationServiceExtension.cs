using LibrarySystemMVC.BLL.Implementations;
using LibrarySystemMVC.BLL.Interfaces;
using LibrarySystemMVC.BLL.Services;
using LibrarySystemMVC.DAL.Data;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystemMVC.PL.Extensions
{
    public static class ApplicationServiceExtension
    {
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddControllersWithViews();

            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IAuthorService, AuthorService>();
            return services;
        }
    }
}
