
namespace OMS.WMS.Questionnaire.Service.Handler.Person;

using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.Questionnaire.Service.Interfaces;
using OMS.WMS.Questionnaire.Service.Query;

public class GetQuestionnaireByIdHandler : IRequestHandler<Query.GetQuestionnaireByIdQuery, OMSResponse>
{
    private readonly IQuestionnaireService _questionnaireService;

    public GetQuestionnaireByIdHandler(IQuestionnaireService companyService)
    {
        _questionnaireService = companyService;
    }    

    public async Task<OMSResponse> Handle(GetQuestionnaireByIdQuery request, CancellationToken cancellationToken)
    {
        var response = await _questionnaireService.GetQuestionnaireById(request.questionnaireId);

        return OMSResponse.CustomExistsResponse(response);
    }
}