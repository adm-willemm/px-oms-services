
namespace OMS.WMS.Questionnaire.Service.Handler.Person;

using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.Questionnaire.Service.Command;
using OMS.WMS.Questionnaire.Service.Interfaces;
using OMS.WMS.Questionnaire.Service.Query;

public class CreateQuestionSectionHandler : IRequestHandler<CreateQuestionnaireSectionCommand, OMSResponse>
{
    private readonly IQuestionnaireService _questionService;

    public CreateQuestionSectionHandler(IQuestionnaireService questionService)
    {
        _questionService = questionService;
    }    

    public async Task<OMSResponse> Handle(CreateQuestionnaireSectionCommand request, CancellationToken cancellationToken)
    {
        var response = await _questionService.CreateQuestionnaireSection(request.model.Adapt<QuestionSection>());

        return OMSResponse.CustomExistsResponse(response);
    }
}