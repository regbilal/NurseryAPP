namespace Nursery.Api.Services;

/// <summary>Persistent uploads/DB paths. Set NURSERY_DATA_DIR=/data on Fly.io (mounted volume).</summary>
public class AppPaths
{
    public bool UsesExternalDataRoot { get; }
    public string UploadsDir { get; }
    public string BrandingDir { get; }
    public string ReceiptsDir { get; }

    public AppPaths(IConfiguration config, IWebHostEnvironment env)
    {
        var dataDir = config["NURSERY_DATA_DIR"]?.Trim();
        if (!string.IsNullOrEmpty(dataDir))
        {
            UsesExternalDataRoot = true;
            UploadsDir = Path.Combine(dataDir, "uploads");
            BrandingDir = Path.Combine(dataDir, "branding");
            ReceiptsDir = Path.Combine(dataDir, "receipts");
        }
        else
        {
            UsesExternalDataRoot = false;
            var www = Path.Combine(env.ContentRootPath, "wwwroot");
            UploadsDir = Path.Combine(www, "uploads");
            BrandingDir = Path.Combine(www, "branding");
            ReceiptsDir = Path.Combine(www, "receipts");
        }
    }

    public string ResolvePublicUrlPath(string urlPath)
    {
        var relative = urlPath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        if (relative.StartsWith("uploads" + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            return Path.Combine(UploadsDir, relative["uploads".Length..].TrimStart(Path.DirectorySeparatorChar));
        if (relative.StartsWith("branding" + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            return Path.Combine(BrandingDir, relative["branding".Length..].TrimStart(Path.DirectorySeparatorChar));
        if (relative.StartsWith("receipts" + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            return Path.Combine(ReceiptsDir, relative["receipts".Length..].TrimStart(Path.DirectorySeparatorChar));
        return Path.Combine(UploadsDir, relative);
    }
}