using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.Questionnaire.Service.Command
{
    public record CreateQuestionnaireCommand(BuildingBlocks.Domain.Models.QuestionnaireDto model) : IRequest<OMSResponse>{}
}