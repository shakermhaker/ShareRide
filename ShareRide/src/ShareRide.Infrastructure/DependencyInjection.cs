using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ShareRide.Application.Abstractions.Authentication;
using ShareRide.Application.Abstractions.Email;
using ShareRide.Application.Abstractions.Persistence;
using ShareRide.Application.Features.Auth.Register;
using ShareRide.Infrastructure.Authentication;
using ShareRide.Infrastructure.Email;
using ShareRide.Infrastructure.Persistence;
using ShareRide.Infrastructure.Persistence.Queries;
using ShareRide.Infrastructure.Persistence.Repositories;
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

            var verificationCodeSecret = configuration["VerificationCode:SecretKey"]
                ?? throw new InvalidOperationException("Configuration 'VerificationCode:SecretKey' was not found.");

            var jwtOptions = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
                ?? throw new InvalidOperationException("Configuration section 'Jwt' was not found.");

            services.AddDbContext<ShareRideDbContext>(options =>
            //UseNetTopologySuite Point ve LineString tiplerini kullanabilmek için 
                options.UseNpgsql(connectionString, npgsql => npgsql.UseNetTopologySuite()));
            services.AddSingleton<IVerificationCodeService>(new VerificationCodeService(verificationCodeSecret)); //Singleton bir tane oluşturuyor
                                                                                                                  //bundan çünkü her istekte farklı olmayacak 
            services.AddSingleton<ITokenService>(new TokenService(jwtOptions));
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
            services.AddScoped<IEmailSender, ConsoleEmailSender>();
            services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<ShareRideDbContext>());
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IRideAppQueries, RideAppQueries>();
            services.AddScoped<IVerificationCodeRepository, VerificationCodeRepository>();//birisi senden IVerificationCodeRepository isterse VerificationCodeRepository veriyoruz.
                                                                                          //yani interface ile classı eşleştiriyoruz.

            return services;
        }
    }
}
