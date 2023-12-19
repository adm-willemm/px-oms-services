
namespace OMS.WMS.Questionnaire.Service.Handler.Person;

using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.Questionnaire.Service.Interfaces;
using OMS.WMS.Questionnaire.Service.Query;

public class GetAllQuestionnairesHandler : IRequestHandler<Query.GetAllQuestionnairesQuery, OMSResponse>
{
    private readonly IQuestionnaireService _questionnaireService;

    public GetAllQuestionnairesHandler(IQuestionnaireService questionnaireService)
    {
        _questionnaireService = questionnaireService;
    }    

    public async Task<OMSResponse> Handle(GetAllQuestionnairesQuery request, CancellationToken cancellationToken)
    {
        var response = await _questionnaireService.GetAllQuestionnaires(request.pagination, request.Filter, cancellationToken);
        var data = response.EntityData?.Adapt<List<QuestionnaireDto>>();

        return OMSResponse.CustomExistsResponse(
                    new
                    {
                        Companies = data,
                        CurrentPage = request.pagination.Page,
                        PageSize = request.pagination.PageSize,
                        OrderBy = request.pagination.SortBy,
                        TotalPages = (int)Math.Ceiling(response.TotalCount / (double)request.pagination.PageSize)
                    });
    }
}