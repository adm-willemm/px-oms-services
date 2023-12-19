
namespace OMS.WMS.Questionnaire.Service.Handler.Person;

using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.Questionnaire.Service.Interfaces;
using OMS.WMS.Questionnaire.Service.Query;

public class GetQuestionByIdHandler : IRequestHandler<Query.GetQuestionByIdQuery, OMSResponse>
{
    private readonly IQuestionService _questionService;

    public GetQuestionByIdHandler(IQuestionService questionService)
    {
        _questionService = questionService;
    }    

    public async Task<OMSResponse> Handle(GetQuestionByIdQuery request, CancellationToken cancellationToken)
    {
        var response = await _questionService.GetQuestionById(request.questionId);

        return OMSResponse.CustomExistsResponse(response);
    }
}