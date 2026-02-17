using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Zkyc.Client.Application.Interfaces;
using Zkyc.Client.Contracts.V1.DTOs.Shared;

namespace Zkyc.Client.Api.Controllers.V1
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]

    public class GenericController : ControllerBase
    {
        private readonly IGenericListService _genericListService;

        public GenericController(IGenericListService genericListService)
        {
            _genericListService = genericListService;
        }

        [HttpPost("countries")]
        public async Task<IActionResult> GetCountriesAsync(PaginationRequest input)
        {
            var result = await _genericListService.GetCountriesAsync(input);
            return Ok(result);
        }
    }
}
