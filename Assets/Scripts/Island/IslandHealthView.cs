using UnityEngine;
using UnityEngine.UI;

namespace ReTropica.Island
{
    [DisallowMultipleComponent]
    public sealed class IslandHealthView : MonoBehaviour
    {
        [SerializeField] private IslandLifecycle lifecycle;
        [SerializeField] private Text summary;
        [SerializeField] private Text detail;
        [SerializeField] private Image fill;

        private void OnEnable() => lifecycle.Changed += Refresh;
        private void OnDisable() => lifecycle.Changed -= Refresh;

        private void Refresh()
        {
            summary.text = $"Kesehatan pulau {lifecycle.Health}%   ·   Dipulihkan {lifecycle.CompletedCount}";
            detail.text = $"Terpindai {lifecycle.KnownDamageCount} bermasalah   ·   Bencana {lifecycle.DisasterCount}\n" +
                          $"{lifecycle.TeamStatus}\n{lifecycle.Notice}";
            fill.rectTransform.anchorMax = new Vector2(lifecycle.Health / 100f, 1f);
        }
    }
}
