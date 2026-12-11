using Gym.Entity;
using Gym.Repositories.Classes;
using Gym.Repositories.Interfaces;
using Gym.Servicies.Classes;
using Gym.Servicies.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using AutoMapper;
using Gym.Profiles;
using Gym.DataSeeding;


namespace Gym
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<IPlanrepository, Planrepository>();
            builder.Services.AddScoped<Imembershiprepository, Membershiprepository>();
            builder.Services.AddScoped<IMemberRepository,MemberRepository> ();
            builder.Services.AddScoped<ITrainerRepository, TrainerRepository>();
            builder.Services.AddScoped<ISessionRepository, SessionRepository>();


            builder.Services.AddScoped<IPlanService,PlanService>();
            builder.Services.AddScoped<IMemberService,MemberService>();
            builder.Services.AddScoped<ITrainerService, TrainerService>();
            builder.Services.AddScoped<IMembershipsService, MembershipsService>();
            builder.Services.AddScoped<ISessionService, SessionService>();
            builder.Services.AddScoped<IAttachmentService, AttachmentService>();
            builder.Services.AddAutoMapper(Options =>
            {
                Options.AddProfile(new MappingProfile());
            });
            builder.Services.AddDbContext<GymContext>(option=>
            {
                option.UseSqlServer(builder.Configuration.GetConnectionString("Defualtconnection"));
            });

            var app = builder.Build();

           await app.MigrationAndSeedData();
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
