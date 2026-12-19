using UnityEngine;
using UnityEngine.UI;

namespace ReTropica.Presentation
{
    internal static class FieldJournalUI
    {
        public static readonly Color32 Ink = new(23, 41, 31, 255);
        public static readonly Color32 Forest = new(32, 56, 44, 255);
        public static readonly Color32 Cream = new(245, 235, 221, 255);
        public static readonly Color32 Paper = new(232, 217, 173, 255);
        public static readonly Color32 Moss = new(165, 184, 120, 255);
        public static readonly Color32 Mint = new(135, 203, 180, 255);
        public static readonly Color32 Amber = new(238, 184, 105, 255);
        public static readonly Color32 Clay = new(184, 92, 69, 255);
        public static readonly Color32 Scrim = new(23, 41, 31, 232);

        public static Font Body => FontFor("SourceSans3-Regular");
        public static Font Strong => FontFor("SourceSans3-Semibold");
        public static Font DisplayFont => FontFor("Alegreya");

        private static Font FontFor(string name) =>
            Resources.Load<Font>("FieldJournal/" + name) ?? Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        public static RectTransform Place(RectTransform element, RectTransform parent, Vector2 anchor,
            Vector2 pivot, Vector2 offset, Vector2 size)
        {
            element.SetParent(parent, false);
            element.anchorMin = element.anchorMax = anchor;
            element.pivot = pivot;
            element.anchoredPosition = offset;
            element.sizeDelta = size;
            return element;
        }

        public static void Stretch(RectTransform element, RectTransform parent)
        {
            element.SetParent(parent, false);
            element.anchorMin = Vector2.zero;
            element.anchorMax = Vector2.one;
            element.offsetMin = element.offsetMax = Vector2.zero;
        }

        public static Text Type(RectTransform parent, string words, int size, Color color, float x, float y,
            float w, float h, TextAnchor align = TextAnchor.MiddleLeft, Font font = null)
        {
            var text = new GameObject("Label", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            text.font = font != null ? font : Body;
            text.text = words;
            text.fontSize = size;
            text.color = color;
            text.alignment = align;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            Place(text.rectTransform, parent, Vector2.up, Vector2.up, new Vector2(x, -y), new Vector2(w, h));
            return text;
        }

        public static RectTransform Patch(RectTransform parent, string name, Color color,
            Vector2 anchor, Vector2 pivot, Vector2 offset, Vector2 size)
        {
            var image = new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return Place(image.rectTransform, parent, anchor, pivot, offset, size);
        }

        public static RawImage Texture(RectTransform parent, string name, string textureName, Color tint)
        {
            var image = new GameObject(name, typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
            image.texture = Resources.Load<Texture2D>("FieldJournal/" + textureName);
            image.color = tint;
            image.raycastTarget = false;
            Stretch(image.rectTransform, parent);
            return image;
        }

        public static RawImage Wash(RectTransform parent)
        {
            var ink = Texture(parent, "Ink wash", "InkWash", Ink);
            ink.rectTransform.offsetMin = new Vector2(-38, -22);
            ink.rectTransform.offsetMax = new Vector2(38, 22);
            ink.rectTransform.SetAsFirstSibling();
            return ink;
        }

        public static Button Choice(RectTransform parent, string name, string caption, float x, float y,
            float width, float height, UnityEngine.Events.UnityAction action = null)
        {
            var rect = Patch(parent, name, Color.clear, Vector2.up, Vector2.up, new Vector2(x, -y),
                new Vector2(width, height));
            var hit = rect.GetComponent<Image>();
            hit.raycastTarget = true;
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = hit;
            var label = Type(rect, caption, 28, Cream, 17, 0, width - 32, height, font: Strong);
            StyleChoice(button, label);
            if (action != null) button.onClick.AddListener(action);
            return button;
        }

        public static void StyleChoice(Button button, Text label)
        {
            button.transition = Selectable.Transition.None;
            if (button.targetGraphic != null) button.targetGraphic.color = Color.clear;
            label.font = Strong;
            label.fontStyle = FontStyle.Normal;
            label.raycastTarget = false;
            var highlight = Texture((RectTransform)button.transform, "Dry brush selection", "Bristle", Paper);
            highlight.rectTransform.offsetMin = new Vector2(0, 1);
            highlight.rectTransform.offsetMax = new Vector2(0, -1);
            highlight.rectTransform.SetAsFirstSibling();
            button.gameObject.AddComponent<MenuButtonMotion>().Bind(label, highlight);
        }

        public static void Vertical(params Selectable[] controls)
        {
            for (int i = 0; i < controls.Length; i++)
            {
                if (controls[i] == null) continue;
                var navigation = controls[i].navigation;
                navigation.mode = Navigation.Mode.Explicit;
                navigation.selectOnUp = i == 0 ? null : controls[i - 1];
                navigation.selectOnDown = i == controls.Length - 1 ? null : controls[i + 1];
                controls[i].navigation = navigation;
            }
        }

        public static void Key(RectTransform parent, string name, float x, float y, float width = 39)
        {
            var cap = Patch(parent, "Key " + name, Paper, Vector2.up, Vector2.up, new Vector2(x, -y),
                new Vector2(width, 30));
            Patch(cap, "Key baseline", Moss, Vector2.zero, Vector2.zero, Vector2.zero, new Vector2(width, 2));
            Type(cap, name, 19, Ink, 0, 0, width, 29, TextAnchor.MiddleCenter, Strong);
        }
    }
}
