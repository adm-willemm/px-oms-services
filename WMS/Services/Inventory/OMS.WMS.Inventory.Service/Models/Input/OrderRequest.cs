using BuildingBlocks.Domain.Models;
using OMS.WMS.Inventory.Service.Models.Input;

namespace OMS.WMS.Inventory.Service.Models
{
    public class OrderRequest
    {
        public string CreationDate { get; set; }
        public int RetailerID { get; set; }       
        public int TellerID { get; set; }
        public int TerminalID { get; set; }
        public string Comments { get; set; } = string.Empty;
        public List<OrderItemInputModel> Items { get; set; }        
    }
}
