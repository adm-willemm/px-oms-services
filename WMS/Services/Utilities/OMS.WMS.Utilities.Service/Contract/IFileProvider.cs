namespace OMS.WMS.Utilities.Service.Contract
{
    public interface IFileProvider
    {
        string[] GetFiles(string path, string file);
    }
}
