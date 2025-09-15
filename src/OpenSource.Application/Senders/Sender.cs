using Azure.Core;
using Farapayamak;
using OpenSource.Domain.Dtos.Senders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenSource.Application.Senders
{
    public class Sender : ISender
    {
        public static string Username = "";
        public static string Password = "";

        public async Task<bool> SendLoginOtpCode(SendSmsDto request)
        {
            try
            {
                RestClient restClient = new RestClient(Username, Password);
                restClient.BaseServiceNumber(request.Code, request.PhoneNumber, 306061);
                return true;
            }
            catch (Exception ex)
            {
                return false;
                throw;
            }
        }

        public async Task<bool> SendSmsForgetPassword(SendSmsDto request)
        {
            try
            {
                RestClient restClient = new RestClient(Username, Password);
                restClient.BaseServiceNumber(request.Code, request.PhoneNumber, 306061);
                return true;
            }
            catch (Exception ex)
            {
                return false;
                throw;
            }
        }
    }
}
