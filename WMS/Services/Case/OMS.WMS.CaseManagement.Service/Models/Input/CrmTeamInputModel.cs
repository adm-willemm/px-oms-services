namespace OMS.WMS.CaseManagement.Service.Models.Input
{

    public record CreateCrmTeamInputModel : BaseInputModel
    {
        public Guid Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsDeleted { get => false; }
        public bool IsActive { get => true; }     
    }

    public record UpdateCrmTeamInputModel : BaseInputModel
    {
        public Guid Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsDeleted { get => false; }
        public bool IsActive { get => true; }
    }

    public record DeleteCrmTeamInputModel : BaseInputModel
    {
        public Guid Id { get; set; }
    }
}
