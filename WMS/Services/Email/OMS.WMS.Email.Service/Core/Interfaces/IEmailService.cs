using OMS.WMS.Email.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.Email.Service.Core.Interfaces
{
    public interface IEmailService
    {
        Task<bool> SendBulkEmail(EmailModel email);
        Task<bool> SendEmail(SingleEmailModel email, EmailDataModel? emailDataModel = null);
    }
}
