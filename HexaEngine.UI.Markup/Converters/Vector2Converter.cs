namespace HexaEngine.UI.XamlGen
{
    using System;
    using System.Globalization;

    /// <summary>
    /// Converts "x,y".
    /// </summary>
    public class Vector2Converter : IValueConverter
    {
        public bool TryConvert(string value, out string code)
        {
            CultureInfo culture = CultureInfo.InvariantCulture;
            string[] parts = value.Split(',', StringSplitOptions.TrimEntries);
            if (parts.Length != 2 || !float.TryParse(parts[0], NumberStyles.Float, culture, out float x) || !float.TryParse(parts[1], NumberStyles.Float, culture, out float y))
            {
                throw new FormatException($"Invalid vector value '{value}', use 'x,y'.");
            }

            code = $"new global::System.Numerics.Vector2({x.ToString("R", culture)}f, {y.ToString("R", culture)}f)";
            return true;
        }
    }
}
