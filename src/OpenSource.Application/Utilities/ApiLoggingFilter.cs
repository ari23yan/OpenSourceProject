using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using OpenSource.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using OpenSource.Domain.Entities.Common;
using OpenSource.Domain.Dtos.Common.ResponseModel;
using OpenSource.Application.Services.Interfaces;
using OpenSource.Domain.Interfaces.GenericRepository;

namespace OpenSource.Application.Utilities
{
    public class ApiLoggingFilter : IAsyncActionFilter
    {
        private readonly IRepository<ApplicationLog> _logService;
        public ApiLoggingFilter(IRepository<ApplicationLog> logService)
        {
            _logService = logService;
        }
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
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

            var resultContext = await next();

            if (context.HttpContext.Items.ContainsKey("LogHandledByPermissionChecker") && (bool)context.HttpContext.Items["LogHandledByPermissionChecker"])
            {
                return;
            }

            if (resultContext.Exception != null)
            {
                log.Exception = resultContext.Exception.Message;
                log.Source = resultContext.Exception.Source;
                log.InnerException = resultContext.Exception.InnerException == null ? resultContext.Exception.StackTrace : resultContext.Exception.InnerException.ToString();
                resultContext.ExceptionHandled = true;


                var response = new ResponseDto<string>
                {
                    Data = null,
                    IsSuccessFull = false,
                    Message = ErrorsMessages.InternalServerError,
                    StatusCode = HttpStatusCode.InternalServerError,
                };
                log.Response = JsonSerializer.Serialize(response, options);

                resultContext.Result = new ObjectResult(response)
                {
                    StatusCode = (int)HttpStatusCode.InternalServerError
                };
            }
            else
            {
                if (resultContext.Result is ObjectResult objectResult)
                {
                    if (objectResult.Value is ResponseDto<string> responseDto)
                    {
                        if(responseDto.StatusCode == HttpStatusCode.InternalServerError)
                        {
                            log.Exception = responseDto?.Data;
                        }
                        log.Response = JsonSerializer.Serialize(responseDto, options);
                    }
                    else
                    {
                        log.Response = JsonSerializer.Serialize(objectResult.Value, options);
                    }
                }
            }
            await _logService.AddAsync(log);
        }
    }
}
