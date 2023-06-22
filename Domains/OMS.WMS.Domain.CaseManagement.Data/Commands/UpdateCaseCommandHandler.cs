using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.Domain.CaseManagement.Data.Commands;

public class UpdateCaseCommandHandler : IUpdateCaseCommandHandler
{
    private readonly AutoMapper.IMapper autoMapper;
    private readonly Repositories.ICaseManagementRepository _repository;

    public UpdateCaseCommandHandler(
                        IMapper mpr,
                        Repositories.ICaseManagementRepository icmrepo)
    {
        this.autoMapper = mpr;
        this._repository = icmrepo;
    }

    public async Task<bool> HandleAsync(CRUDCaseCommand command)
    {
        await (new Validators.CRUDCaseCommandValidator()).ValidateAsync(command);

        /// 1.  validate inbound data model
        /// 2.  differentiate CRUD action being handled
        /// 3.  build appropriate entity & store to database
        //  create a job-card instance & store
        command.CRMCase.CreatedBy = command.ModifiedByUserId;
        command.CRMCase.Created = command.ModifiedDate;

        return await _repository.UpdateAsync(autoMapper.Map<Models.Entities.CRMCase>(command.CRMCase));
    }
}
