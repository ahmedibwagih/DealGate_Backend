


using Application.Core.DTOs.Sec;
using Application.Core.Services;


//using Application.Core.Services.LookUps;

using Application.Mapper;
using Application.Services;


//using Application.Services.LookUps;
using Core;




using Core.Entities;

using Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationDI(this IServiceCollection services, AppSettings config)
        {
            services.AddSingleton(config);
            //services.AddScoped<IAuthenticateService, AuthenticateService>();
            services.AddScoped(typeof(IService<,,,,>), typeof(BaseService<,,,,>));
            //Sec
           // services.AddScoped(typeof(ISecurityService), typeof(SecurityService));
           
             return services;
        }
    }
}
