using Amazon.Runtime;

namespace OMS.WMS.Utilities.Api.Request
{
    public class FileExportRequest
    {
        public string[] RIDs { get; set; }
        public Guid ModifiedBy { get; set; }
    }
}
