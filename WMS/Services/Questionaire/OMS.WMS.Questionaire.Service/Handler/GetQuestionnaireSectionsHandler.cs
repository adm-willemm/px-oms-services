
namespace OMS.WMS.Questionnaire.Service.Handler.Person;

using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.Questionnaire.Service.Interfaces;
using OMS.WMS.Questionnaire.Service.Query;

public class GetQuestionnaireSectionsHandler : IRequestHandler<Query.GetQuestionnaireSectionsQuery, OMSResponse>
{
    private readonly IQuestionnaireService _questionService;

    public GetQuestionnaireSectionsHandler(IQuestionnaireService questionService)
    {
        _questionService = questionService;
    }    

    public async Task<OMSResponse> Handle(GetQuestionnaireSectionsQuery request, CancellationToken cancellationToken)
    {
        var response = await _questionService.GetQuestionnaireSections(request.questionnaireId);

        return OMSResponse.CustomExistsResponse(response);
    }
}