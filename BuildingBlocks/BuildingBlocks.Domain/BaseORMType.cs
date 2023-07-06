using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildingBlocks.Domain;

public abstract class BaseORMType<TDto, TEntity>
                            where TDto : class, new()
                            where TEntity : class, new()
{
    public bool IsActive { get; set; }
    public DateTimeOffset Created { get; set; } = DateTimeOffset.Now;
    public Guid CreatedBy { get; set; }
    public DateTimeOffset? Modified { get; set; } = DateTimeOffset.Now;
    public Guid? ModifiedBy { get; set; }
}
