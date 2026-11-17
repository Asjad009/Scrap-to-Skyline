using UnityEngine;
using UnityEngine.UI;

namespace Games.ScrapToSkyline.Gameplay
{
    /// <summary>Rounded UI pieces and resource/upgrade icons shared by runtime-built HUD panels (built by FxUiBuilder).</summary>
    public sealed class UiSkin : ScriptableObject
    {
        public Sprite panel, button;
        public Sprite coin, wood, metal, glass, speed, capacity, collect;

        private static UiSkin _default;
        public static UiSkin Default => _default != null ? _default : (_default = Resources.Load<UiSkin>("UiSkin"));

        /// <summary>Gives a flat runtime Image the rounded, bevelled skin (colour stays as authored).</summary>
        public static void Round(Image image, bool button = false)
        {
            var skin = Default;
            if (skin == null || image == null) return;
            var sprite = button ? skin.button : skin.panel;
            if (sprite == null) return;
            image.sprite = sprite; image.type = Image.Type.Sliced; image.pixelsPerUnitMultiplier = 1.4f;
        }

        public static Image Icon(Transform parent, Sprite sprite, string name = "Icon")
        {
            if (parent == null || sprite == null) return null;
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.sprite = sprite; image.preserveAspect = true; image.raycastTarget = false;
            return image;
        }
    }
}
