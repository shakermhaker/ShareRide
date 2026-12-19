using ShareRide.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Application.Abstractions.Persistence
{
    public interface IUserRepository
    {
        Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);
        Task<bool> PhoneNumberExistsAsync(string phoneNumber, CancellationToken cancellationToken = default);
        void Add(User user);
        Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    }
}
