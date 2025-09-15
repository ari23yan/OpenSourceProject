using OpenSource.Domain.Dtos.Senders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenSource.Application.Senders
{
    public interface ISender
    {
        Task<bool> SendSmsForgetPassword(SendSmsDto sendSmsDto);
        Task<bool> SendLoginOtpCode(SendSmsDto sendSmsDto);
    }
}
