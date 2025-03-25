using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.Inventory.Service.Models.Input
{
    public class OrderResponse
    {
        public DateTimeOffset CRMConsumableorderDate { get; set; }
        public string CRMCaseReference { get; set; }
        public string CRMConsumablesStatus { get; set; }
        public string ErrorMessage { get; set; }
    }
}
