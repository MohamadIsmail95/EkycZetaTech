using System;
using System.Collections.Generic;
using System.Text;
using Zkyc.Client.Contracts.V1.DTOs.Account;
using Zkyc.Client.Contracts.V1.DTOs.Shared;

namespace Zkyc.Client.Application.Interfaces
{
    public interface IAccountService
    {
        Task<ResponseRegisterDto> ClientOnboardingAsync(RequestRegisterDto input);
        Task<LoginResponse> LoginAsync(LoginRequest input);
        Task<RefreshTokenResponse> RefreshTokenAsync(RefreshTokenRequest input);
        Task LogoutAsync(string userId, string refreshToken);
    }
}
