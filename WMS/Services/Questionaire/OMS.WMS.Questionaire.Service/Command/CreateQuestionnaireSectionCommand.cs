using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.Questionnaire.Service.Command
{
    public record CreateQuestionnaireSectionCommand(BuildingBlocks.Domain.Models.QuestionSectionDto model) : IRequest<OMSResponse>{}
}