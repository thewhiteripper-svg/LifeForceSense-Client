using System;
using System.Reflection;
using EFT;
using JsonType;
using Newtonsoft.Json;
using UnityEngine;

namespace LifeForceSense
{
    /// <summary>
    /// Colour handling built on RaiRai.ColorConverterAPI: accepts the same
    /// TaxonomyColor names and hex strings the API does. If ColorConverterAPI
    /// is not installed, plain #RRGGBB / #RRGGBBAA hex is still parsed so the
    /// mod keeps working without it.
    /// </summary>
    public static class Colors
    {
        private const string ConverterTypeName = "RaiRai.ColorConverter.CustomColorConverter, RaiRai.ColorConverterAPI";

        private static bool? _converterInstalled;

        private static MethodInfo _toColorMethod;

        public static Color Parse(string value)
        {
            var trimmed = (value ?? string.Empty).Trim();
            if (trimmed.Length == 0)
                return Color.white;

            if (ConverterInstalled())
            {
                try
                {
                    var type = Type.GetType(ConverterTypeName);
                    var converter = (JsonConverter)Activator.CreateInstance(type);
                    var taxonomy = (TaxonomyColor)converter.ReadJson(
                        new JsonTextReader(new System.IO.StringReader(JsonConvert.SerializeObject(trimmed))),
                        typeof(TaxonomyColor),
                        null,
                        JsonSerializer.CreateDefault()
                    );
                    return ToColor(taxonomy);
                }
                catch
                {
                    // fall through to manual hex parsing
                }
            }

            return ParseHex(trimmed);
        }

        private static bool ConverterInstalled()
        {
            if (!_converterInstalled.HasValue)
                _converterInstalled = Type.GetType(ConverterTypeName) != null;
            return _converterInstalled.Value;
        }

        private static Color ParseHex(string value)
        {
            var hex = value.StartsWith("#") ? value.Substring(1) : value;
            if (hex.Length == 3)
                hex = new string(new[] { hex[0], hex[0], hex[1], hex[1], hex[2], hex[2] });
            if (hex.Length != 6 && hex.Length != 8)
                return Color.white;
            try
            {
                var r = Convert.ToByte(hex.Substring(0, 2), 16);
                var g = Convert.ToByte(hex.Substring(2, 2), 16);
                var b = Convert.ToByte(hex.Substring(4, 2), 16);
                var a = hex.Length == 8 ? Convert.ToByte(hex.Substring(6, 2), 16) : (byte)255;
                return new Color32(r, g, b, a);
            }
            catch
            {
                return Color.white;
            }
        }

        // The game's static TaxonomyColor -> Color helper; ColorConverterAPI
        // patches this same method to understand custom hex-backed values.
        private static Color ToColor(TaxonomyColor taxonomy)
        {
            if (_toColorMethod == null)
            {
                foreach (var type in typeof(AbstractGame).Assembly.GetTypes())
                {
                    var m = type.GetMethod("ToColor", BindingFlags.Static | BindingFlags.Public);
                    if (m != null)
                    {
                        _toColorMethod = m;
                        break;
                    }
                }
            }

            if (_toColorMethod == null)
                return Color.white;
            return (Color)_toColorMethod.Invoke(null, new object[] { taxonomy });
        }
    }
}
