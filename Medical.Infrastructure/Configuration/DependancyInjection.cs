using Medical.Application.Extentions;
using Medical.Application.Service.Interface;
using Medical.Domain.Interface;
using Medical.Infrastructure.AutoMapper;
using Medical.Infrastructure.Prsistance.Data;
using Medical.Infrastructure.Prsistance.Models;
using Medical.Infrastructure.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medical.Infrastructure.Configuration
{
    public static class DependancyInjection
    {
        public static IServiceCollection AddInfrustructureService(this IServiceCollection services , IConfiguration configuration )
        {

            services.AddScoped<IAppointmentRepository, AppointmentRepository>();
            services.AddScoped<IPermissionRepository , PermissionRepository>(); 
            services.AddIdentity<ApplicationUser, ApplicationRole>()
                .AddEntityFrameworkStores<ApplicationDBContext>()
                .AddDefaultTokenProviders();
            services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));
            services.AddScoped<IAuthRepository, AuthRepository>();
            services.AddAutoMapper(typeof(RegisterProfile));    

            return services;
        }
      
    }
}
