using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Zkyc.Client.Application.Dtos;
using Zkyc.Client.Application.Interfaces;
using Zkyc.Client.Contracts.V1.DTOs.Account;
using Zkyc.Client.Contracts.V1.DTOs.Shared;
using Zkyc.Client.Implementations.Helper;
using Zkyc.Domain.Enums;
using Zkyc.Domain.Kyc.Users;
using Zkyc.Infrastructure.Persistence;
using Zkyc.Notifications.EmailService.Interfaces;
using static Org.BouncyCastle.Crypto.Engines.SM2Engine;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Zkyc.Client.Implementations.Services
{
    public class UserOtpService : IUserOtpService
    {
        private readonly ZkycDbContext _db;
        private readonly UserManager<KycUser> _userManager;
        private readonly IEmailSender _emailSender;

        public UserOtpService(ZkycDbContext db, UserManager<KycUser> userManager, IEmailSender emailSender)
        {
            _db = db;
            _userManager = userManager;
            _emailSender = emailSender;
        }
        public async Task<OtpDto> GenerateOtpCode(string phoneOrEmail, object user)
        {

            // Check for existing active OTP
            var activeOtp = await _db.OtpRecords
                .Where(o => o.PhoneOrEmail == phoneOrEmail && !o.IsUsed && o.Expiry > DateTime.UtcNow)
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefaultAsync();

            if (activeOtp != null)
            {
                var now = DateTime.UtcNow;
                var secondsSinceLastOtp = (now - activeOtp.CreatedAt).TotalSeconds;

                if (secondsSinceLastOtp < 60)
                {
                    return new OtpDto(true, $"Please wait {60 - (int)secondsSinceLastOtp} seconds before requesting a new OTP.");
                }


                if (activeOtp.ResendCount >= 2)
                {
                    return new OtpDto(true, "Maximum OTP resend attempts reached. Please wait until it expires.");

                }

                // Resend the existing OTP
                activeOtp.ResendCount++;
                activeOtp.Code = new Random().Next(100000, 999999).ToString();
                activeOtp.CreatedAt = DateTime.UtcNow;
                _db.OtpRecords.Update(activeOtp);
                await _db.SaveChangesAsync();

                return new OtpDto(false, activeOtp.Code);


            }


            var token = await _userManager.GenerateEmailConfirmationTokenAsync((KycUser)user);

            var encodedToken = WebEncoders.Base64UrlEncode(
                Encoding.UTF8.GetBytes(token));


            // No valid OTP, generate new
            var newOtpCode = new Random().Next(100000, 999999).ToString();
            OtpRecord otp = new OtpRecord(phoneOrEmail, newOtpCode, encodedToken);

            _db.OtpRecords.Add(otp);
            await _db.SaveChangesAsync();

            return new OtpDto(false, newOtpCode);


        }

        public async Task<GeneralResponse> VerifyEmailAsync(VerifyEmailRequest input)
        {
            var errors = new Dictionary<string, string[]>();

            var code = _db.OtpRecords.FirstOrDefault(o =>
            o.Code == input.Otp && !o.IsUsed && o.Expiry > DateTime.UtcNow);

            if (code == null)
            {
                errors.Add("Otp.Code", new[] { "TOKEN_EXPIRED" });
                throw new ValidationException(errors, (int)StatusCodeEnum.TOKEN_EXPIRED, "Token invalid or expired");

            }

            var user = await _userManager.FindByEmailAsync(code.PhoneOrEmail);
            if (user == null)
            {
                errors.Add("Email", new[] { "EMAIL_NOT_FOUND" });
                throw new ValidationException(errors, (int)StatusCodeEnum.EMAIL_NOT_FOUND, "User not found");
            }

            if (user.EmailConfirmed)
            {
                errors.Add("Email", new[] { "ALREADY_VERIFIED" });
                throw new ValidationException(errors, (int)StatusCodeEnum.ALREADY_VERIFIED, "Email already verified");
            }

            var decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code.EmailVerificationToken));

            var result = await _userManager.ConfirmEmailAsync(user, decodedToken);

            if (result.Succeeded)
            {
                code.IsUsed = true;
                _db.OtpRecords.Update(code);
                await _db.SaveChangesAsync();
                return new GeneralResponse { Data = new { message = "Email verified successfully." } };
            }
            else
            {
                return new GeneralResponse { Data = new { message = "Email verification failed." } };

            }

        }

        public async Task<GeneralResponse> ResendOtpAsync(ResendOtpRequest input)
        {
            var errors = new Dictionary<string, string[]>();
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == input.Email.ToLower());
            if (user is null)
            {
                errors.Add("User.Email", new[] { "Email not found." });
                throw new ValidationException(errors, (int)StatusCodeEnum.EMAIL_NOT_FOUND, "Email not found");
            }

            if (user.EmailConfirmed)
            {
                errors.Add("User.Email", new[] { "Email already verified." });
                throw new ValidationException(errors, (int)StatusCodeEnum.ALREADY_VERIFIED, "Email already verified");
            }

            var otp = await GenerateOtpCode(input.Email, user);

            if (otp.IsReached)
            {
                errors.Add("User.Email", new[] { "OTP resend limit reached. Please try again later." });
                throw new ValidationException(errors, (int)StatusCodeEnum.COOLDOWN_ACTIVE, otp.Code);
            }

            _emailSender.SendEmailAsync(
                      user.Email,
                      "Confirm your email",
                      $"Your Otp is: {otp.Code}");

            return new GeneralResponse(new ResendOtpResponse("Verification email sent", input.Email, 60, 60));

        }

    }
}