using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using OpenSource.Application.Services.Interfaces;
using OpenSource.Domain.Dtos.Common.ResponseModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using OpenSource.Domain.Enums;
using OpenSource.Domain.Entities.Common;
using OpenSource.Domain.Interfaces.GenericRepository;
using Microsoft.Extensions.Options;
using System.Text.Json;
using OpenSource.Application.Services.Implementations;

namespace OpenSource.Application.Utilities
{
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
    public class PermissionCheckerAttribute : ActionFilterAttribute
    {
        public PermissionCheckerAttribute()
        {
        }

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {

#if DEBUG
            await next();
#else
          

            var logService = context.HttpContext.RequestServices.GetService<IRepository<ApplicationLog>>();
            var options = new JsonSerializerOptions
            {
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            var log = new ApplicationLog
            {
                ControllerName = context.RouteData.Values["controller"]?.ToString(),
                ActionName = context.RouteData.Values["action"]?.ToString(),
                Request = JsonSerializer.Serialize(context.ActionArguments, options),
                UserId = Convert.ToInt64(context.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value),
                Timestamp = DateTime.Now,
                UserAgent = context.HttpContext?.Request.Headers["User-Agent"],
                UserIp = context.HttpContext?.Connection.RemoteIpAddress?.ToString(),
            };

            var user = context.HttpContext.User;
            if (!user.Identity.IsAuthenticated)
            {

                var result = new JsonResult(new ResponseDto<bool>
                {
                    IsSuccessFull = false,
                    Data = false,
                    Message = "User is Not Authenticated.",
                    StatusCode = System.Net.HttpStatusCode.Unauthorized,
                })
                { StatusCode = StatusCodes.Status401Unauthorized };

                context.Result = result;


                log.Response = JsonSerializer.Serialize(new ResponseDto<bool>
                {
                    IsSuccessFull = false,
                    Data = false,
                    Message = "User is not Authenticated.",
                    StatusCode = System.Net.HttpStatusCode.Unauthorized,
                }, options);

                await logService.AddAsync(log);

                context.HttpContext.Items["LogHandledByPermissionChecker"] = true;

                return;
            }

            var userRole = user.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
            if (userRole == null || Convert.ToInt64(userRole) != 0)
            {
                context.Result = new ForbidResult();
                return;
            }

            var userRoleId = Convert.ToInt64(userRole);
            var permission = Convert.ToInt64(userRole);

            var userService = context.HttpContext.RequestServices.GetService<IUserService>();

            bool hasPermission = await userService.CheckUserHavePermission(userRoleId, (long)Permission);
            if (!hasPermission)
            {
                context.Result = new JsonResult(new ResponseDto<bool>
                {
                    IsSuccessFull = false,
                    Data = false,
                    Message = "Permission denied.",
                    StatusCode = System.Net.HttpStatusCode.Forbidden,
                })
                { StatusCode = StatusCodes.Status403Forbidden };


                log.Response = JsonSerializer.Serialize(new ResponseDto<bool>
                {
                    IsSuccessFull = false,
                    Data = false,
                    Message = "Permission denied.",
                    StatusCode = System.Net.HttpStatusCode.Forbidden,
                }, options);

                await logService.AddAsync(log);

                context.HttpContext.Items["LogHandledByPermissionChecker"] = true;
                return;
            }

            await next();
#endif

        }

    }
}
