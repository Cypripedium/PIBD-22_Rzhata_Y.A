using PdfSharp.Fonts;

namespace ProjectAutoschool.Reports
{
    internal class CustomFontResolver : IFontResolver
    {
        private readonly Dictionary<string, string> _fontAliases = new(StringComparer.OrdinalIgnoreCase)
        {
            { "Courier New", "cour.ttf" },
            { "Arial", "arial.ttf" },
            { "Times New Roman", "times.ttf" },
            { "Tahoma", "tahoma.ttf" },
            { "Calibri", "calibri.ttf" },
            { "Verdana", "verdana.ttf" }
        };

        public byte[]? GetFont(string faceName)
        {
            var fontFileName = _fontAliases.TryGetValue(faceName, out var fileName)
                ? fileName
                : faceName + ".ttf";

            var fontPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Fonts),
                fontFileName);

            if (File.Exists(fontPath))
            {
                return File.ReadAllBytes(fontPath);
            }

            return null;
        }

        public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
        {
            return new FontResolverInfo(familyName);
        }
    }
}