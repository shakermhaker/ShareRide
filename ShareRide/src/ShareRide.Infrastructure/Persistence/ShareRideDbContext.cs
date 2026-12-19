using Microsoft.EntityFrameworkCore;
using ShareRide.Application.Abstractions.Persistence;
using ShareRide.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Infrastructure.Persistence
{
    public class ShareRideDbContext(DbContextOptions<ShareRideDbContext> options) : DbContext(options), IUnitOfWork
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<VerificationCode> VerificationCodes => Set<VerificationCode>();
        public DbSet<RideApp> RideApps => Set<RideApp>();
        public DbSet<Ride> Rides => Set<Ride>();
        public DbSet<RideRideApp> RideRideApps => Set<RideRideApp>();
        public DbSet<MatchedRide> MatchedRides => Set<MatchedRide>();
        public DbSet<Receipt> Receipts => Set<Receipt>();
        public DbSet<Chat> Chats => Set<Chat>();
        public DbSet<Message> Messages => Set<Message>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasPostgresExtension("postgis");

            //entityler oluşurken onmodelcreatingler uygulansın gibi 
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ShareRideDbContext).Assembly);
        }
    }
}
