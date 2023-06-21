
using AutoMapper;

namespace OMS.WMS.Domain.CaseManagement;

public class MappingProfile : Profile
{
	public MappingProfile()
	{
        CreateMap<Models.Entities.CRMCase, Models.CRMCaseDto>();
        CreateMap<Models.Entities.CRMCaseAssignedToTeam, Models.CRMCaseAssignedToTeamDto>();
        CreateMap<Models.Entities.CRMCaseAssignedToUser, Models.CRMCaseAssignedToUserDto>();
        CreateMap<Models.Entities.CRMCaseDocument, Models.CRMCaseDocumentDto>();
        CreateMap<Models.Entities.CRMCaseDocumentStatus, Models.CRMCaseDocumentStatusDto>();
        CreateMap<Models.Entities.CRMCaseNote, Models.CRMCaseNoteDto>();
        CreateMap<Models.Entities.CRMCasePriority, Models.CRMCasePriorityDto>();
        CreateMap<Models.Entities.CRMCaseSource, Models.CRMCaseStatusChangeDto>();
        CreateMap<Models.Entities.CRMCaseStatus, Models.CRMCaseStatusDto>();
        CreateMap<Models.Entities.CRMCaseStatusChange, Models.CRMCaseStatusChangeDto>();
        CreateMap<Models.Entities.CRMCaseType, Models.CRMCaseTypeDto>();
    }
}
