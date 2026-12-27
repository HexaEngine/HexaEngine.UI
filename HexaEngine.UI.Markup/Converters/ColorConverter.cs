namespace HexaEngine.UI.XamlGen
{
    using System;

    /// <summary>
    /// Converts color hex codes, in the same formats as <see cref="BrushConverter"/>.
    /// </summary>
    public class ColorConverter : IValueConverter
    {
        public bool TryConvert(string value, out string code)
        {
            if (!BrushConverter.TryConvertColor(value, out code))
            {
                throw new FormatException($"Invalid color value '{value}'.");
            }

            return true;
        }
    }
}
