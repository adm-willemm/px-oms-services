namespace OMS.WMS.Company.Service.Command.BankDetail;

public record CreateCompanyBankDetailCommand(BuildingBlocks.Domain.Models.CompanyBankDetailDto model) : IRequest<OMSResponse> { }