using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenSource.Domain.Dtos.Account
{
    public class RequestForgetPasswordDto
    {
        public string Username { get; set; }
        public string PhoneNumber { get; set; }
    }
}
