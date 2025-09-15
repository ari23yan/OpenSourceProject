
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using OpenSource.Application.Senders;
using OpenSource.Application.Services.Interfaces;
using OpenSource.Application.Utilities;
using OpenSource.Domain.Dtos.Account;
using OpenSource.Domain.Dtos.Common.ResponseModel;
using OpenSource.Domain.Enums;
using OpenSource.Presentation.Controllers.Common;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Caching.Memory;
using OpenSource.Domain.Dtos.Senders;

namespace OpenSource.Presentation.Controllers
{
    public class AuthenticationController : BaseController
    {
        private readonly IConfiguration _configuration;
        private readonly IUserService _userService;
        private readonly ILogService _logService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ISender _sender;
        private readonly IMemoryCache _cache;

        public AuthenticationController(IUserService userService, ISender sender,
            IHttpContextAccessor httpContextAccessor,
            ILogService logService, IConfiguration configuration, IMemoryCache Cache)
        {
            _userService = userService;
            _configuration = configuration;
            _logService = logService;
            _httpContextAccessor = httpContextAccessor;
            _sender = sender;
            _cache = Cache;
        }
        [HttpPost]
        [Route("authenticate")]
        public async Task<IActionResult> Authenticate(AuthenticateDto request)
        {
            var auth = await _userService.Authenticate(request);

            switch (auth.Result)
            {

                case UserAuthResponse.NotFound:
                    return NotFound(new ResponseDto<string> { IsSuccessFull = false, Message = ErrorsMessages.UserNotfound, StatusCode = HttpStatusCode.NotFound });
                case UserAuthResponse.WrongPassword:
                    return BadRequest(new ResponseDto<string> { IsSuccessFull = false, Message = ErrorsMessages.UserORPasswrodIsWrong, StatusCode = HttpStatusCode.BadRequest });
                case UserAuthResponse.NotActive:
                    return BadRequest(new ResponseDto<string> { IsSuccessFull = false, Message = ErrorsMessages.NotActive, StatusCode = HttpStatusCode.BadRequest });
                case UserAuthResponse.Success:
#if DEBUG
                    var claims = new List<Claim>
                        {
                            new Claim(ClaimTypes.NameIdentifier, auth.user.Id.ToString()),
                            new Claim(ClaimTypes.Role, auth.user.RoleId.ToString()),
                        };
                    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Authentication:IssuerSigningKey"]));
                    var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
                    var tokenBuild = new JwtSecurityToken(
                        issuer: _configuration["Authentication:Issuer"],
                        audience: _configuration["Authentication:Audience"],
                        claims: claims,
                        expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configuration["JwtSettings:AccessTokenExpirationMinutes"])),
                        signingCredentials: credentials
                    );
                    var token = new JwtSecurityTokenHandler().WriteToken(tokenBuild);
                    var refreshToken = UtilityManager.GenerateRefreshToken();
                    await _userService.AddRefreshToken(auth.user.Id, refreshToken, DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configuration["JwtSettings:AccessTokenExpirationMinutes"])));
                    return Ok(new ResponseDto<AuthResponseDto> { IsSuccessFull = true, Data = new AuthResponseDto { Token = token, RefreshToken = refreshToken }, Message = ErrorsMessages.SuccessfullOperation, StatusCode = HttpStatusCode.OK });

#else
                    _cache.TryGetValue(auth.user.Id, out var expectedOtp);
                    if (expectedOtp == null)
                    {
                        return BadRequest(new ResponseDto<string> { IsSuccessFull = false, Message = ErrorsMessages.UnexpiredOtpAlreadyExists, StatusCode = HttpStatusCode.BadRequest });
                    }
                    var otp = UtilityManager.OtpGenrator();
                    TimeSpan ttl = TimeSpan.FromSeconds(120);
                    _cache.Set(auth.user.Id, otp, ttl);
                    await _sender.SendLoginOtpCode(new SendSmsDto { Code = otp, PhoneNumber = auth.user.PhoneNumber });
                    return Ok(new ResponseDto<string> { IsSuccessFull = true, Data = auth.user.PhoneNumber, Message = ErrorsMessages.OtpSended, StatusCode = HttpStatusCode.OK });
#endif

                default:
                    return BadRequest(new ResponseDto<string> { IsSuccessFull = false, Message = ErrorsMessages.FaildOperation, StatusCode = HttpStatusCode.BadRequest });
            }

        }

        [HttpPost]
        [Route("confirm-otp")]
        public async Task<IActionResult> ConfirmOtp(ConfrimOtpDto request)
        {
            var otpConfirmation = await _userService.ConfirmOtp(request);
            if (!otpConfirmation.Result)
            {
                return BadRequest(new ResponseDto<string> { IsSuccessFull = false, Message = ErrorsMessages.OtpIncorrect, StatusCode = HttpStatusCode.BadRequest });
            }
            var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, otpConfirmation.user.Id.ToString()),
                    new Claim(ClaimTypes.Role, otpConfirmation.user.RoleId.ToString()),
                };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Authentication:IssuerSigningKey"]));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var tokenBuild = new JwtSecurityToken(
                issuer: _configuration["Authentication:Issuer"],
                audience: _configuration["Authentication:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configuration["JwtSettings:AccessTokenExpirationMinutes"])),
                signingCredentials: credentials
            );
            var token = new JwtSecurityTokenHandler().WriteToken(tokenBuild);
            var refreshToken = UtilityManager.GenerateRefreshToken();
            await _userService.AddRefreshToken(otpConfirmation.user.Id, refreshToken, DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configuration["JwtSettings:AccessTokenExpirationMinutes"])));
            return Ok(new ResponseDto<AuthResponseDto> { IsSuccessFull = true, Data = new AuthResponseDto { Token = token, RefreshToken = refreshToken }, Message = ErrorsMessages.SuccessfullOperation, StatusCode = HttpStatusCode.OK });
        }

        [HttpPost]
        [Route("request-forgot-password")]
        public async Task<IActionResult> RequestForgotPassword(RequestForgetPasswordDto request)
        {
            var Request = await _userService.ForgetPassword(request);
            if (!Request.IsSuccessFull.Value)
            {
                return BadRequest(Request);
            }
            return Ok(new ResponseDto<string> { IsSuccessFull = true, Message = ErrorsMessages.SuccessfullOperation, StatusCode = HttpStatusCode.OK });
        }

        [HttpPut]
        [Route("confirm-forgot-password-otp")]
        public async Task<IActionResult> ConfirmForgotPasswordOtp(ConfrimOtpDto request)
        {
            var Request = await _userService.ConfirmOtp(request);
            if (!Request.Result)
            {
                return BadRequest(new ResponseDto<string> { IsSuccessFull = false, Message = ErrorsMessages.OtpIncorrect, StatusCode = HttpStatusCode.BadRequest });
            }
            return Ok(new ResponseDto<string> { IsSuccessFull = true, Data = Request.user.PhoneNumber, Message = ErrorsMessages.OtpSended, StatusCode = HttpStatusCode.OK });
        }

        [HttpPost]
        [Route("forgot-password")]
        public async Task<IActionResult> ForgotPassword(ForgetPasswordDto request)
        {
            var Request = await _userService.SubmitPassword(request);
            if (!Request.IsSuccessFull.Value)
            {
                return BadRequest(Request);
            }
            return Ok(Request);
        }
        [HttpPost]
        [Route("refresh-token")]
        public async Task<IActionResult> RefreshToken(RefreshTokenDto request)
        {
            var userToken = await _userService.GetRefreshToken(request);
            if (userToken == null)
            {
                return Unauthorized(new ResponseDto<string> { IsSuccessFull = false, Message = ErrorsMessages.TokenErrror, StatusCode = HttpStatusCode.Unauthorized });
            }

            var user = await _userService.GetUserById(userToken.UserId);
            var claims = new List<Claim>
                        {
                            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                            new Claim(ClaimTypes.Role, user.RoleId.ToString()),
                        };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Authentication:IssuerSigningKey"]));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var tokenBuild = new JwtSecurityToken(
                issuer: _configuration["Authentication:Issuer"],
                audience: _configuration["Authentication:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configuration["JwtSettings:AccessTokenExpirationMinutes"])),
                signingCredentials: credentials
            );
            var token = new JwtSecurityTokenHandler().WriteToken(tokenBuild);
            var refreshToken = UtilityManager.GenerateRefreshToken();
            await _userService.AddRefreshToken(user.Id, refreshToken, DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configuration["JwtSettings:AccessTokenExpirationMinutes"])));
            return Ok(new ResponseDto<AuthResponseDto> { IsSuccessFull = true, Data = new AuthResponseDto { Token = token, RefreshToken = refreshToken }, Message = ErrorsMessages.SuccessfullOperation, StatusCode = HttpStatusCode.OK });
        }

    }
}
