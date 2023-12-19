using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.Questionnaire.Service.Query
{
    public record GetQuestionnaireSectionsQuery(Guid questionnaireId) : IRequest<OMSResponse>{}
}