using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ReTropica.Presentation
{
    internal sealed class MenuButtonMotion : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
        IPointerDownHandler, IPointerUpHandler
    {
        private bool pressed;
        private Text label;
        private RawImage highlight;

        public void OnPointerEnter(PointerEventData _)
        {
            if (GetComponent<Selectable>().IsInteractable())
                EventSystem.current?.SetSelectedGameObject(gameObject);
        }
        public void OnPointerExit(PointerEventData _) => pressed = false;
        public void OnPointerDown(PointerEventData _) => pressed = true;
        public void OnPointerUp(PointerEventData _) => pressed = false;

        public void Bind(Text caption, RawImage brush)
        {
            label = caption;
            highlight = brush;
            Paint(0);
        }

        private void Update()
        {
            var focused = EventSystem.current?.currentSelectedGameObject == gameObject;
            if (highlight == null) return;
            Paint(focused ? (pressed ? .84f : 1f) : 0f);
        }

        private void OnDisable()
        {
            pressed = false;
            if (highlight != null) Paint(0);
        }

        private void Paint(float weight)
        {
            var paper = (Color)FieldJournalUI.Paper;
            paper.a = weight;
            highlight.color = paper;
            label.color = Color.Lerp(FieldJournalUI.Cream, FieldJournalUI.Ink, weight);
        }
    }
}
