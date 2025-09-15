using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenSource.Domain.Entities.Common
{
    public class ApplicationLog
    {
        public long Id { get; set; }
        public DateTime Timestamp { get; set; }
        public string? ControllerName { get; set; }
        public string? ActionName { get; set; }
        public string? Request { get; set; }
        public string? Response { get; set; }
        public string? Exception { get; set; }
        public long? UserId { get; set; }
        public string? UserIp { get; set; }
        public string? UserAgent { get; set; }
        public string? Source { get; set; }
        public string? InnerException { get; set; }
    }
}
