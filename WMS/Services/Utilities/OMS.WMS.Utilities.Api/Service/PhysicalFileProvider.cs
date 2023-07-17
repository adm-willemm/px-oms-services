using OMS.WMS.Utilities.Api.Contract;

namespace OMS.WMS.Utilities.Api.Service
{
    public class PhysicalFileProvider : IFileProvider
    {
        public string[] GetFiles(string path, string file)
        {
            return Directory.GetFiles(path, file);
        }
    }
}
