using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Zkyc.Client.Api.Controllers.V2
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("2.0")]

    public class AccountController : ControllerBase
    {


        [HttpGet]
        public IActionResult Get() => Ok("V2");
    }
}
