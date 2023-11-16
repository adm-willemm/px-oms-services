using OMS.WMS.Utilities.Service.Contract;

namespace OMS.WMS.Utilities.Service.Service
{
    public class PhysicalFileProvider : IFileProvider
    {
        public string[] GetFiles(string path, string file)
        {
            return Directory.GetFiles(path, file);
        }
    }
}
