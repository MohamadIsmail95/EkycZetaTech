using System;
using System.Collections.Generic;
using System.Text;
using Zkyc.Client.Application.Dtos;
using Zkyc.Client.Contracts.V1.DTOs.Account;
using Zkyc.Client.Contracts.V1.DTOs.Shared;

namespace Zkyc.Client.Application.Interfaces
{
    public interface IUserOtpService
    {
        Task<OtpDto> GenerateOtpCode(string phoneOrEmail, object user);
        Task<GeneralResponse> VerifyEmailAsync(VerifyEmailRequest input);
        Task<GeneralResponse> ResendOtpAsync(ResendOtpRequest input);

    }
}
