using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using OpenSource.Application.Security;
using OpenSource.Application.Senders;
using OpenSource.Application.Services.Interfaces;
using OpenSource.Application.Utilities;
using OpenSource.Data.Repositories.Auth;
using OpenSource.Domain.Dtos.Account;
using OpenSource.Domain.Dtos.Common.Pagination;
using OpenSource.Domain.Dtos.Common.ResponseModel;
using OpenSource.Domain.Dtos.Senders;
using OpenSource.Domain.Dtos.User;
using OpenSource.Domain.Entities.Account;
using OpenSource.Domain.Enums;
using OpenSource.Domain.Interfaces;
using OpenSource.Domain.Interfaces.GenericRepository;

namespace OpenSource.Application.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IMapper _mapper;
        private readonly IUserRepository _userRepository;
        private readonly ISender _sender;
        private readonly IRepository<RefreshToken> _refreshTokenRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IMemoryCache _cache;

        public UserService(IUserRepository userRepository,
            IRepository<RefreshToken> refreshTokenRepository,
            IMapper mapper, IPasswordHasher passwordHasher, ISender sender, IMemoryCache cache)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _mapper = mapper;
            _sender = sender;
            _refreshTokenRepository = refreshTokenRepository;
            _cache = cache;
        }

        public async Task<(UserAuthResponse Result, UserDto? user)> Authenticate(AuthenticateDto authenticateDto)
        {
            try
            {
                var user = await _userRepository.GetUserByUsername(authenticateDto.Username);
                if (user == null)
                {
                    return (UserAuthResponse.NotFound, null);
                }
                if (!user.IsActive)
                {
                    return (UserAuthResponse.NotActive, null);
                }
                var hashedPass = _passwordHasher.EncodePasswordMd5(authenticateDto.Password);
                if (user.Password != hashedPass)
                {
                    return (UserAuthResponse.WrongPassword, null);
                }
                var mappedUser = _mapper.Map<UserDto>(user);
                return (UserAuthResponse.Success, mappedUser);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<bool> CheckUserHavePermission(long roleId, long permissionId)
        {
            try
            {
                return await _userRepository.CheckUserHavePermission(roleId, permissionId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<ResponseDto<IEnumerable<UsersListDto>>> GetList(PaginationDto request)
        {
            try
            {
                var users = await _userRepository.GetPaginatedUsersList(request);
                var mappedUsers = _mapper.Map<IEnumerable<User>, IEnumerable<UsersListDto>>(users.List);
                return new ResponseDto<IEnumerable<UsersListDto>>
                {
                    IsSuccessFull = true,
                    Data = mappedUsers,
                    Message = ErrorsMessages.SuccessfullOperation,
                    StatusCode = System.Net.HttpStatusCode.OK,
                    TotalCount = users.TotalCount
                };
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<ResponseDto<bool>> Add(AddUserDto request)
        {
            try
            {
                if (await _userRepository.CheckUserExistByPhoneMumber(request.PhoneNumber))
                {
                    return new ResponseDto<bool> { IsSuccessFull = false, Message = ErrorsMessages.PhoneNumberAlreadyExist, StatusCode = System.Net.HttpStatusCode.BadRequest };
                }
                if (await _userRepository.CheckUserExistByUsername(request.Username))
                {
                    return new ResponseDto<bool> { IsSuccessFull = false, Message = ErrorsMessages.UsernameAlreadyExist, StatusCode = System.Net.HttpStatusCode.BadRequest };

                }
                request.Password = _passwordHasher.EncodePasswordMd5(request.Password);
                var mappedUser = _mapper.Map<User>(request);
                await _userRepository.AddAsync(mappedUser);
                return new ResponseDto<bool> { IsSuccessFull = true, Message = ErrorsMessages.SuccessfullOperation, StatusCode = System.Net.HttpStatusCode.OK };
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<ResponseDto<bool>> DeleteById(long userId)
        {
            try
            {
                var user = await _userRepository.GetActiveORDeActiveUserById(userId);
                if (user == null)
                {
                    return new ResponseDto<bool> { IsSuccessFull = false, Message = ErrorsMessages.FaildOperation, StatusCode = System.Net.HttpStatusCode.NotFound };
                }
                await _userRepository.SoftDelete(user);
                return new ResponseDto<bool> { IsSuccessFull = true, Message = ErrorsMessages.SuccessfullOperation, StatusCode = System.Net.HttpStatusCode.OK };
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public async Task<ResponseDto<bool>> ToggleActivationStatusById(long userId)
        {
            try
            {
                var user = await _userRepository.GetActiveORDeActiveUserById(userId);
                if (user == null)
                {
                    return new ResponseDto<bool> { IsSuccessFull = false, Message = ErrorsMessages.NotFound, StatusCode = System.Net.HttpStatusCode.NotFound };
                }
                await _userRepository.ToggleActivation(user);
                return new ResponseDto<bool> { IsSuccessFull = true, Message = ErrorsMessages.SuccessfullOperation, StatusCode = System.Net.HttpStatusCode.OK };
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<ResponseDto<bool>> Update(long userId, UpdateUserDto request)
        {
            try
            {
                var user = await _userRepository.GetUserById(userId);
                if (user == null)
                {
                    return new ResponseDto<bool> { IsSuccessFull = false, Message = ErrorsMessages.FaildOperation, StatusCode = System.Net.HttpStatusCode.NotFound };
                }
                if (request.PhoneNumber != null && request.PhoneNumber != "" && user.PhoneNumber != request.PhoneNumber)
                {
                    if (await _userRepository.CheckUserExistByPhoneMumber(request.PhoneNumber))
                    {
                        return new ResponseDto<bool> { IsSuccessFull = false, Message = ErrorsMessages.PhoneNumberAlreadyExist, StatusCode = System.Net.HttpStatusCode.BadRequest };
                    }
                }
                if (request.Username != null && request.Username != "" && user.Username != request.Username)
                {
                    if (await _userRepository.CheckUserExistByUsername(request.Username))
                    {
                        return new ResponseDto<bool> { IsSuccessFull = false, Message = ErrorsMessages.UsernameAlreadyExist, StatusCode = System.Net.HttpStatusCode.BadRequest };
                    }
                }
                var mappedUser = _mapper.Map(request, user);
                await _userRepository.UpdateAsync(user);
                return new ResponseDto<bool> { IsSuccessFull = true, Message = ErrorsMessages.SuccessfullOperation, StatusCode = System.Net.HttpStatusCode.OK };
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<ResponseDto<bool>> ChangePassword(long userId, string password)
        {
            try
            {
                var user = await _userRepository.GetUserById(userId);
                if (user == null)
                {
                    return new ResponseDto<bool> { IsSuccessFull = false, Message = ErrorsMessages.UserNotfound, StatusCode = System.Net.HttpStatusCode.NotFound };
                }
                user.Password = _passwordHasher.EncodePasswordMd5(password);
                user.ModifiedDate = DateTime.UtcNow;
                user.ModifiedBy = userId;
                await _userRepository.UpdateAsync(user);
                return new ResponseDto<bool> { IsSuccessFull = true, Message = ErrorsMessages.SuccessfullOperation, StatusCode = System.Net.HttpStatusCode.OK };
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<ResponseDto<bool>> ForgetPassword(RequestForgetPasswordDto request)
        {
            try
            {
                var user = await _userRepository.GetUserByMobile(request.PhoneNumber);
                if (user == null)
                {
                    return new ResponseDto<bool> { IsSuccessFull = false, Message = ErrorsMessages.UserNotfound, StatusCode = System.Net.HttpStatusCode.NotFound };
                }
                if (user.Username.ToLower() != request.Username.ToLower())
                {
                    return new ResponseDto<bool> { IsSuccessFull = false, Message = ErrorsMessages.UserNotfound, StatusCode = System.Net.HttpStatusCode.NotFound };

                }
                var otp = UtilityManager.OtpGenrator();
                TimeSpan ttl = TimeSpan.FromSeconds(120);
                _cache.Set(user.Id, otp, ttl);
                await _sender.SendSmsForgetPassword(new SendSmsDto { Code = otp, Username = user.Username, PhoneNumber = user.PhoneNumber });
                return new ResponseDto<bool> { IsSuccessFull = true, Message = ErrorsMessages.OtpSended, StatusCode = System.Net.HttpStatusCode.OK };
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public async Task<(bool Result, UserDto? user)> ConfirmOtp(ConfrimOtpDto request)
        {
            try
            {
                var user = await _userRepository.GetUserByMobile(request.PhoneNumber);
                if (user == null)
                {
                    return (false, null);
                }

                _cache.TryGetValue(user.Id, out var expectedOtp);
                if (expectedOtp == null)
                {
                    return (false, null);
                }

                if (!expectedOtp.Equals(request.Otp))
                {
                    return (false, null);
                }


                var mappedUser = _mapper.Map<UserDto>(user);
                return (true, mappedUser);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<ResponseDto<bool>> SubmitPassword(ForgetPasswordDto request)
        {
            try
            {
                var user = await _userRepository.GetUserByMobile(request.PhoneNumber);
                if (user == null)
                {
                    return new ResponseDto<bool> { IsSuccessFull = false, Message = ErrorsMessages.UserNotfound, StatusCode = System.Net.HttpStatusCode.NotFound };
                }
                user.Password = _passwordHasher.EncodePasswordMd5(request.Password);
                user.ModifiedDate = DateTime.UtcNow;
                user.ModifiedBy = user.Id;
                await _userRepository.UpdateAsync(user);
                return new ResponseDto<bool> { IsSuccessFull = true, Message = ErrorsMessages.SuccessfullOperation, StatusCode = System.Net.HttpStatusCode.OK };
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<ResponseDto<bool>> AddRefreshToken(long userId, string token, DateTime expireDate)
        {
            try
            {
                var user = await _userRepository.GetUserById(userId);
                if (user == null)
                {
                    return new ResponseDto<bool> { IsSuccessFull = false, Message = ErrorsMessages.UserNotfound, StatusCode = System.Net.HttpStatusCode.NotFound };
                }
                RefreshToken accessToken = new RefreshToken
                {
                    UserId = userId,
                    Token = token,
                    RefreshTokenExpiryTime = expireDate
                };
                await _refreshTokenRepository.AddAsync(accessToken);
                return new ResponseDto<bool> { IsSuccessFull = true, Message = ErrorsMessages.SuccessfullOperation, StatusCode = System.Net.HttpStatusCode.OK };
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<RefreshToken?> GetRefreshToken(RefreshTokenDto refreshTokenDto)
        {
            try
            {
                return await _userRepository.GetRefreshToken(refreshTokenDto.RefreshToken);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<ResponseDto<UserDto>> GetById(long userId)
        {
            try
            {
                var user = await _userRepository.GetUserById(userId);
                var mappedUser = _mapper.Map<UserDto>(user);
                return mappedUser;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<bool?> SetNewOtpCode(string otp, long userId)
        {
            try
            {
                var user = await _userRepository.GetUserById(userId);
                if (user == null)
                {
                    return false;
                }

                TimeSpan ttl = TimeSpan.FromSeconds(120);
                _cache.Set(user.Id, otp, ttl);
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
