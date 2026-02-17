using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Zkyc.Client.Application.Interfaces;
using Zkyc.Client.Contracts.V1.DTOs.Client;

namespace Zkyc.Client.Api.Controllers.V1
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]
    [Authorize]
    public class ClientController : ControllerBase
    {
        private readonly IClientService _clientService;

        public ClientController(IClientService clientService)
        {
            _clientService = clientService;
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetClientProfile()
        {
            var clientId = HttpContext.User.Claims.FirstOrDefault(c => c.Type == "client_id")?.Value;

            if (string.IsNullOrEmpty(clientId))
            {
                return Unauthorized(new { message = "Client ID not found in token." });
            }
            var response = await _clientService.GetClientProfileAsync(clientId);
            return Ok(response);
        }

        [HttpPut("me")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateClientProfile([FromBody] UpdateClientRequest input)
        {
            var clientId = HttpContext.User.Claims.FirstOrDefault(c => c.Type == "client_id")?.Value;
            if (string.IsNullOrEmpty(clientId))
            {
                return Unauthorized(new { message = "Client ID not found in token." });
            }
            var response = await _clientService.UpdateClientProfileAsync(clientId, input);
            return Ok(response);
        }
    }
}
