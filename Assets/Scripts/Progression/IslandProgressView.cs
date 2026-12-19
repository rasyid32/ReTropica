using UnityEngine;
using UnityEngine.UI;

namespace ReTropica.Progression
{
    [DisallowMultipleComponent]
    public sealed class IslandProgressView : MonoBehaviour
    {
        [SerializeField] private IslandProgression progression;
        [SerializeField] private Text counter;
        [SerializeField] private Text objective;
        [SerializeField] private Image fill;

        private void OnEnable()
        {
            progression.Changed += Refresh;
            Refresh();
        }

        private void OnDisable() => progression.Changed -= Refresh;

        private void Refresh()
        {
            var total = progression.RequiredCount;
            counter.text = $"Pemulihan pulau · {progression.RestoredCount}/{total} lokasi";
            objective.text = progression.CurrentHint;
            var fraction = total > 0 ? (float)progression.RestoredCount / total : 0f;
            var bar = fill.rectTransform;
            bar.anchorMin = Vector2.zero;
            bar.anchorMax = new Vector2(fraction, 1f);
            bar.offsetMin = Vector2.zero;
            bar.offsetMax = Vector2.zero;
        }
    }
}
