using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BuildingBlocks.Domain;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Contracts;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Commands;

/// <summary>
/// Create or Update a CRM Case within the WMS
/// 
/// structural overview:
///     1.  Case Identifier
///     2.  User editing the Case
///     3.  Type of Case
/// </summary>
public class CRUDCaseCommand : ICommand
{
    public CRMCaseDto CRMCase { get; set; }
    public Guid AssignToUserId { get; set; }
    public Guid ModifiedByUserId { get; set; }
    public DateTimeOffset ModifiedDate { get; set; }
}
