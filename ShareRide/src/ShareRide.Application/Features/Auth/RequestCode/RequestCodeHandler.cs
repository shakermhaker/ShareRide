using ShareRide.Application.Abstractions.Authentication;
using ShareRide.Application.Abstractions.Email;
using ShareRide.Application.Abstractions.Persistence;
using ShareRide.Application.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;
using ShareRide.Domain.Entities;

namespace ShareRide.Application.Features.Auth.RequestCode
{
    public sealed class RequestCodeHandler(
        IUserRepository users,
        IVerificationCodeRepository verificationCodes,
        IUnitOfWork unitOfWork,
        IVerificationCodeService codeService,
        IEmailSender emailSender)
    {
        public async Task<Result> Handle(RequestCodeCommand command, CancellationToken cancellationToken = default)
        {
            var user = await users.GetByEmailAsync(User.NormalizeEmail(command.Email), cancellationToken);

            // Kayıtlı değilse de başarılı dön: hesabın varlığı sızmasın.
            if (user is null)
                return Result.Success();

            var code = codeService.GenerateCode();
            verificationCodes.Add(new VerificationCode(
                user.Id,
                codeService.HashCode(code),
                DateTime.UtcNow.Add(VerificationCode.Lifetime)));

            await unitOfWork.SaveChangesAsync(cancellationToken);
            await emailSender.SendVerificationCodeAsync(user.Email, code, user.PreferredLanguage, CancellationToken.None);

            return Result.Success();
        }
    }
}
