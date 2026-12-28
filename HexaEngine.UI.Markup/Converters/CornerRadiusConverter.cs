namespace HexaEngine.UI.XamlGen
{
    using System.Globalization;

    /// <summary>
    /// Converts "radius" or "topLeft,topRight,bottomRight,bottomLeft" to C# CornerRadius code.
    /// </summary>
    public class CornerRadiusConverter : IValueConverter
    {
        public bool TryConvert(string value, out string code)
        {
            code = null;
            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            string[] parts = value.Split(',');
            if (parts.Length != 1 && parts.Length != 4)
            {
                return false;
            }

            string[] radii = new string[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                if (!float.TryParse(parts[i], NumberStyles.Float, CultureInfo.InvariantCulture, out float radius))
                {
                    return false;
                }

                radii[i] = radius.ToString(CultureInfo.InvariantCulture) + "f";
            }

            if (radii.Length == 1)
            {
                code = $"new global::HexaEngine.UI.CornerRadius({radii[0]})";
            }
            else
            {
                code = $"new global::HexaEngine.UI.CornerRadius(topLeft: {radii[0]}, topRight: {radii[1]}, bottomRight: {radii[2]}, bottomLeft: {radii[3]})";
            }

            return true;
        }
    }
}
