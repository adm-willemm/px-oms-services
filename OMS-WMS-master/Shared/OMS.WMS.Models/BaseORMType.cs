using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.Models;

public abstract class BaseORMType<TDto, TEntity>
                            where TDto : class, new()
                            where TEntity : class, new()
{
    public bool IsActive { get; set; }
    public DateTimeOffset Created { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTimeOffset Modified { get; set; }
    public Guid ModifiedBy { get; set; }

    //#region MAPSTER IMPLEMENTATION

    //public TEntity ToEntity(TEntity entity)
    //{
    //    return (this as TDto).Adapt(entity);
    //}
    //public static TDto FromEntity(TEntity entity)
    //{
    //    return entity.Adapt<TDto>();
    //}
    //private TypeAdapterConfig Config { get; set; } = null!;
    //public virtual void AddCustomMappings() { }
    //protected TypeAdapterSetter<TDto, TEntity> SetCustomMappings()
    //    => Config.ForType<TDto, TEntity>();
    //protected TypeAdapterSetter<TEntity, TDto> SetCustomMappingsInverse()
    //    => Config.ForType<TEntity, TDto>();
    //public void Register(TypeAdapterConfig config)
    //{
    //    Config = config;
    //    AddCustomMappings();
    //}

    //#endregion
}
