
namespace OMS.WMS.Utilities.Service.Extensions;

public static class Extensions
{
    public static string EnsureDirPathExists(this Guid refId, string rootPath, string pathSuffix)
    {
        var path = Path.Combine(Directory.GetCurrentDirectory(), rootPath, pathSuffix, refId.ToString().ToUpper());

        return Directory.Exists(path) ? path : Directory.CreateDirectory(path).FullName;
    }
}
