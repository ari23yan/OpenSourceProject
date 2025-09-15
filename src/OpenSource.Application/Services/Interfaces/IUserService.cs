using Microsoft.AspNetCore.Components.Forms;
using OpenSource.Domain.Dtos.Account;
using OpenSource.Domain.Dtos.Common.Pagination;
using OpenSource.Domain.Dtos.Common.ResponseModel;
using OpenSource.Domain.Dtos.User;
using OpenSource.Domain.Entities.Account;
using OpenSource.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenSource.Application.Services.Interfaces
{
    public interface IUserService
    {
        Task<(UserAuthResponse Result, UserDto? user)> Authenticate(AuthenticateDto authenticateDto);
        Task<bool> CheckUserHavePermission(long roleId, long permissionId);
        Task<ResponseDto<UserDto>> GetById(long userId);
        Task<ResponseDto<IEnumerable<UsersListDto>>> GetList(PaginationDto request);
        Task<ResponseDto<bool>> Add(AddUserDto request);
        Task<ResponseDto<bool>> DeleteById(long userId);
        Task<ResponseDto<bool>> Update(long userId, UpdateUserDto request);
        Task<ResponseDto<bool>> ToggleActivationStatusById(long userId);
        Task<ResponseDto<bool>> ChangePassword(long userId, string password);
        Task<ResponseDto<bool>> ForgetPassword(RequestForgetPasswordDto request);
        Task<(bool Result, UserDto? user)> ConfirmOtp(ConfrimOtpDto request);
        Task<ResponseDto<bool>> SubmitPassword(ForgetPasswordDto request);
        Task<ResponseDto<bool>> AddRefreshToken(long userId,string token,DateTime expireDate);
        Task<RefreshToken?> GetRefreshToken(RefreshTokenDto refreshTokenDto);
        Task<bool?> SetNewOtpCode(string otp,long userId);
    }
}
