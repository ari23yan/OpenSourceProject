using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenSource.Domain.Enums
{
    public enum  UserAuthResponse 
    {
        Success,
        NotFound,
        WrongPassword,
        NotActive,
        IsDeleted,
        InvalidSecretId,
        InvalidIpAddress,
        TooManyTries,
    }
}
