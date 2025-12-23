using System;
using System.Linq;
using System.IO;
using IDZ.Core.FileFormats;

namespace IDZ.Core.Savers;

public sealed class HtmlSaver : IFileSaver
{
    public void SaveText(string path, string text)
    {
        text ??= "";

        var paragraphs = text.Split(
            new[] { "\r\n", "\n" },
            StringSplitOptions.RemoveEmptyEntries
        );

        string body = string.Join("\n",
            paragraphs.Select(p => $"      <p>\n         {p}\n      </p>"));

        string html =
$@"<!DOCTYPE html>
<html lang=""ru"">
   <head>
      <meta charset=""UTF-8"">
      <title>HTML Document</title>
   </head>
   <body>
{body}
   </body>
</html>";

        File.WriteAllText(path, html);
    }
}
