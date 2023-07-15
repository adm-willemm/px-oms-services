using BuildingBlocks.Domain.Enums;

namespace BuildingBlocks.Domain.Constants
{
    public static class FolderNameConstants 
    {
        public static readonly Dictionary<Enum, string> _folderName = new() 
        {
            { 
                FoldersEnum.CaseSupportingDocumentsZip, "OMS\\Case\\SupportingDocuments\\" },
            };
    }
}
