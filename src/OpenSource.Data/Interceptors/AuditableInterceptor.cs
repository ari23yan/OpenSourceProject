using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using OpenSource.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using OpenSource.Domain.Entities.Account;
using OpenSource.Domain.Interfaces.GenericRepository;
using System.Net.Http;

namespace OpenSource.Data.Interceptors
{
    public class AuditableInterceptor: SaveChangesInterceptor
    {
        public override InterceptionResult<int> SavingChanges(
            DbContextEventData eventData,
            InterceptionResult<int> result)
        {
            SetDetails(eventData.Context);
            return base.SavingChanges(eventData, result);
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            SetDetails(eventData.Context);
            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        private void SetDetails(DbContext? dbContext)
        {
            var entries = dbContext?.ChangeTracker.Entries<BaseEntity>();

            var currentUser = GetCurrentUser();

            if (entries is not null)
            {
                foreach (var entry in entries)
                {
                    switch (entry.State)
                    {
                        case EntityState.Deleted:
                            entry.State = EntityState.Modified;
                            entry.Entity.IsDeleted = entry.Entity.IsDeleted == false ? true : false;
                            entry.Entity.DeletedDate = DateTime.Now;
                            entry.Entity.DeletedBy = currentUser;
                            break;
                        case EntityState.Modified:
                            entry.Entity.IsModified = true;
                            entry.Entity.IsActive = entry.Entity.IsActive == false ? true : false;
                            entry.Entity.ModifiedDate = DateTime.Now;
                            entry.Entity.ModifiedBy = currentUser;
                            break;
                        case EntityState.Added:
                            entry.Entity.CreatedDate = DateTime.Now;
                            entry.Entity.CreatedBy = currentUser;
                            break;
                        default:
                            break;
                    }
                }
            }
        }

        private long GetCurrentUser()
        {
            var context = new HttpContextAccessor().HttpContext;

            if (context?.User?.Identity == null || !context.User.Identity.IsAuthenticated)
                return 0;

            var user = context.User;
            var parseResult = long.TryParse(
                user.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value,
                out long userId);

            return parseResult ? userId : 0;
        }

    }
}
