namespace HexaEngine.UI.XamlGen
{
    using System;

    /// <summary>
    /// Converts brush values (color hex codes) to C# SolidColorBrush code.
    /// Matches the behavior of BrushParser in HexaEngine.UI.Markup.Parser.
    /// </summary>
    public class BrushConverter : IValueConverter
    {
        public bool TryConvert(string value, out string code)
        {
            if (!TryConvertColor(value, out string color))
            {
                code = null;
                return false;
            }

            code = $"new SolidColorBrush({color})";
            return true;
        }

        internal static bool TryConvertColor(string value, out string code)
        {
            if (string.IsNullOrEmpty(value) || !value.StartsWith("#"))
            {
                code = null;
                return false;
            }

            string hex = value.Substring(1);

            // XAML puts alpha first, the Color constructor takes RRGGBBAA.
            if (hex.Length == 8) // AARRGGBB
            {
                code = $"new Color(0x{hex[2..]}{hex[..2]})";
                return true;
            }
            else if (hex.Length == 6) // RRGGBB
            {
                code = $"new Color(0x{hex}FF)";
                return true;
            }
            else if (hex.Length == 3) // RGB shorthand -> RRGGBB
            {
                char r = hex[0], g = hex[1], b = hex[2];
                code = $"new Color(0x{r}{r}{g}{g}{b}{b}FF)";
                return true;
            }

            code = null;
            return false;
        }
    }
}
