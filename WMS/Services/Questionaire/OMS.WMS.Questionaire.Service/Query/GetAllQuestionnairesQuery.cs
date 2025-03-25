using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.Questionnaire.Service.Query
{
    public record GetAllQuestionnairesQuery (BuildingBlocks.Domain.Models.PaginationModel pagination, Data.Filters.GetQuestionnaireFilter Filter) : IRequest<OMSResponse>{}
}