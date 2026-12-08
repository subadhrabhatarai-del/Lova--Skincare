using System.IO;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Hosting;

public static class ProductPresentation
{
    static readonly Regex SafeProductImage = new Regex(
        @"^Images/products/[A-Za-z0-9_-]+\.(?:jpg|jpeg|png|webp)$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);

    public static string ImageUrl(object value)
    {
        string relative = value == null ? "" : value.ToString().Replace('\\', '/');
        if (!SafeProductImage.IsMatch(relative)) relative = "Images/products/n01.jpg";
        string virtualPath = "~/" + relative;
        string physicalPath = HostingEnvironment.MapPath(virtualPath);
        if (physicalPath == null || !File.Exists(physicalPath)) virtualPath = "~/Images/products/n01.jpg";
        return VirtualPathUtility.ToAbsolute(virtualPath);
    }
}
