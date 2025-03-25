
namespace OMS.WMS.Questionnaire.Service.Handler.Person;

using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.Questionnaire.Service.Interfaces;
using OMS.WMS.Questionnaire.Service.Query;

public class GetQuestionsByQuestionnaireIdHandler : IRequestHandler<Query.GetQuestionsByQuestionnaireIdQuery, OMSResponse>
{
    private readonly IQuestionService _questionService;

    public GetQuestionsByQuestionnaireIdHandler(IQuestionService questionService)
    {
        _questionService = questionService;
    }    

    public async Task<OMSResponse> Handle(GetQuestionsByQuestionnaireIdQuery request, CancellationToken cancellationToken)
    {
        var response = await _questionService.GetQuestionsByQuestionnaireId(request.questionnaireId);

        return OMSResponse.CustomExistsResponse(response);
    }
}