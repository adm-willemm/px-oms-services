using BuildingBlocks.Domain.Models;
using OMS.WMS.Inventory.Service.Models.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OMS.WMS.Inventory.Service.Models;

namespace OMS.WMS.Inventory.Service.Infrastructure.Commands.ProductCommands
{
    public class PlaceProductOrderCommand : IRequest<OMSResponse>
    {
        public OrderRequest CreateProductOrderInputModel { get; }

        public PlaceProductOrderCommand(OrderRequest model)
        {
            CreateProductOrderInputModel = model;
        }
    }
}