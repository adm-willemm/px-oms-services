using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildingBlocks.Domain;

public abstract class BaseDtoReferenceType<TDto, TEntity> : BaseORMType<TDto, TEntity>
            where TDto : class, new()
            where TEntity : class, new()
{
    public int Id { get; set; }
    public string Code { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int SortId { get; set; } = 0;
}
