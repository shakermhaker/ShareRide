using Microsoft.Extensions.DependencyInjection;
using ShareRide.Application.Features.Auth.Logout;
using ShareRide.Application.Features.Auth.Refresh;
using ShareRide.Application.Features.Auth.Register;
using ShareRide.Application.Features.Auth.RequestCode;
using ShareRide.Application.Features.Auth.VerifyCode;
using ShareRide.Application.Features.RideApps;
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
            services.AddScoped<RequestCodeHandler>();
            services.AddScoped<VerifyCodeHandler>();
            services.AddScoped<RefreshHandler>();
            services.AddScoped<GetRideAppsHandler>();
            services.AddScoped<LogoutHandler>();
            return services;
        }
    }
}
