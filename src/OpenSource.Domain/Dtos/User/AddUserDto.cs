using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenSource.Domain.Dtos.User
{
    public class AddUserDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string? PhoneNumber { get; set; }
        public long? CreatedBy { get; set; }
        public long RoleId { get; set; }
        [SwaggerSchema(ReadOnly = true)]
        public long UserId { get; set; }
    }
}
