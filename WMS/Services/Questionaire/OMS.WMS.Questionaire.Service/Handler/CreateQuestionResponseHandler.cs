
namespace OMS.WMS.Questionnaire.Service.Handler.Person;

using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.Questionnaire.Service.Command;
using OMS.WMS.Questionnaire.Service.Interfaces;
using OMS.WMS.Questionnaire.Service.Query;

public class CreateQuestionResponseHandler : IRequestHandler<CreateQuestionResponseCommand, OMSResponse>
{
    private readonly IQuestionService _questionService;

    public CreateQuestionResponseHandler(IQuestionService questionService)
    {
        _questionService = questionService;
    }    

    public async Task<OMSResponse> Handle(CreateQuestionResponseCommand request, CancellationToken cancellationToken)
    {
        var response = await _questionService.CreateQuestionResponse(request.model.Adapt<QuestionResponse>());

        return OMSResponse.CustomExistsResponse(response);
    }
}