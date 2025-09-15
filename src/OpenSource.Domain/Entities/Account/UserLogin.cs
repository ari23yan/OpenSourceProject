using OpenSource.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSource.Domain.Entities.Account
{
    public class UserLogin
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public User User { get; set; }
        public required string IpAddress { get; set; }
        public string? DeviceInfo { get; set; }
        public string? BrowserInfo { get; set; }
        public DateTime LoginDate { get; set; } = DateTime.Now;
    }
}
