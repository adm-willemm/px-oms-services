using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.Inventory.Service.Models.Input
{
    public record OrderStatusInputModel
    {       
        public string Name { get; set; }
        public string Description { get; set; }       
    }
}
