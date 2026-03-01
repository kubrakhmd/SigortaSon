

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SigortaSon.Application.Abstractions.Repositories;
using SigortaSon.Application.Abstractions.Services;
using SigortaSon.Domain.Entities;
using SigortaSon.Persistence.Contexts;
using SigortaSon.Persistence.Implementations.Repostories;
using SigortaSon.Persistence.Implementations.Services;

namespace SigortaSon.Persistence.ServiceRegistration
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddPersistenceServices(this IServiceCollection services,
            IConfiguration configuration)
        {
            services
                .AddDbContext<AppDbContext>(opt =>
                opt.UseSqlServer(configuration.GetConnectionString("Default")));

            services.AddIdentity<AppUser, IdentityRole>(opt =>
            {
                opt.Password.RequiredLength = 8;
                opt.Password.RequireNonAlphanumeric = false;

                opt.User.RequireUniqueEmail = true;

                opt.Lockout.AllowedForNewUsers = true;
                opt.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(3);
                opt.Lockout.MaxFailedAccessAttempts = 3;
            }).AddDefaultTokenProviders().AddEntityFrameworkStores<AppDbContext>();

            //Repos



            //Services

            services.AddScoped<IAuthenticationService, AuthenticationService>();

            services.AddScoped<AppDbContextInitializer>();
            return services;
        }
    }
}