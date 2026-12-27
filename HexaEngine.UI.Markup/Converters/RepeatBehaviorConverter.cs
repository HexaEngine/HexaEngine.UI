namespace HexaEngine.UI.XamlGen
{
    using System;
    using System.Globalization;

    /// <summary>
    /// Converts "Forever" or an iteration count such as "3x".
    /// </summary>
    public class RepeatBehaviorConverter : IValueConverter
    {
        public bool TryConvert(string value, out string code)
        {
            const string type = "global::HexaEngine.UI.Animation.RepeatBehavior";
            string text = value.Trim();
            if (text == "Forever")
            {
                code = $"{type}.Forever";
                return true;
            }

            CultureInfo culture = CultureInfo.InvariantCulture;
            if (!text.EndsWith('x') || !double.TryParse(text[..^1], NumberStyles.Float, culture, out double count) || !(count > 0) || !double.IsFinite(count))
            {
                throw new FormatException($"Invalid repeat behavior '{value}', use 'Forever' or a count such as '3x'.");
            }

            code = $"new {type}({count.ToString("R", culture)})";
            return true;
        }
    }
}
