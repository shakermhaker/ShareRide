using ShareRide.Application.Abstractions.Persistence;
using ShareRide.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Infrastructure.Persistence.Repositories
{
    internal sealed class UserRepository(ShareRideDbContext dbContext) : IUserRepository //API projesi UserRepository'yi hiç göremez. Sadece IUserRepository'yi bilir.
    {
        public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default) =>
            dbContext.Users.AnyAsync(u => u.Email == email, cancellationToken);
        //any var mı ? diye bakıyor return olarak bool dönüyoruz Task<bool> istedik zaten return yok diye düşündümde sonradan kesin unutucam.
        public Task<bool> PhoneNumberExistsAsync(string phoneNumber, CancellationToken cancellationToken = default) =>
            dbContext.Users.AnyAsync(u => u.PhoneNumber == phoneNumber, cancellationToken);

        public void Add(User user) => dbContext.Users.Add(user);//bu void bisey returnlemiyoz zaten

        public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
            dbContext.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }
}
