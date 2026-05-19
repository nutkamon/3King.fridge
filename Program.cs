using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using _3King.fridge.Data;
using _3King.fridge.Models;

namespace _3King.fridge
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ── SQLite ──────────────────────────────────────────
            var dbPath = Path.Combine(builder.Environment.ContentRootPath, "fridge.db");
            builder.Services.AddDbContext<AppDbContext>(opt =>
                opt.UseSqlite($"Data Source={dbPath}"));

            // Add services to the container.
            builder.Services.AddRazorPages();

            // ── Identity ─────────────────────────────────────────
            builder.Services.AddIdentity<AppUser, IdentityRole>(opt =>
            {
                opt.Password.RequireDigit           = false;
                opt.Password.RequireLowercase        = false;
                opt.Password.RequireUppercase        = false;
                opt.Password.RequireNonAlphanumeric  = false;
                opt.Password.RequiredLength          = 6;
                opt.SignIn.RequireConfirmedAccount    = false;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

            builder.Services.ConfigureApplicationCookie(opt =>
            {
                opt.LoginPath        = "/Login";
                opt.LogoutPath       = "/Logout";
                opt.AccessDeniedPath = "/Login";
                opt.Cookie.Name      = "3KingFridge.Auth";
                opt.ExpireTimeSpan   = TimeSpan.FromDays(7);
                opt.SlidingExpiration = true;
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapRazorPages()
               .WithStaticAssets();

            // ── Seed DB ─────────────────────────────────────────
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                await DbSeeder.SeedAsync(db, scope.ServiceProvider);
            }

            await app.RunAsync();
        }
    }
}
