using OpenSource.Domain.Dtos.Common.Pagination;
using OpenSource.Domain.Dtos.Common.ResponseModel;
using OpenSource.Domain.Entities.Account;
using OpenSource.Domain.Enums;
using OpenSource.Domain.Interfaces.GenericRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenSource.Data.Repositories.Auth
{
    public interface IUserRepository : IRepository<User>
    {
        Task<bool> CheckUserHavePermission(long roleId, long permissionId);
        Task<ListResponseDto<User>> GetPaginatedUsersList(PaginationDto request);
        Task<User> GetUserByUsername(string username);
        Task<bool> CheckUserExist(string phoneNumber);
        Task<bool> CheckUserExistByPhoneMumber(string phoneNumber);
        Task<bool> CheckUserExistByUsername(string username);
        Task<User> GetUserByMobile(string mobile);
        Task<User?> GetUserByEmail(string email);
        Task<User?> GetUserDetailById(long userId);
        Task<User> GetUserById(long id);
        Task<User> GetActiveORDeActiveUserById(long id);
        Task<RefreshToken?> GetRefreshToken(string token);
    }
}
