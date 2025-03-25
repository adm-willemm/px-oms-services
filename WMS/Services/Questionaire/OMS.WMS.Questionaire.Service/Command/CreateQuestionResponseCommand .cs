using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.Questionnaire.Service.Command
{
    public record CreateQuestionResponseCommand(BuildingBlocks.Domain.Models.QuestionResponseDto model) : IRequest<OMSResponse>{}
}