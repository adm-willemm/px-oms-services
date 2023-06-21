using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using OMS.WMS.Data.Services;

namespace OMS.WMS.Services.StockTicketService;

public interface IStockTicketService : Data.Interfaces.IBaseService<Models.Entities.StockTicket>
{
}
