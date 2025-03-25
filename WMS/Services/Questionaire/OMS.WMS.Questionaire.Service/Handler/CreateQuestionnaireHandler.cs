
namespace OMS.WMS.Questionnaire.Service.Handler.Person;

using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.Questionnaire.Service.Command;
using OMS.WMS.Questionnaire.Service.Interfaces;
using OMS.WMS.Questionnaire.Service.Query;

public class CreateQuestionnaireHandler : IRequestHandler<CreateQuestionnaireCommand, OMSResponse>
{
    private readonly IQuestionnaireService _questionnaireService;

    public CreateQuestionnaireHandler(IQuestionnaireService questionService)
    {
        _questionnaireService = questionService;
    }    

    public async Task<OMSResponse> Handle(CreateQuestionnaireCommand request, CancellationToken cancellationToken)
    {
        var response = await _questionnaireService.CreateQuestionnaire(request.model.Adapt<Questionnaire>());

        return OMSResponse.CustomExistsResponse(response);
    }
}