using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildingBlocks.Domain.Entities;


public class ReferenceDataEntity
{
    [Key]
    public int Id { get; set; }

    public string Code { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int SortId { get; set; } = 0;
    public bool IsActive { get; set; }
    public DateTimeOffset Created { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTimeOffset? Modified { get; set; }
    public Guid? ModifiedBy { get; set; }
}
