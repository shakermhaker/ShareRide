using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ShareRide.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("ShareRide")
                ?? throw new InvalidOperationException("Connection string 'ShareRide' was not found.");

            services.AddDbContext<ShareRideDbContext>(options =>
            //UseNetTopologySuite Point ve LineString tiplerini kullanabilmek için 
                options.UseNpgsql(connectionString, npgsql => npgsql.UseNetTopologySuite()));

            return services;
        }
    }
}
