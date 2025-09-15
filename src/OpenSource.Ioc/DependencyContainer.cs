using Microsoft.Extensions.DependencyInjection;
using OpenSource.Application.Security;
using OpenSource.Application.Senders;
using OpenSource.Application.Services.Implementations;
using OpenSource.Application.Services.Interfaces;
using OpenSource.Application.Utilities;
using OpenSource.Data.Repositories;
using OpenSource.Data.Repositories.Auth;
using OpenSource.Data.Repositories.GenericRepositories;
using OpenSource.Domain.Interfaces;
using OpenSource.Domain.Interfaces.GenericRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace OpenSource.Ioc
{
    public static class DependencyContainer
    {
        public static void AddDependencies(this IServiceCollection services)
        {
            services.AddHttpContextAccessor();
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            
            #region Services
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ILogService, LogService>();
            #endregion

            #region Repositories
            services.AddScoped<IUserRepository, UserRepository>();
            #endregion

            services.AddScoped<IPasswordHasher, PasswordHasher>();
            services.AddScoped<ISender, Sender>();
            services.AddScoped<ApiLoggingFilter>();
          
        }
    }
}
