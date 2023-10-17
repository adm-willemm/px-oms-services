using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using FluentValidation.Results;
using Mapster;
using OMS.WMS.Company.Data;
using OMS.WMS.Company.Data.Requests.Retailer;
using OMS.WMS.Company.Data.Validators.Retailers;
using OMS.WMS.Company.Service.Command.Retailer;

namespace OMS.WMS.Company.Service.Handler.Retailers;

public class CreateRetailerHandler : IRequestHandler<CreateRetailerCommand, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public CreateRetailerHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(CreateRetailerCommand request, CancellationToken cancellationToken)
    {
        var createRetailerRequest = request.CreateRetailerProfileRequest;
        var validationResult = ValidateRequest(createRetailerRequest);
        if (!validationResult.IsValid)
            return OMSResponse.BadRequestResponse(validationResult.Errors);

        var result = await _retailerService.GetRetailerById(createRetailerRequest.CompanyId);
        if (result.IsNotNull())
            return OMSResponse.CustomExistsResponse(JsonConverterExtension.ReformedJson(result).Adapt<RetailerProfileDto>(), CustomResponseMessages.AlreadyExists("Retailer"));

        var response = await _retailerService.CreateRetailerProfile(createRetailerRequest, createRetailerRequest.CompanyId);
        if (response.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.CreatedResponse(JsonConverterExtension.ReformedJson(result).Adapt<RetailerProfileDto>());
    }

    private static ValidationResult ValidateRequest(CreateRetailerProfileRequest createRetailerProfileRequest)
     => new CreateRetailerProfileRequestValidator().Validate(createRetailerProfileRequest);
}