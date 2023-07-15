using BuildingBlocks.Domain;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Models.Requests
{
    public class CreateCaseDetailsInputModel : BaseInputModel
    {
        public Guid CompanyId { get; set; } 
        public Guid ContactPersonId { get; set; }   
        public string? ContactPersonType { get; set; }   
        public int ServiceTypeId { get; set; } 
        public int RequestTypeId { get; set; }  
        public int CaseCategoryId { get; set; }  
        public int StockItemId { get; set; }    
        public int? ServiceCaseItemId { get; set; }     

        //Case assigned Team
        public Guid CrmTeamId { get; set; } 

        //Case Assigned User
        public Guid CrmUserId { get; set; }  
        public string? Description { get; set; }
        public Guid? FileReferenceToken { get; set; }      

    }
}
