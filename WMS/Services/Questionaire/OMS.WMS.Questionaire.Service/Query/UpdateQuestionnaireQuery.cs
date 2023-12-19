using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.Questionnaire.Service.Query
{
    public record UpdateQuestionnaireQuery(QuestionnaireDto questionnaire) : IRequest<OMSResponse>{}
}