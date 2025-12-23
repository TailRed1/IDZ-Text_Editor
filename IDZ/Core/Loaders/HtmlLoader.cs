using System.IO;
using System.Net;
using System.Text.RegularExpressions;
using IDZ.Core.FileFormats;

namespace IDZ.Core.Loaders;

public sealed class HtmlLoader : IFileLoader
{
    public string LoadText(string path)
    {
        string html = File.ReadAllText(path);

        html = Regex.Replace(html, @"<\s*br\s*/?\s*>", "\n", RegexOptions.IgnoreCase);
        html = Regex.Replace(html, @"</\s*p\s*>", "\n", RegexOptions.IgnoreCase);
        html = Regex.Replace(html, @"<\s*p(\s+[^>]*)?>", "", RegexOptions.IgnoreCase);

        html = Regex.Replace(html, @"<[^>]+>", "");
        html = WebUtility.HtmlDecode(html);

        html = Regex.Replace(html, @"\n{3,}", "\n\n");
        return html.Trim();
    }
}
