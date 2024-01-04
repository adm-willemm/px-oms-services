using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.StockTicket.Service.Interface;
using OMS.WMS.StockTicket.Service.Query.StockTicket;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OMS.WMS.StockTicket.Service.Handler.StockTicket
{
    public class CreateStockTicketHandler : IRequestHandler<CreateStockTicketCommand, OMSResponse>
    {
        IStockTicketService _stockTicketService;
        public CreateStockTicketHandler(IStockTicketService companyService)
        {
            _stockTicketService = companyService;
        }

        public async Task<OMSResponse> Handle(CreateStockTicketCommand request, CancellationToken cancellationToken)
        {
            var instance = await _stockTicketService.GetStockTicketById(request.stockTicket.Id);
            if (instance != null)
                return OMSResponse.RecordExistsConflictResponse(request.stockTicket.Adapt<BuildingBlocks.Domain.Entities.StockTicket>(), "StockTicket record already exists!");

            var result = await _stockTicketService.InsertAsync(request.stockTicket.Adapt<BuildingBlocks.Domain.Entities.StockTicket>(), cancellationToken);
            if (result != null)
                return OMSResponse.SuccessResponse(result);

            return OMSResponse.CustomResponse(false);
        }
    }
}
