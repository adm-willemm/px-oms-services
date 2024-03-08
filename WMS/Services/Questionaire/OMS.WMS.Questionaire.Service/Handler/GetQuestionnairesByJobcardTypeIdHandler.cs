
namespace OMS.WMS.Questionnaire.Service.Handler.Person;

using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.Questionnaire.Service.Interfaces;
using OMS.WMS.Questionnaire.Service.Query;

public class GetQuestionnairesByJobcardTypeIdHandler : IRequestHandler<Query.GetQuestionnairesByJobcardTypeIdQuery, OMSResponse>
{
    private readonly IQuestionnaireService _questionnaireService;

    public GetQuestionnairesByJobcardTypeIdHandler(IQuestionnaireService questionnaireService)
    {
        _questionnaireService = questionnaireService;
    }    

    public async Task<OMSResponse> Handle(GetQuestionnairesByJobcardTypeIdQuery request, CancellationToken cancellationToken)
    {
        var response = await _questionnaireService.GetQuestionnairesByJobCardTypeId(request.jobcardTypeId);
        var data = response.Adapt<List<QuestionnaireDto>>();

        return OMSResponse.CustomExistsResponse(response);
    }
}