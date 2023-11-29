namespace OMS.WMS.Company.Service.Command.BankDetail;

public record UpdateCompanyBankDetailCommand(BuildingBlocks.Domain.Models.CompanyBankDetailDto model) : IRequest<OMSResponse> { }