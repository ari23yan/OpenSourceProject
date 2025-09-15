using Azure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OpenSource.Application.Utilities;
using OpenSource.Domain.Dtos.Common.ResponseModel;

namespace OpenSource.Presentation.Controllers.Common
{
    [Route("api/admin")]
    [ApiController]
    [ServiceFilter(typeof(ApiLoggingFilter))]
    public class BaseController : ControllerBase
    {
        public IActionResult Response<T>(ResponseDto<T> result)
        {
            return StatusCode((int)result.StatusCode, result);
        }
    }
}
