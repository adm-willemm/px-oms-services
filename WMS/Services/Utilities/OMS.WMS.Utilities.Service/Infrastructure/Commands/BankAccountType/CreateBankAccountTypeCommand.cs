
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateBankAccountTypeCommand(BuildingBlocks.Domain.Models.BankAccountTypeDto model) : IRequest<OMSResponse> { }