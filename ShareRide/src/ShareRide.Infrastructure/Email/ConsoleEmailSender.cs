using Microsoft.Extensions.Logging;
using ShareRide.Application.Abstractions.Email;
using ShareRide.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Infrastructure.Email
{

    //sadece burayı değiştirerek kosnola değil resend veya smpt servisine geçebilirim harika
    internal sealed class ConsoleEmailSender(ILogger<ConsoleEmailSender> logger) : IEmailSender
    {
        public Task SendVerificationCodeAsync(
            string email, string code, Language language, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("Verification code for {Email}: {Code}", email, code);
            return Task.CompletedTask;
        }
    }
}
