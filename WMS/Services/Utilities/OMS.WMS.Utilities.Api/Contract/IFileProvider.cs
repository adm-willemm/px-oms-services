namespace OMS.WMS.Utilities.Api.Contract
{
    public interface IFileProvider
    {
        string[] GetFiles(string path, string file);
    }
}
