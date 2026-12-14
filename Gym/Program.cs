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
using Gym.Entity.Identity;
using Microsoft.AspNetCore.Identity;
using Gym.EmailHelper;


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
            builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();
            builder.Services.AddScoped<IAttachmentService, AttachmentService>();
            builder.Services.AddScoped<IEmailService, EmailService>();
            builder.Services.AddAutoMapper(Options =>
            {
                Options.AddProfile(new MappingProfile());
            });
            builder.Services.AddDbContext<GymContext>(option=>
            {
                option.UseSqlServer(builder.Configuration.GetConnectionString("Defualtconnection"));
            });
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(config =>
            {
                config.User.RequireUniqueEmail = true;
                config.Password.RequiredLength = 6;
                config.Lockout.MaxFailedAccessAttempts= 5;
            })
                   .AddEntityFrameworkStores<GymContext>().AddDefaultTokenProviders();
            builder.Services.Configure<Mailsetting>(builder.Configuration.GetSection("MailSettings"));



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
            app.UseAuthentication();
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
