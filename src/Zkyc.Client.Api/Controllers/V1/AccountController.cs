using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Zkyc.Client.Application.Interfaces;
using Zkyc.Client.Contracts.V1.DTOs.Account;

namespace Zkyc.Client.Api.Controllers.V1
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]

    public class AccountController : ControllerBase
    {

        private readonly IAccountService _accountService;

        private readonly IUserOtpService _userOtpService;
        public AccountController(IAccountService accountService, IUserOtpService userOtpService)
        {
            _accountService = accountService;
            _userOtpService = userOtpService;
        }


        [HttpPost("register")]
        public async Task<IActionResult> CreateAccountAsync(RequestRegisterDto input)
        {
            var result = await _accountService.ClientOnboardingAsync(input);
            return Ok(result);
        }

        [HttpPost("verify-email")]
        public async Task<IActionResult> VerifyEmailAsync(VerifyEmailRequest otp)
        {
            var result = await _userOtpService.VerifyEmailAsync(otp);
            return Ok(result);
        }


        [HttpPost("resend-verification")]
        public async Task<IActionResult> ResendOtpAsync(ResendOtpRequest email)
        {
            var result = await _userOtpService.ResendOtpAsync(email);
            return Ok(result);
        }


        [HttpPost("login")]
        public async Task<IActionResult> LoginAsync(LoginRequest input)
        {
            var result = await _accountService.LoginAsync(input);
            return Ok(result);

        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshTokenAsync(RefreshTokenRequest input)
        {
            var result = await _accountService.RefreshTokenAsync(input);
            return Ok(result);
        }

        [HttpPost("logout")]
        public async Task<IActionResult> LogoutAsync(RefreshTokenRequest input)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await _accountService.LogoutAsync(userId, input.RefreshToken);
            return Ok();
        }
    }
}
