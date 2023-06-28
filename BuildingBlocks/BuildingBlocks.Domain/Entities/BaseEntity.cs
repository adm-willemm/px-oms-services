using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildingBlocks.Domain.Entities;

public class BaseEntity
{
    [Key]
    public Guid Id { get; set; }

    //public int Version { get; set; } = 0;
    public bool IsActive { get; set; }
    public DateTimeOffset Created { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTimeOffset? Modified { get; set; }
    public Guid? ModifiedBy { get; set; }

    //public Models.BaseEntity TagOnCreate()
    //{
    //    this.Created = DateTimeOffset.Now;
    //    this.CreatedBy = Guid.Parse("00000000-0000-0000-0000-000000000000");

    //    return this;
    //}
}
