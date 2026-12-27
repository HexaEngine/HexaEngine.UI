namespace HexaEngine.UI.XamlGen
{
    using System;
    using System.Globalization;

    /// <summary>
    /// Converts "300ms", "1.5s" or "hh:mm:ss" to a TimeSpan or Duration expression.
    /// </summary>
    public class TimeConverter : IValueConverter
    {
        private readonly string factory;

        public TimeConverter(string factory)
        {
            this.factory = factory;
        }

        public bool TryConvert(string value, out string code)
        {
            if (!TryParseSeconds(value.Trim(), out double seconds) || seconds < 0)
            {
                throw new FormatException($"Invalid time value '{value}', use '300ms', '1.5s' or 'hh:mm:ss'.");
            }

            code = $"{factory}({seconds.ToString("R", CultureInfo.InvariantCulture)})";
            return true;
        }

        private static bool TryParseSeconds(string value, out double seconds)
        {
            CultureInfo culture = CultureInfo.InvariantCulture;
            if (value.EndsWith("ms", StringComparison.Ordinal))
            {
                bool parsed = double.TryParse(value[..^2], NumberStyles.Float, culture, out seconds);
                seconds /= 1000;
                return parsed;
            }

            if (value.EndsWith('s'))
            {
                return double.TryParse(value[..^1], NumberStyles.Float, culture, out seconds);
            }

            // A bare number would mean days to TimeSpan.Parse.
            if (value.Contains(':') && TimeSpan.TryParse(value, culture, out TimeSpan time))
            {
                seconds = time.TotalSeconds;
                return true;
            }

            seconds = 0;
            return false;
        }
    }
}
