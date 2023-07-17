using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Domain.Enums;
using Mapster;
using OMS.WMS.Utilities.Api.DTO.Request.Document;
using OMS.WMS.Utilities.Api.Infrastructure.Models.Requests;
using System.Reflection;

namespace OMS.WMS.Utilities.Api.Infrastructure.Config
{
    public static class MapsterConfig
    {
        public static void RegisterMapsterConfiguration(this IServiceCollection services)
        {
            TypeAdapterConfig<DocumentsUploadDto, CreateDocumentInputModel>.NewConfig()
                .Map(dest => dest.Comment, src => src.Comment)
                .Map(dest => dest.Description, src => src.Description)
                .Map(dest => dest.DocumentTypeId, src => src.DocumentTypeId)
                .Map(dest => dest.DocumentCategoryId, src => DocumentCategoryEnum.ZipFile)
                .Map(dest => dest.MimeType, src => ContentTypeConstants.ZIP)
                .Map(dest => dest.HashSignature, src => string.Empty)
                .Map(dest => dest.EncryptionSalt, src => Guid.NewGuid())
                .Map(dest => dest.SourcedFrom, src => string.Empty)

                //ActionBy to be replaced by actual UserId
                .Map(dest => dest.ActionBy, src => Guid.NewGuid());

            TypeAdapterConfig.GlobalSettings.Scan(Assembly.GetExecutingAssembly());
        }
    }
}
