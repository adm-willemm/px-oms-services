namespace OMS.WMS.Utilities.Service.Config
{
    public static class MapsterConfig
    {
        public static void RegisterMapsterConfiguration(this IServiceCollection services)
        {
            TypeAdapterConfig<DocumentsUploadRequest, CreateDocumentInputModel>.NewConfig()
                .Map(dest => dest.Comment, src => src.Comment)
                .Map(dest => dest.Description, src => src.Description)
                .Map(dest => dest.DocumentTypeId, src => src.DocumentTypeId)
                .Map(dest => dest.DocumentCategoryId, src => DocumentCategoryEnum.ZipFile)
                .Map(dest => dest.MimeType, src => ContentTypeConstants.Zip)
                .Map(dest => dest.HashSignature, src => string.Empty)
                .Map(dest => dest.EncryptionSalt, src => Guid.NewGuid())
                .Map(dest => dest.SourcedFrom, src => string.Empty)

                //ActionBy to be replaced by actual UserId
                .Map(dest => dest.ActionBy, src => Guid.NewGuid());

            TypeAdapterConfig.GlobalSettings.Scan(Assembly.GetExecutingAssembly());
        }
    }
}
