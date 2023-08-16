namespace OMS.WMS.CaseManagement.Service.Contract;

public interface ICrmAddOnsService
{
    Task<OMSResponse> GetAllCaseAreaAsync();
    Task<OMSResponse> GetAllCasePriorityAsync();
    Task<OMSResponse> GetAllCaseProblemTypeAsync(); 
    Task<OMSResponse> GetAllCaseSolutionTypeAsync(); 
    Task<OMSResponse> GetAllCaseSourceAsync();  
    Task<OMSResponse> GetAllCaseTypeAsync();    
}
