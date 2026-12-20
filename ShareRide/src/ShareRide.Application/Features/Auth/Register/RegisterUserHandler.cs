using ShareRide.Application.Abstractions.Authentication;
using ShareRide.Application.Abstractions.Email;
using ShareRide.Application.Abstractions.Persistence;
using ShareRide.Application.Common.Errors;
using ShareRide.Application.Common.Results;
using ShareRide.Domain.Common;
using ShareRide.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Application.Features.Auth.Register
{
    public sealed class RegisterUserHandler(
        IUserRepository users,
        IVerificationCodeRepository verificationCodes,
        IUnitOfWork unitOfWork,
        IVerificationCodeService codeService,
        IEmailSender emailSender)
    {
        public async Task<Result> Handle(RegisterUserCommand command, CancellationToken cancellationToken = default)
        {
            // 1. Kontroller (normalleştirilmiş değerlerle)
            if (!command.AcceptTerms)
                return Result.Failure(ApplicationErrors.User.TermsNotAccepted);

            var email = User.NormalizeEmail(command.Email);
            var phoneNumber = User.NormalizePhoneNumber(command.PhoneNumber);

            if (await users.EmailExistsAsync(email, cancellationToken))
                return Result.Failure(ApplicationErrors.User.EmailAlreadyExists);

            if (await users.PhoneNumberExistsAsync(phoneNumber, cancellationToken))
                return Result.Failure(ApplicationErrors.User.PhoneNumberAlreadyExists);

            // 2. Domain nesneleri (henüz sadece bellekte)
            var user = new User(command.FirstName, command.LastName, email, phoneNumber, command.PreferredLanguage);
            user.AcceptTerms(LegalDocuments.CurrentTermsVersion, LegalDocuments.CurrentPrivacyNoticeVersion);

            var code = codeService.GenerateCode();
            var verificationCode = new VerificationCode(
                user.Id,
                codeService.HashCode(code),
                DateTime.UtcNow.Add(VerificationCode.Lifetime));

            // 3. Change Tracker'a işaretle + tek transaction'da kaydet
            users.Add(user);
            verificationCodes.Add(verificationCode);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            // 4. Kayıt başarılı olduktan sonra e-posta
            await emailSender.SendVerificationCodeAsync(user.Email, code, user.PreferredLanguage, CancellationToken.None);

            return Result.Success();
        }
    }
}
