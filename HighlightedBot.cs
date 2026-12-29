using System.Collections.Generic;
using EFT;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using SPTushonka.Reflection.Il2Cpp;
using UnityEngine;
using UnityEngine.Rendering;

namespace LifeForceSense
{
    /// <summary>
    /// Applies a see-through silhouette to a bot by swapping every body/gear
    /// renderer's materials for an unlit, ignore-depth material in the bot's
    /// category colour. Originals are restored on removal.
    /// </summary>
    public class HighlightedBot
    {
        private static Material _template;

        private readonly Dictionary<Renderer, Il2CppReferenceArray<Material>> _originals = new Dictionary<Renderer, Il2CppReferenceArray<Material>>();
        private readonly List<Material> _overrides = new List<Material>();

        public static HighlightedBot Create(Player player, Color color)
        {
            if (_template == null)
            {
                var shader = Shader.Find("Hidden/Internal-Colored");
                if (shader == null)
                    return null;
                _template = new Material(shader)
                {
                    hideFlags = HideFlags.HideAndDontSave,
                };
            }

            var bot = new HighlightedBot();
            var renderers = new List<Renderer>();
            if (player.PlayerBody == null)
                return bot;
            foreach (var skin in player.PlayerBody.BodySkins.Values)
            {
                if (skin == null)
                    continue;
                renderers.AddRange(skin.GetRenderers());
            }
            var bodyRenderers = renderers.ToIl2CppList();
            player.PlayerBody.GetRenderersNonAlloc(bodyRenderers);
            renderers.AddRange(bodyRenderers);

            foreach (var renderer in renderers)
            {
                if (renderer == null || bot._originals.ContainsKey(renderer))
                    continue;

                bot._originals[renderer] = renderer.sharedMaterials;
                var replacement = new Material(_template)
                {
                    hideFlags = HideFlags.HideAndDontSave,
                };
                replacement.SetColor("_Color", color);
                replacement.SetInt("_ZTest", (int)CompareFunction.Always);
                replacement.SetInt("_Cull", (int)CullMode.Off);
                replacement.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
                replacement.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
                bot._overrides.Add(replacement);
                renderer.sharedMaterials = new[] { replacement };
            }
            return bot;
        }

        public void Remove()
        {
            foreach (var pair in _originals)
            {
                var renderer = pair.Key;
                if (renderer == null)
                    continue;
                renderer.sharedMaterials = pair.Value;
            }
            foreach (var material in _overrides)
            {
                if (material != null)
                    Object.Destroy(material);
            }
            _originals.Clear();
            _overrides.Clear();
        }
    }
}
