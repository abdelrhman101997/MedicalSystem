using Medical.Application.Automapper;
using Medical.Application.Service.Interface;
using Medical.Application.Service.ServiceClass;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;

namespace Medical.Application.Configuration
{
    public static class DependancyInhection
    {
        public static IServiceCollection AddApplicationService(this IServiceCollection services)
        {
            services.AddScoped<IAppointmentService, AppointmentService>();
            services.AddAutoMapper(typeof(AppointmentProfile).Assembly);
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IAuthService, AuthService>();
           

            return services;
        }
    }
}
