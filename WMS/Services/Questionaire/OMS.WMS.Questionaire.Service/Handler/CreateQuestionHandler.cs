
namespace OMS.WMS.Questionnaire.Service.Handler.Person;

using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.Questionnaire.Service.Interfaces;
using OMS.WMS.Questionnaire.Service.Query;

public class CreateQuestionHandler : IRequestHandler<Query.CreateQuestionQuery, OMSResponse>
{
    private readonly IQuestionService _questionService;

    public CreateQuestionHandler(IQuestionService questionService)
    {
        _questionService = questionService;
    }    

    public async Task<OMSResponse> Handle(Query.CreateQuestionQuery request, CancellationToken cancellationToken)
    {
        var response = await _questionService.CreateQuestion(request.question.Adapt<Question>());

        return OMSResponse.CustomExistsResponse(response);
    }
}