namespace OMS.WMS.CaseManagement.Service.Models.Responses
{
    public record CrmCaseOverviewOutputModel 
    {
        public Guid CaseId { get; set; } 
        public string? RequestType { get; set; } 
        public string? AssignedTo { get; set; }   
        public double? TotalDistance { get; set; }   
        public string? CurrentStatus { get; set; }   
        public string? CurrentStatusSince { get; set; }    
        public int? ElapsedTime { get; set; } 
        public int? AssignedTime { get; set; }
        public int? PendingTime { get; set; }
        public int? AcknowledgedTime { get; set; } 
        public int? ResolvedTime { get; set; } 
    }
}
