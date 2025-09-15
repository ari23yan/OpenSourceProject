using Microsoft.EntityFrameworkCore;
using OpenSource.Data.Context;
using OpenSource.Data.Repositories.GenericRepositories;
using OpenSource.Domain.Dtos.Common.Pagination;
using OpenSource.Domain.Dtos.Common.ResponseModel;
using OpenSource.Domain.Entities.Account;
using OpenSource.Domain.Enums;
using OpenSource.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenSource.Data.Repositories.Auth
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<bool> CheckUserExist(string phoneNumber)
        {
            return await Context.Users
                 .AnyAsync(x => x.PhoneNumber.Equals(phoneNumber) && !x.IsDeleted && x.IsActive);
        }
        public async Task<User?> GetUserByEmail(string phoneNumber)
        {
            return await Context.Users.FirstOrDefaultAsync(x => x.PhoneNumber.Equals(phoneNumber) && !x.IsDeleted && x.IsActive);
        }
        public async Task<User?> GetUserById(long id)
        {
            return await Context.Users.FirstOrDefaultAsync(x => x.Id.Equals(id) && !x.IsDeleted && x.IsActive);
        }
        public async Task<User?> GetActiveORDeActiveUserById(long id)
        {
            return await Context.Users.FirstOrDefaultAsync(x => x.Id.Equals(id) && !x.IsDeleted);
        }
        public async Task<User?> GetUserDetailById(long userId)
        {
            return await Context.Users.FirstOrDefaultAsync(u => u.Id.Equals(userId) && !u.IsDeleted && u.IsActive);
        }
        public async Task<bool> CheckUserHavePermission(long roleId, long permissionId)
        {
            return true;
        }
        public async Task<User?> GetUserByMobile(string mobile)
        {
            return await Context.Users.FirstOrDefaultAsync(x => x.PhoneNumber.Equals(mobile));
        }
        public async Task<bool> CheckUserExistByPhoneMumber(string phoneNumber)
        {
            return await Context.Users.AnyAsync(x => x.PhoneNumber.Equals(phoneNumber) && !x.IsDeleted);
        }
        public async Task<bool> CheckUserExistByUsername(string username)
        {
            return await Context.Users.AnyAsync(x => x.Username.Equals(username) && !x.IsDeleted);
        }
        public async Task<User?> GetUserByUsername(string username)
        {
            return await Context.Users.FirstOrDefaultAsync(x => x.Username.Equals(username));
        }
        public async Task<ListResponseDto<User>> GetPaginatedUsersList(PaginationDto paginationRequest)
        {
            ListResponseDto<User> responseDto = new ListResponseDto<User>();

            var skipCount = (paginationRequest.PageNumber - 1) * paginationRequest.PageSize;
            IQueryable<User> query = Context.Users.Where(u => !u.IsDeleted);


            if (!string.IsNullOrWhiteSpace(paginationRequest.Searchkey))
            {
                query = query.Where(u => u.LastName.Contains(paginationRequest.Searchkey));
            }

            query = paginationRequest.FilterType == FilterType.Asc ?
                query.OrderBy(u => u.Id) :
                query.OrderByDescending(u => u.Id);

            responseDto.TotalCount = await query.CountAsync();
            var pagedQuery = query.Skip(skipCount).Take(paginationRequest.PageSize);
            responseDto.List = await pagedQuery.ToListAsync();
            return responseDto;
        }

        public async Task<RefreshToken?> GetRefreshToken(string token)
        {
            return await Context.RefreshTokens.FirstOrDefaultAsync(x => x.Token == token && x.RefreshTokenExpiryTime < DateTime.UtcNow);
        }
    }
}
