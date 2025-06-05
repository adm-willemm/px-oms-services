using BuildingBlocks.Domain.Filters;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Company.Service.Query.Contacts;
using OMS.WMS.Utilities.Service.Infrastructure.Commands;
using OMS.WMS.Utilities.Service.Infrastructure.Queries;

namespace OMS.WMS.Utilities.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LookupController : ControllerBase
{
    private readonly IMediator _mediator;
    public LookupController(IMediator mediator) => _mediator = mediator;

    [Produces("application/json")]
    [HttpPost, Route("CreateAddressType")]
    public async Task<IActionResult> CreateAddressType(BuildingBlocks.Domain.Models.AddressTypeDto model)
    {
        var response = await _mediator.Send(new CreateAddressTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateAddressType")]
    public async Task<IActionResult> UpdateAddressType(BuildingBlocks.Domain.Models.AddressTypeDto model)
    {
        var response = await _mediator.Send(new UpdateAddressTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAddressTypeById/{Id}")]
    public async Task<IActionResult> GetAddressTypeById(int Id)
    {
        var response = await _mediator.Send(new GetAddressTypeByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateApprovalType")]
    public async Task<IActionResult> CreateApprovalType(BuildingBlocks.Domain.Models.ApprovalTypeDto model)
    {
        var response = await _mediator.Send(new CreateApprovalTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateApprovalType")]
    public async Task<IActionResult> UpdateApprovalType(BuildingBlocks.Domain.Models.ApprovalTypeDto model)
    {
        var response = await _mediator.Send(new UpdateApprovalTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetApprovalTypeById/{Id}")]
    public async Task<IActionResult> GetApprovalTypeById(int Id)
    {
        var response = await _mediator.Send(new GetApprovalTypeByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateB2BChannel")]
    public async Task<IActionResult> CreateB2BChannel(BuildingBlocks.Domain.Models.B2BChannelDto model)
    {
        var response = await _mediator.Send(new CreateB2BChannelCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateB2BChannel")]
    public async Task<IActionResult> UpdateB2BChannel(BuildingBlocks.Domain.Models.B2BChannelDto model)
    {
        var response = await _mediator.Send(new UpdateB2BChannelCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetB2BChannelById/{Id}")]
    public async Task<IActionResult> GetB2BChannelById(int Id)
    {
        var response = await _mediator.Send(new GetB2BChannelByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateBankAccountType")]
    public async Task<IActionResult> CreateBankAccountType(BuildingBlocks.Domain.Models.BankAccountTypeDto model)
    {
        var response = await _mediator.Send(new CreateBankAccountTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateBankAccountType")]
    public async Task<IActionResult> UpdateBankAccountType(BuildingBlocks.Domain.Models.BankAccountTypeDto model)
    {
        var response = await _mediator.Send(new UpdateBankAccountTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetBankAccountTypeById/{Id}")]
    public async Task<IActionResult> GetBankAccountTypeById(int Id)
    {
        var response = await _mediator.Send(new GetBankAccountTypeByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateBusinessCategory")]
    public async Task<IActionResult> CreateBusinessCategory(BuildingBlocks.Domain.Models.BusinessCategoryDto model)
    {
        var response = await _mediator.Send(new CreateBusinessCategoryCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateBusinessCategory")]
    public async Task<IActionResult> UpdateBusinessCategory(BuildingBlocks.Domain.Models.BusinessCategoryDto model)
    {
        var response = await _mediator.Send(new UpdateBusinessCategoryCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetBusinessCategoryById/{Id}")]
    public async Task<IActionResult> GetBusinessCategoryById(int Id)
    {
        var response = await _mediator.Send(new GetBusinessCategoryByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateCashingType")]
    public async Task<IActionResult> CreateCashingType(BuildingBlocks.Domain.Models.CashingTypeDto model)
    {
        var response = await _mediator.Send(new CreateCashingTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCashingType")]
    public async Task<IActionResult> UpdateCashingType(BuildingBlocks.Domain.Models.CashingTypeDto model)
    {
        var response = await _mediator.Send(new UpdateCashingTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetCashingTypeById/{Id}")]
    public async Task<IActionResult> GetCashingTypeById(int Id)
    {
        var response = await _mediator.Send(new GetCashingTypeByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateCommissionClass")]
    public async Task<IActionResult> CreateCommissionClass(BuildingBlocks.Domain.Models.CommissionClassDto model)
    {
        var response = await _mediator.Send(new CreateCommissionClassCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCommissionClass")]
    public async Task<IActionResult> UpdateCommissionClass(BuildingBlocks.Domain.Models.CommissionClassDto model)
    {
        var response = await _mediator.Send(new UpdateCommissionClassCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetCommissionClassById/{Id}")]
    public async Task<IActionResult> GetCommissionClassById(int Id)
    {
        var response = await _mediator.Send(new GetCommissionClassByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateCompanyType")]
    public async Task<IActionResult> CreateCompanyType(BuildingBlocks.Domain.Models.CompanyTypeDto model)
    {
        var response = await _mediator.Send(new CreateCompanyTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCompanyType")]
    public async Task<IActionResult> UpdateCompanyType(BuildingBlocks.Domain.Models.CompanyTypeDto model)
    {
        var response = await _mediator.Send(new UpdateCompanyTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetCompanyTypeById/{Id}")]
    public async Task<IActionResult> GetCompanyTypeById(int Id)
    {
        var response = await _mediator.Send(new GetCompanyTypeByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateCountry")]
    public async Task<IActionResult> CreateCountry(BuildingBlocks.Domain.Models.CountryDto model)
    {
        var response = await _mediator.Send(new CreateCountryCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCountry")]
    public async Task<IActionResult> UpdateCountry(BuildingBlocks.Domain.Models.CountryDto model)
    {
        var response = await _mediator.Send(new UpdateCountryCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetCountryById/{Id}")]
    public async Task<IActionResult> GetCountryById(int Id)
    {
        var response = await _mediator.Send(new GetCountryByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateCRMCaseProblemType")]
    public async Task<IActionResult> CreateCRMCaseProblemType(BuildingBlocks.Domain.Models.CRMCaseProblemTypeDto model)
    {
        var response = await _mediator.Send(new CreateCRMCaseProblemTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCRMCaseProblemType")]
    public async Task<IActionResult> UpdateCRMCaseProblemType(BuildingBlocks.Domain.Models.CRMCaseProblemTypeDto model)
    {
        var response = await _mediator.Send(new UpdateCRMCaseProblemTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetCRMCaseProblemTypeById/{Id}")]
    public async Task<IActionResult> GetCRMCaseProblemTypeById(int Id)
    {
        var response = await _mediator.Send(new GetCRMCaseProblemTypeByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateCRMCaseRequestType")]
    public async Task<IActionResult> CreateCRMCaseRequestType(BuildingBlocks.Domain.Models.CRMCaseRequestTypeDto model)
    {
        var response = await _mediator.Send(new CreateCRMCaseRequestTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCRMCaseRequestType")]
    public async Task<IActionResult> UpdateCRMCaseRequestType(BuildingBlocks.Domain.Models.CRMCaseRequestTypeDto model)
    {
        var response = await _mediator.Send(new UpdateCRMCaseRequestTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetCRMCaseRequestTypeById/{Id}")]
    public async Task<IActionResult> GetCRMCaseRequestTypeById(int Id)
    {
        var response = await _mediator.Send(new GetCRMCaseRequestTypeByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateCRMCaseResolutionType")]
    public async Task<IActionResult> CreateCRMCaseResolutionType(BuildingBlocks.Domain.Models.CRMCaseResolutionTypeDto model)
    {
        var response = await _mediator.Send(new CreateCRMCaseResolutionTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCRMCaseResolutionType")]
    public async Task<IActionResult> UpdateCRMCaseResolutionType(BuildingBlocks.Domain.Models.CRMCaseResolutionTypeDto model)
    {
        var response = await _mediator.Send(new UpdateCRMCaseResolutionTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetCRMCaseResolutionTypeById/{Id}")]
    public async Task<IActionResult> GetCRMCaseResolutionTypeById(int Id)
    {
        var response = await _mediator.Send(new GetCRMCaseResolutionTypeByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateCRMCaseServiceType")]
    public async Task<IActionResult> CreateCRMCaseServiceType(BuildingBlocks.Domain.Models.CRMCaseServiceTypeDto model)
    {
        var response = await _mediator.Send(new CreateCRMCaseServiceTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCRMCaseServiceType")]
    public async Task<IActionResult> UpdateCRMCaseServiceType(BuildingBlocks.Domain.Models.CRMCaseServiceTypeDto model)
    {
        var response = await _mediator.Send(new UpdateCRMCaseServiceTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetCRMCaseServiceTypeById/{Id}")]
    public async Task<IActionResult> GetCRMCaseServiceTypeById(int Id)
    {
        var response = await _mediator.Send(new GetCRMCaseServiceTypeByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateCRMCaseType")]
    public async Task<IActionResult> CreateCRMCaseType(BuildingBlocks.Domain.Models.CRMCaseTypeDto model)
    {
        var response = await _mediator.Send(new CreateCRMCaseTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCRMCaseType")]
    public async Task<IActionResult> UpdateCRMCaseType(BuildingBlocks.Domain.Models.CRMCaseTypeDto model)
    {
        var response = await _mediator.Send(new UpdateCRMCaseTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetCRMCaseTypeById/{Id}")]
    public async Task<IActionResult> GetCRMCaseTypeById(int Id)
    {
        var response = await _mediator.Send(new GetCRMCaseTypeByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateCurrency")]
    public async Task<IActionResult> CreateCurrency(BuildingBlocks.Domain.Models.CurrencyDto model)
    {
        var response = await _mediator.Send(new CreateCurrencyCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCurrency")]
    public async Task<IActionResult> UpdateCurrency(BuildingBlocks.Domain.Models.CurrencyDto model)
    {
        var response = await _mediator.Send(new UpdateCurrencyCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetCurrencyById/{Id}")]
    public async Task<IActionResult> GetCurrencyById(int Id)
    {
        var response = await _mediator.Send(new GetCurrencyByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateDesignation")]
    public async Task<IActionResult> CreateDesignation(BuildingBlocks.Domain.Models.DesignationDto model)
    {
        var response = await _mediator.Send(new CreateDesignationCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateDesignation")]
    public async Task<IActionResult> UpdateDesignation(BuildingBlocks.Domain.Models.DesignationDto model)
    {
        var response = await _mediator.Send(new UpdateDesignationCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetDesignationById/{Id}")]
    public async Task<IActionResult> GetDesignationById(int Id)
    {
        var response = await _mediator.Send(new GetDesignationByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateMagisterialDistrict")]
    public async Task<IActionResult> CreateDistrict(BuildingBlocks.Domain.Models.DistrictDto model)
    {
        var response = await _mediator.Send(new CreateDistrictCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateMagisterialDistrict")]
    public async Task<IActionResult> UpdateDistrict(BuildingBlocks.Domain.Models.DistrictDto model)
    {
        var response = await _mediator.Send(new UpdateDistrictCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetMagisterialDistrictById/{Id}")]
    public async Task<IActionResult> GetDistrictById(int Id)
    {
        var response = await _mediator.Send(new GetDistrictByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateDocumentCategory")]
    public async Task<IActionResult> CreateDocumentCategory(BuildingBlocks.Domain.Models.DocumentCategoryDto model)
    {
        var response = await _mediator.Send(new CreateDocumentCategoryCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateDocumentCategory")]
    public async Task<IActionResult> UpdateDocumentCategory(BuildingBlocks.Domain.Models.DocumentCategoryDto model)
    {
        var response = await _mediator.Send(new UpdateDocumentCategoryCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetDocumentCategoryById/{Id}")]
    public async Task<IActionResult> GetDocumentCategoryById(int Id)
    {
        var response = await _mediator.Send(new GetDocumentCategoryByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateDocumentType")]
    public async Task<IActionResult> CreateDocumentType(BuildingBlocks.Domain.Models.DocumentTypeDto model)
    {
        var response = await _mediator.Send(new CreateDocumentTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateDocumentType")]
    public async Task<IActionResult> UpdateDocumentType(BuildingBlocks.Domain.Models.DocumentTypeDto model)
    {
        var response = await _mediator.Send(new UpdateDocumentTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetDocumentTypeById/{Id}")]
    public async Task<IActionResult> GetDocumentTypeById(int Id)
    {
        var response = await _mediator.Send(new GetDocumentTypeByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateFinancialClass")]
    public async Task<IActionResult> CreateFinancialClass(BuildingBlocks.Domain.Models.FinancialClassDto model)
    {
        var response = await _mediator.Send(new CreateFinancialClassCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateFinancialClass")]
    public async Task<IActionResult> UpdateFinancialClass(BuildingBlocks.Domain.Models.FinancialClassDto model)
    {
        var response = await _mediator.Send(new UpdateFinancialClassCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetFinancialClassById/{Id}")]
    public async Task<IActionResult> GetFinancialClassById(int Id)
    {
        var response = await _mediator.Send(new GetFinancialClassByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateGroupOption")]
    public async Task<IActionResult> CreateGroupOption(BuildingBlocks.Domain.Models.GroupOptionDto model)
    {
        var response = await _mediator.Send(new CreateGroupOptionCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateGroupOption")]
    public async Task<IActionResult> UpdateGroupOption(BuildingBlocks.Domain.Models.GroupOptionDto model)
    {
        var response = await _mediator.Send(new UpdateGroupOptionCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetGroupOptionById/{Id}")]
    public async Task<IActionResult> GetGroupOptionById(int Id)
    {
        var response = await _mediator.Send(new GetGroupOptionByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateITCRiskType")]
    public async Task<IActionResult> CreateITCRiskType(BuildingBlocks.Domain.Models.ITCRiskTypeDto model)
    {
        var response = await _mediator.Send(new CreateITCRiskTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateITCRiskType")]
    public async Task<IActionResult> UpdateITCRiskType(BuildingBlocks.Domain.Models.ITCRiskTypeDto model)
    {
        var response = await _mediator.Send(new UpdateITCRiskTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetITCRiskTypeById/{Id}")]
    public async Task<IActionResult> GetITCRiskTypeById(int Id)
    {
        var response = await _mediator.Send(new GetITCRiskTypeByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateJobCardType")]
    public async Task<IActionResult> CreateJobCardType(BuildingBlocks.Domain.Models.JobCardTypeDto model)
    {
        var response = await _mediator.Send(new CreateJobCardTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateJobCardType")]
    public async Task<IActionResult> UpdateJobCardType(BuildingBlocks.Domain.Models.JobCardTypeDto model)
    {
        var response = await _mediator.Send(new UpdateJobCardTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetJobCardTypeById/{Id}")]
    public async Task<IActionResult> GetJobCardTypeById(int Id)
    {
        var response = await _mediator.Send(new GetJobCardTypeByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateKeyAccountOption")]
    public async Task<IActionResult> CreateKeyAccountOption(BuildingBlocks.Domain.Models.KeyAccountOptionDto model)
    {
        var response = await _mediator.Send(new CreateKeyAccountOptionCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateKeyAccountOption")]
    public async Task<IActionResult> UpdateKeyAccountOption(BuildingBlocks.Domain.Models.KeyAccountOptionDto model)
    {
        var response = await _mediator.Send(new UpdateKeyAccountOptionCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetKeyAccountOptionById/{Id}")]
    public async Task<IActionResult> GetKeyAccountOptionById(int Id)
    {
        var response = await _mediator.Send(new GetKeyAccountOptionByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateOnlineType")]
    public async Task<IActionResult> CreateOnlineType(BuildingBlocks.Domain.Models.OnlineTypeDto model)
    {
        var response = await _mediator.Send(new CreateOnlineTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateOnlineType")]
    public async Task<IActionResult> UpdateOnlineType(BuildingBlocks.Domain.Models.OnlineTypeDto model)
    {
        var response = await _mediator.Send(new UpdateOnlineTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetOnlineTypeById/{Id}")]
    public async Task<IActionResult> GetOnlineTypeById(int Id)
    {
        var response = await _mediator.Send(new GetOnlineTypeByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreatePaymentMethod")]
    public async Task<IActionResult> CreatePaymentMethod(BuildingBlocks.Domain.Models.PaymentMethodDto model)
    {
        var response = await _mediator.Send(new CreatePaymentMethodCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdatePaymentMethod")]
    public async Task<IActionResult> UpdatePaymentMethod(BuildingBlocks.Domain.Models.PaymentMethodDto model)
    {
        var response = await _mediator.Send(new UpdatePaymentMethodCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetPaymentMethodById/{Id}")]
    public async Task<IActionResult> GetPaymentMethodById(int Id)
    {
        var response = await _mediator.Send(new GetPaymentMethodByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateProductCategory")]
    public async Task<IActionResult> CreateProductCategory(BuildingBlocks.Domain.Models.ProductCategoryDto model)
    {
        var response = await _mediator.Send(new CreateProductCategoryCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateProductCategory")]
    public async Task<IActionResult> UpdateProductCategory(BuildingBlocks.Domain.Models.ProductCategoryDto model)
    {
        var response = await _mediator.Send(new UpdateProductCategoryCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetProductCategoryById/{Id}")]
    public async Task<IActionResult> GetProductCategoryById(int Id)
    {
        var response = await _mediator.Send(new GetProductCategoryByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateProductClass")]
    public async Task<IActionResult> CreateProductClass(BuildingBlocks.Domain.Models.ProductClassDto model)
    {
        var response = await _mediator.Send(new CreateProductClassCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateProductClass")]
    public async Task<IActionResult> UpdateProductClass(BuildingBlocks.Domain.Models.ProductClassDto model)
    {
        var response = await _mediator.Send(new UpdateProductClassCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetProductClassById/{Id}")]
    public async Task<IActionResult> GetProductClassById(int Id)
    {
        var response = await _mediator.Send(new GetProductClassByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateProductType")]
    public async Task<IActionResult> CreateProductType(BuildingBlocks.Domain.Models.ProductTypeDto model)
    {
        var response = await _mediator.Send(new CreateProductTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateProductType")]
    public async Task<IActionResult> UpdateProductType(BuildingBlocks.Domain.Models.ProductTypeDto model)
    {
        var response = await _mediator.Send(new UpdateProductTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetProductTypeById/{Id}")]
    public async Task<IActionResult> GetProductTypeById(int Id)
    {
        var response = await _mediator.Send(new GetProductTypeByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateProvince")]
    public async Task<IActionResult> CreateProvince(BuildingBlocks.Domain.Models.ProvinceDto model)
    {
        var response = await _mediator.Send(new CreateProvinceCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateProvince")]
    public async Task<IActionResult> UpdateProvince(BuildingBlocks.Domain.Models.ProvinceDto model)
    {
        var response = await _mediator.Send(new UpdateProvinceCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetProvinceById/{Id}")]
    public async Task<IActionResult> GetProvinceById(int Id)
    {
        var response = await _mediator.Send(new GetProvinceByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateRegion")]
    public async Task<IActionResult> CreateRegion(BuildingBlocks.Domain.Models.RegionDto model)
    {
        var response = await _mediator.Send(new CreateRegionCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateRegion")]
    public async Task<IActionResult> UpdateRegion(BuildingBlocks.Domain.Models.RegionDto model)
    {
        var response = await _mediator.Send(new UpdateRegionCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetRegionById/{Id}")]
    public async Task<IActionResult> GetRegionById(Guid Id)
    {
        var response = await _mediator.Send(new GetRegionByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateRetailerType")]
    public async Task<IActionResult> CreateRetailerType(BuildingBlocks.Domain.Models.RetailerTypeDto model)
    {
        var response = await _mediator.Send(new CreateRetailerTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateRetailerType")]
    public async Task<IActionResult> UpdateRetailerType(BuildingBlocks.Domain.Models.RetailerTypeDto model)
    {
        var response = await _mediator.Send(new UpdateRetailerTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetRetailerTypeById/{Id}")]
    public async Task<IActionResult> GetRetailerTypeById(int Id)
    {
        var response = await _mediator.Send(new GetRetailerTypeByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateSalesArea")]
    public async Task<IActionResult> CreateSalesArea(BuildingBlocks.Domain.Models.SalesAreaDto model)
    {
        var response = await _mediator.Send(new CreateSalesAreaCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateSalesArea")]
    public async Task<IActionResult> UpdateSalesArea(BuildingBlocks.Domain.Models.SalesAreaDto model)
    {
        var response = await _mediator.Send(new UpdateSalesAreaCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetSalesAreaById/{Id}")]
    public async Task<IActionResult> GetSalesAreaById(int Id)
    {
        var response = await _mediator.Send(new GetSalesAreaByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateStockTicketType")]
    public async Task<IActionResult> CreateStockTicketType(BuildingBlocks.Domain.Models.StockTicketTypeDto model)
    {
        var response = await _mediator.Send(new CreateStockTicketTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateStockTicketType")]
    public async Task<IActionResult> UpdateStockTicketType(BuildingBlocks.Domain.Models.StockTicketTypeDto model)
    {
        var response = await _mediator.Send(new UpdateStockTicketTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetStockTicketTypeById/{Id}")]
    public async Task<IActionResult> GetStockTicketTypeById(int Id)
    {
        var response = await _mediator.Send(new GetStockTicketTypeByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateStoreType")]
    public async Task<IActionResult> CreateStoreType(BuildingBlocks.Domain.Models.StoreTypeDto model)
    {
        var response = await _mediator.Send(new CreateStoreTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateStoreType")]
    public async Task<IActionResult> UpdateStoreType(BuildingBlocks.Domain.Models.StoreTypeDto model)
    {
        var response = await _mediator.Send(new UpdateStoreTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetStoreTypeById/{Id}")]
    public async Task<IActionResult> GetStoreTypeById(int Id)
    {
        var response = await _mediator.Send(new GetStoreTypeByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateTellerType")]
    public async Task<IActionResult> CreateTellerType(BuildingBlocks.Domain.Models.TellerTypeDto model)
    {
        var response = await _mediator.Send(new CreateTellerTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateTellerType")]
    public async Task<IActionResult> UpdateTellerType(BuildingBlocks.Domain.Models.TellerTypeDto model)
    {
        var response = await _mediator.Send(new UpdateTellerTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetTellerTypeById/{Id}")]
    public async Task<IActionResult> GetTellerTypeById(int Id)
    {
        var response = await _mediator.Send(new GetTellerTypeByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateTemplateName")]
    public async Task<IActionResult> CreateTemplateName(BuildingBlocks.Domain.Models.TemplateNameDto model)
    {
        var response = await _mediator.Send(new CreateTemplateNameCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateTemplateName")]
    public async Task<IActionResult> UpdateTemplateName(BuildingBlocks.Domain.Models.TemplateNameDto model)
    {
        var response = await _mediator.Send(new UpdateTemplateNameCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetTemplateNameById/{Id}")]
    public async Task<IActionResult> GetTemplateNameById(int Id)
    {
        var response = await _mediator.Send(new GetTemplateNameByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateTerminalType")]
    public async Task<IActionResult> CreateTerminalType(BuildingBlocks.Domain.Models.TerminalTypeDto model)
    {
        var response = await _mediator.Send(new CreateTerminalTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateTerminalType")]
    public async Task<IActionResult> UpdateTerminalType(BuildingBlocks.Domain.Models.TerminalTypeDto model)
    {
        var response = await _mediator.Send(new UpdateTerminalTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetTerminalTypeById/{Id}")]
    public async Task<IActionResult> GetTerminalTypeById(int Id)
    {
        var response = await _mediator.Send(new GetTerminalTypeByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateUOM")]
    public async Task<IActionResult> CreateUOM(BuildingBlocks.Domain.Models.UOMDto model)
    {
        var response = await _mediator.Send(new CreateUOMCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateUOM")]
    public async Task<IActionResult> UpdateUOM(BuildingBlocks.Domain.Models.UOMDto model)
    {
        var response = await _mediator.Send(new UpdateUOMCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetUOMById/{Id}")]
    public async Task<IActionResult> GetUOMById(int Id)
    {
        var response = await _mediator.Send(new GetUOMByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateUOMCategory")]
    public async Task<IActionResult> CreateUOMCategory(BuildingBlocks.Domain.Models.UOMCategoryDto model)
    {
        var response = await _mediator.Send(new CreateUOMCategoryCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateUOMCategory")]
    public async Task<IActionResult> UpdateUOMCategory(BuildingBlocks.Domain.Models.UOMCategoryDto model)
    {
        var response = await _mediator.Send(new UpdateUOMCategoryCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetUOMCategoryById/{Id}")]
    public async Task<IActionResult> GetUOMCategoryById(int Id)
    {
        var response = await _mediator.Send(new GetUOMCategoryByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateVATType")]
    public async Task<IActionResult> CreateVATType(BuildingBlocks.Domain.Models.VATTypeDto model)
    {
        var response = await _mediator.Send(new CreateVATTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateVATType")]
    public async Task<IActionResult> UpdateVATType(BuildingBlocks.Domain.Models.VATTypeDto model)
    {
        var response = await _mediator.Send(new UpdateVATTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetVATTypeById/{Id}")]
    public async Task<IActionResult> GetVATTypeById(int Id)
    {
        var response = await _mediator.Send(new GetVATTypeByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateWarehouseType")]
    public async Task<IActionResult> CreateWarehouseType(BuildingBlocks.Domain.Models.WarehouseTypeDto model)
    {
        var response = await _mediator.Send(new CreateWarehouseTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateWarehouseType")]
    public async Task<IActionResult> UpdateWarehouseType(BuildingBlocks.Domain.Models.WarehouseTypeDto model)
    {
        var response = await _mediator.Send(new UpdateWarehouseTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetWarehouseTypeById/{Id}")]
    public async Task<IActionResult> GetWarehouseTypeById(int Id)
    {
        var response = await _mediator.Send(new GetWarehouseTypeByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateWHTClass")]
    public async Task<IActionResult> CreateWHTClass(BuildingBlocks.Domain.Models.WHTClassDto model)
    {
        var response = await _mediator.Send(new CreateWHTClassCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateWHTClass")]
    public async Task<IActionResult> UpdateWHTClass(BuildingBlocks.Domain.Models.WHTClassDto model)
    {
        var response = await _mediator.Send(new UpdateWHTClassCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetWHTClassById/{Id}")]
    public async Task<IActionResult> GetWHTClassById(int Id)
    {
        var response = await _mediator.Send(new GetWHTClassByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateWHTType")]
    public async Task<IActionResult> CreateWHTType(BuildingBlocks.Domain.Models.WHTTypeDto model)
    {
        var response = await _mediator.Send(new CreateWHTTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateWHTType")]
    public async Task<IActionResult> UpdateWHTType(BuildingBlocks.Domain.Models.WHTTypeDto model)
    {
        var response = await _mediator.Send(new UpdateWHTTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetWHTTypeById/{Id}")]
    public async Task<IActionResult> GetWHTTypeById(int Id)
    {
        var response = await _mediator.Send(new GetWHTTypeByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllAddressType")]
    public async Task<IActionResult> GetAllAddressType()
    {
        var response = await _mediator.Send(new GetAllAddressTypeQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllApprovalType")]
    public async Task<IActionResult> GetAllApprovalType()
    {
        var response = await _mediator.Send(new GetAllApprovalTypeQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllB2BChannel")]
    public async Task<IActionResult> GetAllB2BChannel()
    {
        var response = await _mediator.Send(new GetAllB2BChannelQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllBankAccountType")]
    public async Task<IActionResult> GetAllBankAccountType()
    {
        var response = await _mediator.Send(new GetAllBankAccountTypeQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllBusinessCategory")]
    public async Task<IActionResult> GetAllBusinessCategory()
    {
        var response = await _mediator.Send(new GetAllBusinessCategoryQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllCashingType")]
    public async Task<IActionResult> GetAllCashingType()
    {
        var response = await _mediator.Send(new GetAllCashingTypeQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllCommissionClass")]
    public async Task<IActionResult> GetAllCommissionClass()
    {
        var response = await _mediator.Send(new GetAllCommissionClassQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllCompanyType")]
    public async Task<IActionResult> GetAllCompanyType()
    {
        var response = await _mediator.Send(new GetAllCompanyTypeQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllCountry")]
    public async Task<IActionResult> GetAllCountry()
    {
        var response = await _mediator.Send(new GetAllCountryQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllCRMCaseProblemType")]
    public async Task<IActionResult> GetAllCRMCaseProblemType()
    {
        var response = await _mediator.Send(new GetAllCRMCaseProblemTypeQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllCRMCaseRequestType")]
    public async Task<IActionResult> GetAllCRMCaseRequestType()
    {
        var response = await _mediator.Send(new GetAllCRMCaseRequestTypeQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllCRMCaseResolutionType")]
    public async Task<IActionResult> GetAllCRMCaseResolutionType()
    {
        var response = await _mediator.Send(new GetAllCRMCaseResolutionTypeQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllCRMCaseServiceType")]
    public async Task<IActionResult> GetAllCRMCaseServiceType()
    {
        var response = await _mediator.Send(new GetAllCRMCaseServiceTypeQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllCRMCaseType")]
    public async Task<IActionResult> GetAllCRMCaseType()
    {
        var response = await _mediator.Send(new GetAllCRMCaseTypeQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllCurrency")]
    public async Task<IActionResult> GetAllCurrency()
    {
        var response = await _mediator.Send(new GetAllCurrencyQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllDesignation")]
    public async Task<IActionResult> GetAllDesignation()
    {
        var response = await _mediator.Send(new GetAllDesignationQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllMagisterialDistrict")]
    public async Task<IActionResult> GetAllDistrict()
    {
        var response = await _mediator.Send(new GetAllDistrictQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllDocumentCategory")]
    public async Task<IActionResult> GetAllDocumentCategory()
    {
        var response = await _mediator.Send(new GetAllDocumentCategoryQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllDocumentType")]
    public async Task<IActionResult> GetAllDocumentType()
    {
        var response = await _mediator.Send(new GetAllDocumentTypeQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllFinancialClass")]
    public async Task<IActionResult> GetAllFinancialClass()
    {
        var response = await _mediator.Send(new GetAllFinancialClassQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllGroupOption")]
    public async Task<IActionResult> GetAllGroupOption()
    {
        var response = await _mediator.Send(new GetAllGroupOptionQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllITCRiskType")]
    public async Task<IActionResult> GetAllITCRiskType()
    {
        var response = await _mediator.Send(new GetAllITCRiskTypeQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllJobCardType")]
    public async Task<IActionResult> GetAllJobCardType()
    {
        var response = await _mediator.Send(new GetAllJobCardTypeQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllKeyAccountOption")]
    public async Task<IActionResult> GetAllKeyAccountOption()
    {
        var response = await _mediator.Send(new GetAllKeyAccountOptionQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllOnlineType")]
    public async Task<IActionResult> GetAllOnlineType()
    {
        var response = await _mediator.Send(new GetAllOnlineTypeQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllPaymentMethod")]
    public async Task<IActionResult> GetAllPaymentMethod()
    {
        var response = await _mediator.Send(new GetAllPaymentMethodQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllProductCategory")]
    public async Task<IActionResult> GetAllProductCategory()
    {
        var response = await _mediator.Send(new GetAllProductCategoryQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllProductClass")]
    public async Task<IActionResult> GetAllProductClass()
    {
        var response = await _mediator.Send(new GetAllProductClassQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllProductType")]
    public async Task<IActionResult> GetAllProductType()
    {
        var response = await _mediator.Send(new GetAllProductTypeQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllProvince")]
    public async Task<IActionResult> GetAllProvince()
    {
        var response = await _mediator.Send(new GetAllProvinceQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllRegion")]
    public async Task<IActionResult> GetAllRegion()
    {
        var response = await _mediator.Send(new GetAllRegionQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllRetailerType")]
    public async Task<IActionResult> GetAllRetailerType()
    {
        var response = await _mediator.Send(new GetAllRetailerTypeQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllSalesArea")]
    public async Task<IActionResult> GetAllSalesArea()
    {
        var response = await _mediator.Send(new GetAllSalesAreaQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllStockTicketType")]
    public async Task<IActionResult> GetAllStockTicketType()
    {
        var response = await _mediator.Send(new GetAllStockTicketTypeQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllStoreType")]
    public async Task<IActionResult> GetAllStoreType()
    {
        var response = await _mediator.Send(new GetAllStoreTypeQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllTellerType")]
    public async Task<IActionResult> GetAllTellerType()
    {
        var response = await _mediator.Send(new GetAllTellerTypeQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllTemplateName")]
    public async Task<IActionResult> GetAllTemplateName()
    {
        var response = await _mediator.Send(new GetAllTemplateNameQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllTerminalType")]
    public async Task<IActionResult> GetAllTerminalType()
    {
        var response = await _mediator.Send(new GetAllTerminalTypeQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllUOM")]
    public async Task<IActionResult> GetAllUOM()
    {
        var response = await _mediator.Send(new GetAllUOMQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllUOMCategory")]
    public async Task<IActionResult> GetAllUOMCategory()
    {
        var response = await _mediator.Send(new GetAllUOMCategoryQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllVATType")]
    public async Task<IActionResult> GetAllVATType()
    {
        var response = await _mediator.Send(new GetAllVATTypeQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllWarehouseType")]
    public async Task<IActionResult> GetAllWarehouseType()
    {
        var response = await _mediator.Send(new GetAllWarehouseTypeQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllWHTClass")]
    public async Task<IActionResult> GetAllWHTClass()
    {
        var response = await _mediator.Send(new GetAllWHTClassQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllWHTType")]
    public async Task<IActionResult> GetAllWHTType()
    {
        var response = await _mediator.Send(new GetAllWHTTypeQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllActiveRegions")]
    public async Task<IActionResult> GetAllActiveRegions()
    {
        var response = await _mediator.Send(new GetAllActiveRegionQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllActivePrimaryRegions")]
    public async Task<IActionResult> GetAllActivePrimaryRegions()
    {
        var response = await _mediator.Send(new GetAllActivePrimaryRegionQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllJobCardResolutionType1")]
    public async Task<IActionResult> GetAllJobCardResolutionType1()
    {
        var response = await _mediator.Send(new GetAllJobCardResolutionType1Query());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllActiveJobCardResolutionType1")]
    public async Task<IActionResult> GetAllActiveJobCardResolutionType1()
    {
        var response = await _mediator.Send(new GetAllActiveJobCardResolutionType1Query());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllJobCardResolutionType2")]
    public async Task<IActionResult> GetAllJobCardResolutionType2()
    {
        var response = await _mediator.Send(new GetAllJobCardResolutionType2Query());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllActiveJobCardResolutionType2")]
    public async Task<IActionResult> GetAllActiveJobCardResolutionType2()
    {
        var response = await _mediator.Send(new GetAllActiveJobCardResolutionType2Query());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllJobCardResolutionType3")]
    public async Task<IActionResult> GetAllJobCardResolutionType3()
    {
        var response = await _mediator.Send(new GetAllJobCardResolutionType3Query());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllActiveJobCardResolutionType3")]
    public async Task<IActionResult> GetAllActiveJobCardResolutionType3()
    {
        var response = await _mediator.Send(new GetAllActiveJobCardResolutionType3Query());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllCRMCaseChannel")]
    public async Task<IActionResult> GetAllCRMCaseChannel()
    {
        var response = await _mediator.Send(new GetAllCRMCaseChannelQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllActiveCRMCaseChannel")]
    public async Task<IActionResult> GetAllActiveCRMCaseChannel()
    {
        var response = await _mediator.Send(new GetAllActiveCRMCaseChannelQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllCRMCaseSource")]
    public async Task<IActionResult> GetAllCRMCaseSource()
    {
        var response = await _mediator.Send(new GetAllCRMCaseSourceQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllActiveCRMCaseSource")]
    public async Task<IActionResult> GetAllActiveCRMCaseSource()
    {
        var response = await _mediator.Send(new GetAllActiveCRMCaseSourceQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllCRMCaseReporterType")]
    public async Task<IActionResult> GetAllCRMCaseReporterType()
    {
        var response = await _mediator.Send(new GetAllCRMCaseReporterTypeQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllActiveCRMCaseReporterType")]
    public async Task<IActionResult> GetAllActiveCRMCaseReporterType()
    {
        var response = await _mediator.Send(new GetAllActiveCRMCaseReporterTypeQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateCRMCaseClassificationReporterTypeChannel")]
    public async Task<IActionResult> CreateCRMCaseClassificationReporterTypeChannel(BuildingBlocks.Domain.Models.CRMCaseClassificationReporterTypeChannelDto model)
    {
        var response = await _mediator.Send(new CreateCRMCaseClassificationReporterTypeChannelCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCRMCaseClassificationReporterTypeChannel")]
    public async Task<IActionResult> UpdateCRMCaseClassificationReporterTypeChannel(BuildingBlocks.Domain.Models.CRMCaseClassificationReporterTypeChannelDto model)
    {
        var response = await _mediator.Send(new UpdateCRMCaseClassificationReporterTypeChannelCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetCRMCaseClassificationReporterTypeChannelByReporterTypeIdAndChannelId/{ReporterTypeId}/{ChannelId}")]
    public async Task<IActionResult> GetCRMCaseClassificationReporterTypeChannelByReporterTypeIdAndChannelId(int ReporterTypeId, int ChannelId)
    {
        var response = await _mediator.Send(new GetCRMCaseClassificationReporterTypeChannelByReporterTypeIdAndChannelIdQuery(ReporterTypeId, ChannelId));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllActiveCaseChannelByReporterTypeId/{ReporterTypeId}")]
    public async Task<IActionResult> GetAllActiveCaseChannelByReporterTypeId(int ReporterTypeId)
    {
        var response = await _mediator.Send(new GetAllActiveCaseChannelByReporterTypeIdQuery(ReporterTypeId));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllCaseChannelByReporterTypeId/{ReporterTypeId}")]
    public async Task<IActionResult> GetAllCaseChannelByReporterTypeId(int ReporterTypeId)
    {
        var response = await _mediator.Send(new GetAllCaseChannelByReporterTypeIdQuery(ReporterTypeId));
        return StatusCode(response.ResponseCode, response);
    }


    [Produces("application/json")]
    [HttpPost, Route("CreateCRMCaseClassificationChannelCategory")]
    public async Task<IActionResult> CreateCRMCaseClassificationChannelCategory(BuildingBlocks.Domain.Models.CRMCaseClassificationChannelCategoryDto model)
    {
        var response = await _mediator.Send(new CreateCRMCaseClassificationChannelCategoryCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCRMCaseClassificationChannelCategory")]
    public async Task<IActionResult> UpdateCRMCaseClassificationChannelCategory(BuildingBlocks.Domain.Models.CRMCaseClassificationChannelCategoryDto model)
    {
        var response = await _mediator.Send(new UpdateCRMCaseClassificationChannelCategoryCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetCRMCaseClassificationChannelCategoryByChannelIdAndCategoryId/{ChannelId}/{CategoryId}")]
    public async Task<IActionResult> GetCRMCaseClassificationChannelCategoryByChannelIdAndCategoryId(int ChannelId, int CategoryId)
    {
        var response = await _mediator.Send(new GetCRMCaseClassificationChannelCategoryByChannelIdAndCategoryIdQuery(ChannelId, CategoryId));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllActiveCaseCategoryByChannelId/{ChannelId}")]
    public async Task<IActionResult> GetAllActiveCaseCategoryByChannelId(int ChannelId)
    {
        var response = await _mediator.Send(new GetAllActiveCaseCategoryByChannelIdQuery(ChannelId));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllCaseCategoryByChannelId/{ChannelId}")]
    public async Task<IActionResult> GetAllCaseCategoryByChannelId(int ChannelId)
    {
        var response = await _mediator.Send(new GetAllCaseCategoryByChannelIdQuery(ChannelId));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateCRMCaseClassificationCategoryRequestType")]
    public async Task<IActionResult> CreateCRMCaseClassificationCategoryRequestType(BuildingBlocks.Domain.Models.CRMCaseClassificationCategoryRequestTypeDto model)
    {
        var response = await _mediator.Send(new CreateCRMCaseClassificationCategoryRequestTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCRMCaseClassificationCategoryRequestType")]
    public async Task<IActionResult> UpdateCRMCaseClassificationCategoryRequestType(BuildingBlocks.Domain.Models.CRMCaseClassificationCategoryRequestTypeDto model)
    {
        var response = await _mediator.Send(new UpdateCRMCaseClassificationCategoryRequestTypeCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetCRMCaseClassificationCategoryRequestTypeByCategoryIdAndRequestTypeId/{CategoryId}/{RequestTypeId}")]
    public async Task<IActionResult> GetCRMCaseClassificationCategoryRequestTypeByCategoryIdAndRequestTypeId(int CategoryId, int RequestTypeId)
    {
        var response = await _mediator.Send(new GetCRMCaseClassificationCategoryRequestTypeByCategoryIdAndRequestTypeIdQuery(CategoryId, RequestTypeId));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllActiveCaseRequestTypeByCategoryId/{CategoryId}")]
    public async Task<IActionResult> GetAllActiveCaseRequestTypeByCategoryId(int CategoryId)
    {
        var response = await _mediator.Send(new GetAllActiveCaseRequestTypeByCategoryIdQuery(CategoryId));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllCaseRequestTypeByCategoryId/{CategoryId}")]
    public async Task<IActionResult> GetAllCaseRequestTypeByCategoryId(int CategoryId)
    {
        var response = await _mediator.Send(new GetAllCaseRequestTypeByCategoryIdQuery(CategoryId));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateCRMCaseClassification")]
    public async Task<IActionResult> CreateCRMCaseClassification(BuildingBlocks.Domain.Models.CRMCaseClassificationDto model)
    {
        var response = await _mediator.Send(new CreateCRMCaseClassificationCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCRMCaseClassification")]
    public async Task<IActionResult> UpdateCRMCaseClassification(BuildingBlocks.Domain.Models.CRMCaseClassificationDto model)
    {
        var response = await _mediator.Send(new UpdateCRMCaseClassificationCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpPost, Route("GetCRMClassifications")]
    public async Task<IActionResult> GetCRMClassifications([FromBody] GetCRMCaseClassificationFilter filter, CancellationToken token = default)
    {
        var response = await _mediator.Send(new GetCRMCaseClassificationByFilterQuery(filter), token);
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetCRMCaseClassificationShortDescriptions")]
    public async Task<IActionResult> GetCRMCaseClassificationShortDescriptions(CancellationToken token = default)
    {
        var response = await _mediator.Send(new GetCRMCaseClassificationShortDescriptionsQuery(), token);
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetCRMCaseClassificationChannels")]
    public async Task<IActionResult> GetCRMCaseClassificationChannels(CancellationToken token = default)
    {
        var response = await _mediator.Send(new GetCRMCaseClassificationChannelsQuery(), token);
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetCRMCaseClassificationRootCauses")]
    public async Task<IActionResult> GetCRMCaseClassificationRootCauses(CancellationToken token = default)
    {
        var response = await _mediator.Send(new GetCRMCaseClassificationRootCausesQuery(), token);
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetCRMCaseClassificationShortDescriptionsIncludingInternal")]
    public async Task<IActionResult> GetCRMCaseClassificationShortDescriptionsIncludingInternal(CancellationToken token = default)
    {
        var response = await _mediator.Send(new GetCRMCaseClassificationShortDescriptionsIncludingInternalQuery(), token);
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllStockAuditType")]
    public async Task<IActionResult> GetAllStockAuditType()
    {
        var response = await _mediator.Send(new GetAllStockAuditTypeQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetStockAuditTypeById/{Id}")]
    public async Task<IActionResult> GetStockAuditTypeById(int Id)
    {
        var response = await _mediator.Send(new GetStockAuditTypeByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetStockAuditTypeByCode/{Code}")]
    public async Task<IActionResult> GetStockAuditTypeByCode(string Code)
    {
        var response = await _mediator.Send(new GetStockAuditTypeByCodeQuery(Code));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetStockAuditTypeByDescription/{Description}")]
    public async Task<IActionResult> GetStockAuditTypeByDescription(string Description)
    {
        var response = await _mediator.Send(new GetStockAuditTypeByDescriptionQuery(Description));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllStockAuditStatus")]
    public async Task<IActionResult> GetAllStockAuditStatus()
    {
        var response = await _mediator.Send(new GetAllStockAuditStatusQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetStockAuditStatusById/{Id}")]
    public async Task<IActionResult> GetStockAuditStatusById(int Id)
    {
        var response = await _mediator.Send(new GetStockAuditStatusByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetStockAuditStatusByCode/{Code}")]
    public async Task<IActionResult> GetStockAuditStatusByCode(string Code)
    {
        var response = await _mediator.Send(new GetStockAuditStatusByCodeQuery(Code));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetStockAuditStatusByDescription/{Description}")]
    public async Task<IActionResult> GetStockAuditStatusByDescription(string Description)
    {
        var response = await _mediator.Send(new GetStockAuditStatusByDescriptionQuery(Description));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllVehicleStatus")]
    public async Task<IActionResult> GetAllVehicleStatus()
    {
        var response = await _mediator.Send(new GetAllVehicleStatusQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllActiveVehicleStatus")]
    public async Task<IActionResult> GetAllActiveVehicleStatus()
    {
        var response = await _mediator.Send(new GetAllActiveVehicleStatusQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetVehicleStatusById/{Id}")]
    public async Task<IActionResult> GetVehicleStatusById(int Id)
    {
        var response = await _mediator.Send(new GetVehicleStatusByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllFuelType")]
    public async Task<IActionResult> GetAllFuelType()
    {
        var response = await _mediator.Send(new GetAllFuelTypeQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllActiveFuelType")]
    public async Task<IActionResult> GetAllActiveFuelType()
    {
        var response = await _mediator.Send(new GetAllActiveFuelTypeQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetFuelTypeById/{Id}")]
    public async Task<IActionResult> GetFuelTypeById(int Id)
    {
        var response = await _mediator.Send(new GetFuelTypeByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllFleetType")]
    public async Task<IActionResult> GetAllFleetType()
    {
        var response = await _mediator.Send(new GetAllFleetTypeQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllActiveFleetType")]
    public async Task<IActionResult> GetAllActiveFleetType()
    {
        var response = await _mediator.Send(new GetAllActiveFleetTypeQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetFleetTypeById/{Id}")]
    public async Task<IActionResult> GetFleetTypeById(int Id)
    {
        var response = await _mediator.Send(new GetFleetTypeByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }
}
