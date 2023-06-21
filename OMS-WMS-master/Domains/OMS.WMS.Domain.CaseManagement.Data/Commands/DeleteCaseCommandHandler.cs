using OMS.WMS.Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.Domain.CaseManagement.Data.Commands;

public class DeleteCaseCommandHandler : IDeleteCaseCommandHandler
{
    private readonly Repositories.ICaseManagementRepository _repository;

    public DeleteCaseCommandHandler(Repositories.ICaseManagementRepository icmrepo)
    {
        this._repository = icmrepo;
    }

    public async Task<bool> HandleAsync(CRUDCaseCommand command)
    {
        await (new Validators.CRUDCaseCommandValidator()).ValidateAsync(command);

        /// 1.  validate inbound data model
        /// 2.  differentiate CRUD action being handled
        /// 3.  build appropriate entity & store to database
        ////  NB! TODO, MUST VALIDATE CURRENT-STATUS BEFORE DELETION!
        return await _repository.DeleteAsync(command.CRMCase.Id);
    }
}
