using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PortfolioApp.Data.Data.Abstract;
using PortfolioApp.Data.Data.Concrete.EfCore;
using PortfolioApp.Data.Models;

namespace PortfolioApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<PortfolioAppContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("PortfolioApp"));

        });
            
            builder.Services.AddIdentity<AppUser, AppRole>().AddEntityFrameworkStores<PortfolioAppContext>().AddDefaultTokenProviders();
            
            builder.Services.Configure<IdentityOptions>(options =>
            {
                options.Password.RequiredLength = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.AllowedForNewUsers = true;

                options.User.RequireUniqueEmail = true;
                options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";

                options.SignIn.RequireConfirmedEmail = true;    
            });

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.LogoutPath = "/Account/Logout";
                options.AccessDeniedPath = "/Account/AccessDenied";
                options.SlidingExpiration = true;
                options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
            });

            builder.Services.AddScoped<IEmailSender, SmtpEmailSender>(i =>
                 new SmtpEmailSender(
                 builder.Configuration["EmailSender:Host"],
                 builder.Configuration.GetValue<int>("EmailSender:Port"),
                 builder.Configuration.GetValue<bool>("EmailSender:EnableSSL"),
                 builder.Configuration["EmailSender:UserName"],
                 builder.Configuration["EmailSender:Password"])
         );
            builder.Services.AddScoped<IPostRepository, EfPostRepository>();
            builder.Services.AddScoped<ICommentRepository, EfCommentRepository>();
            builder.Services.AddScoped<ITagRepository, EfTagRepository>();
            builder.Services.AddScoped<IUserRepository, EfUserRepository>();
            var app = builder.Build();
        
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "post_details",
                pattern: "posts/details/{url}",
                defaults: new { controller = "Posts", action = "Details" }
                );
            app.MapControllerRoute(
                name: "posts_by_tag",
                pattern: "posts/tags/{tag}",
                defaults: new { controller = "Posts", action = "Index" }
                );
            app.MapControllerRoute(
                name: "user_profile",
                pattern: "profile/{username}",
                defaults: new { controller = "Users", action = "Profile" }
                );
            app.MapControllerRoute(
                name: "default",
                pattern:"{controller=Home}/{action=Index}/{id?}"
                );

            app.Run();
        }
    }
}
