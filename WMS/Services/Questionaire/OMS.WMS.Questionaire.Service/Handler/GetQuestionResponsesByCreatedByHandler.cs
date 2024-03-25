
namespace OMS.WMS.Questionnaire.Service.Handler.Person;

using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.Questionnaire.Service.Interfaces;
using OMS.WMS.Questionnaire.Service.Query;

public class GetQuestionResponsesByCreatedByHandler : IRequestHandler<Query.GetQuestionResponsesByCreatedByQuery, OMSResponse>
{
    private readonly IQuestionService _questionService;

    public GetQuestionResponsesByCreatedByHandler(IQuestionService questionService)
    {
        _questionService = questionService;
    }    

    public async Task<OMSResponse> Handle(GetQuestionResponsesByCreatedByQuery request, CancellationToken cancellationToken)
    {
        var response = await _questionService.GetQuestionResponses(request.createdBy, request.jobcardId);

        return OMSResponse.CustomExistsResponse(response);
    }
}