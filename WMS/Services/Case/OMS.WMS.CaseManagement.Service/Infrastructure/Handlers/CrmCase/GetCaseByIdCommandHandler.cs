//using Mapster;
//using OMS.WMS.CaseManagement.Service.Models.Output;

//namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

//public class GetCaseByIdCommandHandler : IRequestHandler<GetCaseByIdQuery, OMSResponse>
//{
//    private readonly IGetQuery _getQuery;

//    public GetCaseByIdCommandHandler(
//                        IGetQuery getQuery)
//    {
//        _getQuery = getQuery;
//    }

//    public async Task<OMSResponse> Handle(GetCaseByIdQuery command, CancellationToken cancellationToken)
//    {
//        var crmCase = await _getQuery.GetAsync<CrmCaseOutputEvaluatedModel>(
//            CaseQueryConstants.GetCrmCaseById, new { command.CaseId });

//        CrmCaseOutputModel? data = new();

//        if (crmCase.IsNotNull())
//        {
//            data = crmCase.Adapt<CrmCaseOutputModel>();
//            data.CompanyDetails = crmCase.Adapt<CompanyDetailsModel>();
//            data.ContactPersonDetails = crmCase.Adapt<CompanyContactPersonDetailsModel>();
//        }

//        return OMSResponse.CustomExistsResponse(data.Id.IsNotNullOrEmpty() ? data : null);
//    }
//}

