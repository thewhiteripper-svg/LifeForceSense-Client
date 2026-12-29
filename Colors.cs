using System;
using JsonType;
using UnityEngine;

namespace LifeForceSense
{
    /// <summary>
    /// Colour handling: accepts the game's TaxonomyColor names (mapped through
    /// the game's own color table) and plain #RRGGBB / #RRGGBBAA hex strings.
    /// </summary>
    public static class Colors
    {
        public static Color Parse(string value)
        {
            var trimmed = (value ?? string.Empty).Trim();
            if (trimmed.Length == 0)
                return Color.white;

            if (TryParseHex(trimmed, out var hex))
                return hex;

            if (Enum.TryParse<TaxonomyColor>(trimmed, ignoreCase: true, out var taxonomy))
            {
                try
                {
                    return TaxonomyColorExtension.ToColor(taxonomy);
                }
                catch
                {
                    // fall through to white
                }
            }

            return Color.white;
        }

        // Returns false for anything that isn't a 3, 6 or 8 digit hex string
        // (e.g. a TaxonomyColor name).
        private static bool TryParseHex(string value, out Color color)
        {
            color = Color.white;
            var hex = value.StartsWith("#") ? value.Substring(1) : value;
            if (hex.Length == 3)
                hex = new string(new[] { hex[0], hex[0], hex[1], hex[1], hex[2], hex[2] });
            if (hex.Length != 6 && hex.Length != 8)
                return false;
            try
            {
                var r = Convert.ToByte(hex.Substring(0, 2), 16);
                var g = Convert.ToByte(hex.Substring(2, 2), 16);
                var b = Convert.ToByte(hex.Substring(4, 2), 16);
                var a = hex.Length == 8 ? Convert.ToByte(hex.Substring(6, 2), 16) : (byte)255;
                color = new Color(r / 255f, g / 255f, b / 255f, a / 255f);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
