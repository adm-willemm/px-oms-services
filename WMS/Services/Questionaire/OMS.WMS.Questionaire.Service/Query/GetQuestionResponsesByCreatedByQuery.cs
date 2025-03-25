using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.Questionnaire.Service.Query
{
    public record GetQuestionResponsesByCreatedByQuery(Guid createdBy, Guid jobcardId) : IRequest<OMSResponse>{}
}