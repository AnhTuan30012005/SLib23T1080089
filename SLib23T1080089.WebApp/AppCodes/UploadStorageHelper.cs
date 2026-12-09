namespace SLib23T1080089.WebApp;

/// <summary>
/// Tiện ích giải mã đường dẫn thư mục lưu trữ file upload nằm bên ngoài thư mục WebApp.
/// </summary>
public static class UploadStorageHelper
{
    public const string RequestPathPrefix = "/uploads";
    private const string DefaultRelativeFolder = "../SLib_Uploads";

    /// <summary>
    /// Trả về đường dẫn vật lý tuyệt đối tới thư mục gốc lưu file upload (tạo sẵn nếu chưa tồn tại).
    /// </summary>
    public static string ResolveUploadRoot(IConfiguration configuration, string contentRootPath)
    {
        var configured = configuration["UploadStoragePath"];
        var rawPath = string.IsNullOrWhiteSpace(configured) ? DefaultRelativeFolder : configured.Trim();
        var fullPath = Path.IsPathRooted(rawPath)
            ? Path.GetFullPath(rawPath)
            : Path.GetFullPath(Path.Combine(contentRootPath, rawPath));

        Directory.CreateDirectory(fullPath);
        return fullPath;
    }
}
