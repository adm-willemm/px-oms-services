using OMS.WMS.Retailer.Data.Requests.Contact;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.Retailer.Service.Command.Contacts
{
    public record UpdatePersonCommand(UpdatePersonRequest UpdatePersonRequest) : IRequest<OMSResponse>
    {
    }
}
