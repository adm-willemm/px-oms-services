
namespace OMS.WMS.Questionnaire.Service.Handler.Person;

using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.Questionnaire.Service.Interfaces;
using OMS.WMS.Questionnaire.Service.Query;

public class GetQuestionResponseHandler : IRequestHandler<Query.GetQuestionResponseQuery, OMSResponse>
{
    private readonly IQuestionService _questionService;

    public GetQuestionResponseHandler(IQuestionService questionService)
    {
        _questionService = questionService;
    }    

    public async Task<OMSResponse> Handle(GetQuestionResponseQuery request, CancellationToken cancellationToken)
    {
        var response = await _questionService.GetQuestionResponses(request.questionId);

        return OMSResponse.CustomExistsResponse(response);
    }
}