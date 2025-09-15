using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenSource.Domain.Dtos.User
{
    public class UserDto
    {
        public long Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? FullName
        {
            get
            {
                return (FirstName ?? string.Empty) + " " + (LastName ?? string.Empty);
            }
        }
        public long RoleId { get; set; }
        public string Token { get; set; }
        public string OtpCode { get; set; }
        public string PhoneNumber { get; set; }
    }
}
