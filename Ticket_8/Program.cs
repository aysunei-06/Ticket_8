using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Ticket_8.DAL;
using Ticket_8.Models;

namespace Ticket_8
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<DAL.AppDBContext>(options =>
            {
                options.UseSqlServer("Server=RUBIS06\\SQLEXPRESS;Database=Ticket_8;Trusted_Connection=true;Encrypt=false");
            });
            builder.Services.AddIdentity<AppUser,IdentityRole>(options=>
            {
                options.Password.RequireNonAlphanumeric=true;
                options.Password.RequiredLength = 6;
                options.Password.RequireLowercase=true;
                options.Password.RequireUppercase=true;
                options.User.RequireUniqueEmail=true;
                options.Lockout.AllowedForNewUsers=true;
                options.Lockout.MaxFailedAccessAttempts = 3;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(3);

            }).AddEntityFrameworkStores<DAL.AppDBContext>().AddDefaultTokenProviders();
            var app = builder.Build();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseStaticFiles();

            app.MapControllerRoute(
                name: "Default",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
                );

            app.MapControllerRoute(
                name: "Default",
                pattern: "{controller=Home}/{action=Index}/{id?}"
                );

            app.Run();
        }
    }
}
