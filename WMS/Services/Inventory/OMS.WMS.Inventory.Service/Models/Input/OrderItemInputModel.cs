using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.Inventory.Service.Models.Input
{
    public record OrderItemInputModel
    {
        public string ExternalCode { get; set; }
        public int Quantity { get; set; }
    }
}
