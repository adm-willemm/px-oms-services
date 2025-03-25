namespace OMS.WMS.Inventory.Api.Models
{
    public class OrderResponse
    {
        public DateTime CRMConsumableorderDate { get; set; }
        public string CRMCaseReference { get; set; }
        public string CRMConsumablesStatus { get; set; }
        public string ErrorMessage { get;set; }
    }
}
