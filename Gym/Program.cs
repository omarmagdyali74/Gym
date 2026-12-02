using Gym.Entity;
using Gym.Repositories.Classes;
using Gym.Repositories.Interfaces;
using Gym.Servicies.Classes;
using Gym.Servicies.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Gym
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<IPlanrepository, Planrepository>();
            builder.Services.AddScoped<Imembershiprepository, Membershiprepository>();
            builder.Services.AddScoped<IMemberRepository,MemberRepository> ();


            builder.Services.AddScoped<IPlanService,PlanService>();
            builder.Services.AddScoped<IMemberService,MemberService>();
            builder.Services.AddDbContext<GymContext>(option=>
            {
                option.UseSqlServer(builder.Configuration.GetConnectionString("Defualtconnection"));
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
