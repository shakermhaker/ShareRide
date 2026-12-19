using Microsoft.Extensions.DependencyInjection;
using ShareRide.Application.Features.Auth.Register;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<RegisterUserHandler>();
            return services;
        }
    }
}
