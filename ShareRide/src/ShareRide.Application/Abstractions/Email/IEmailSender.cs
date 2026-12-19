using ShareRide.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Application.Abstractions.Email
{
    public interface IEmailSender
    {
        Task SendVerificationCodeAsync(
            string email,
            string code,
            Language language,
            CancellationToken cancellationToken = default);
    }
}
