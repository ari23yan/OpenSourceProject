using OpenSource.Application.Services.Interfaces;
using OpenSource.Domain.Entities.Common;
using OpenSource.Domain.Interfaces.GenericRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenSource.Application.Services.Implementations
{
    public class LogService : ILogService
    {
        private protected IRepository<ApplicationLog> _logRepository;
        public LogService(IRepository<ApplicationLog> logRepository)
        {
            _logRepository = logRepository;
        }
        public async void InsertLog(string ip, string controllerName, string actionName, string userAgent, Exception ex)
        {
            try
            {

          
            ApplicationLog log = new ApplicationLog
            {
                ActionName = actionName,
                ControllerName = controllerName,
                Exception = ex == null ? null : ex.ToString(),
                UserIp = ip,
                Source = ex.Source == null ? null : ex.Source,
                InnerException = ex.InnerException == null ? null : ex.InnerException.ToString(),
                Timestamp = DateTime.Now,
                UserAgent = userAgent,
            };
            await _logRepository.AddAsync(log);
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }
    }
}
