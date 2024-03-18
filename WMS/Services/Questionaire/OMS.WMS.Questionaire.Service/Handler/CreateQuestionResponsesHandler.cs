
namespace OMS.WMS.Questionnaire.Service.Handler.Person;

using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.Questionnaire.Service.Command;
using OMS.WMS.Questionnaire.Service.Interfaces;
using OMS.WMS.Questionnaire.Service.Query;

public class CreateQuestionResponsesBulkHandler : IRequestHandler<CreateQuestionResponsesBulkCommand, OMSResponse>
{
    private readonly IQuestionService _questionService;

    public CreateQuestionResponsesBulkHandler(IQuestionService questionService)
    {
        _questionService = questionService;
    }    

    public async Task<OMSResponse> Handle(CreateQuestionResponsesBulkCommand request, CancellationToken cancellationToken)
    {
        IEnumerable<QuestionResponse>? response = null;
        
        {
            response = await _questionService.CreateQuestionResponses(request.model.Adapt<IEnumerable<QuestionResponse>>());
        }

        return OMSResponse.CustomExistsResponse(response);
    }
}