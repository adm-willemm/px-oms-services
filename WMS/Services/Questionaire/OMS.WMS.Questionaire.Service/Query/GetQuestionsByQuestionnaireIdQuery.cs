using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.Questionnaire.Service.Query
{
    public record GetQuestionsByQuestionnaireIdQuery(Guid questionnaireId) : IRequest<OMSResponse>{}
}