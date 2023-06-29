namespace OMS.WMS.Utilities.Api
{
    public interface IFileProvider
    {
        string[] GetFiles(string path, string file);
    }

    public class PhysicalFileProvider : IFileProvider
    {
        public string[] GetFiles(string path, string file)
        {
            return Directory.GetFiles(path, file);
        }
    }
}
