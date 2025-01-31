using BuildingBlocks.Domain.Models;
using OMS.WMS.Inventory.Service.Models.Input;

namespace OMS.WMS.Inventory.Service.Models
{
    public class OrderRequest
    {
        public string CreationDate { get; set; }
        public string RetailerID { get; set; }       
        public string TellerID { get; set; }
        public string TerminalID { get; set; }
        public string Comments { get; set; }        
        public List<OrderItemInputModel> Items { get; set; }        
    }
}
