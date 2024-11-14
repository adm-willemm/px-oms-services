using BuildingBlocks.Domain.Enums;
using BuildingBlocks.Domain.Models;

namespace OMS.WMS.CaseManagement.Service.Models.Input
{
    public record JobCardActivityResponseInputModel
    {
        public Guid JobCardId { get; set; }
        public Guid JobCardActivityId { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTimeOffset Created { get; set; }

        public Guid ModifiedBy { get; set; }

        public DateTimeOffset Modified { get; set; }

        public List<JobCardActivityItemResponseDto> JobCardActivityItemResponses { get; set; } = new List<JobCardActivityItemResponseDto>();
    }
}
