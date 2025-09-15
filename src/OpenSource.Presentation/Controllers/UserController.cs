using Microsoft.AspNetCore.Mvc;
using OpenSource.Application.Services.Interfaces;
using OpenSource.Application.Utilities;
using OpenSource.Domain.Dtos.Account;
using OpenSource.Domain.Dtos.Common;
using OpenSource.Domain.Dtos.Common.Pagination;
using OpenSource.Domain.Dtos.Common.ResponseModel;
using OpenSource.Domain.Dtos.User;
using OpenSource.Domain.Enums;
using OpenSource.Presentation.Controllers.Common;

namespace OpenSource.Presentation.Controllers
{
    public class UserController : BaseController
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        [Route("users")]
        public async Task<IActionResult> List([FromQuery] PaginationDto request)
        {
            var result = await _userService.GetList(request);
            return Response(result);
        }

        [HttpGet]
        [Route("users/{id}")]
        public async Task<IActionResult> Get(long id)
        {
            var result = await _userService.GetById(id);
            return Response(result);
        }

        [HttpPost]
        [Route("users")]
        public async Task<IActionResult> Add([FromBody] AddUserDto request)
        {
            var result = await _userService.Add(request);
            return Response(result);
        }

        [HttpDelete]
        [Route("users/{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var result = await _userService.DeleteById(id);
            return Response(result);
        }

        [HttpPut]
        [Route("users/{id}/toggle-activation")]
        public async Task<IActionResult> ToggleActiveStatus(long id)
        {
            var result = await _userService.ToggleActivationStatusById(id);
            return Response(result);
        }

        [HttpPut]
        [Route("users/{id}")]
        public async Task<IActionResult> Update(long id, [FromBody] UpdateUserDto request)
        {
            var result = await _userService.Update(id, request);
            return Response(result);
        }
    }
}
