using UnityEngine;

namespace ReTropica.Scanning
{
    internal sealed class NearbyScanIndicators
    {
        private const float DiscoveryRadius = 7.3f;
        private const float RefreshSeconds = .12f;
        private static readonly Color32 Mint = new(119, 236, 222, 255);
        private static readonly Color32 Muted = new(126, 218, 211, 150);

        private readonly ScanController scanner;
        private readonly Camera camera;
        private readonly RectTransform canvas;
        private readonly ScanReticle[] markers = new ScanReticle[3];
        private readonly ScanTarget[] targets = new ScanTarget[3];
        private readonly float[] distances = new float[3];
        private readonly ScanObstruction obstruction = new();
        private ScanTarget lastFocus;
        private bool validFocus;
        private float refreshAt;

        public NearbyScanIndicators(ScanController scanner, Camera camera, RectTransform canvas, ScanReticle template)
        {
            this.scanner = scanner;
            this.camera = camera;
            this.canvas = canvas;
            markers[0] = template;
            for (int index = 1; index < markers.Length; index++)
            {
                markers[index] = Object.Instantiate(template, template.transform.parent);
                markers[index].name = $"Nearby scan brackets {index}";
            }
            foreach (var item in markers)
            {
                item.UseBracketsOnly();
                item.raycastTarget = false;
            }
            Hide();
        }

        public void Hide()
        {
            foreach (var item in markers) item.gameObject.SetActive(false);
            refreshAt = 0f;
        }

        public void Draw(ScanTarget focus, bool visible, bool pulsing)
        {
            if (!visible)
            {
                Hide();
                return;
            }

            if (focus != lastFocus || Time.unscaledTime >= refreshAt) Refresh(focus);
            for (int index = 0; index < markers.Length; index++)
            {
                var target = targets[index];
                var marker = markers[index];
                if (target == null || !target.isActiveAndEnabled || !Project(target, out var spot))
                {
                    marker.gameObject.SetActive(false);
                    continue;
                }
                bool active = index == 0 && validFocus;
                marker.rectTransform.anchoredPosition = spot;
                marker.color = active ? Mint : Muted;
                marker.rectTransform.localScale = Vector3.one * (active ? (pulsing ? 1.13f : 1f) : .82f);
                marker.gameObject.SetActive(true);
            }
        }

        private void Refresh(ScanTarget focus)
        {
            lastFocus = focus;
            refreshAt = Time.unscaledTime + RefreshSeconds;
            validFocus = focus != null && scanner.EvaluateTarget(focus).Status == ScanStatus.Scanned;
            for (int index = 0; index < targets.Length; index++)
            {
                targets[index] = null;
                distances[index] = float.PositiveInfinity;
            }
            if (Visible(focus, out _)) targets[0] = focus;

            foreach (var item in ScanTarget.LiveTargets)
            {
                var candidate = item;
                if (candidate == focus || !Visible(candidate, out float distance)) continue;
                for (int slot = 1; slot < targets.Length; slot++)
                {
                    if (distance >= distances[slot]) continue;
                    (targets[slot], candidate) = (candidate, targets[slot]);
                    (distances[slot], distance) = (distance, distances[slot]);
                    if (candidate == null) break;
                }
            }
        }

        private bool Visible(ScanTarget target, out float distance)
        {
            distance = float.PositiveInfinity;
            if (target == null || !target.isActiveAndEnabled || target.Anchor == null) return false;
            var anchor = target.Anchor.position;
            var origin = scanner.Origin;
            distance = (anchor - origin).sqrMagnitude;
            if (distance > DiscoveryRadius * DiscoveryRadius || !Project(target, out _)) return false;

            int mask = scanner.ObstructionMask;
            if (obstruction.TryGetBlocker(origin, anchor, mask, scanner.transform, target, out _)) return false;
            return !obstruction.TryGetBlocker(camera.transform.position, target.IndicatorPosition,
                mask, scanner.transform, target, out _);
        }

        private bool Project(ScanTarget target, out Vector2 local)
        {
            var viewport = camera.WorldToViewportPoint(target.IndicatorPosition);
            local = default;
            if (viewport.z <= 0f || viewport.x is < .038f or > .962f || viewport.y is < .06f or > .94f) return false;
            var pixel = camera.pixelRect;
            return RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas,
                new Vector2(pixel.x + viewport.x * pixel.width, pixel.y + viewport.y * pixel.height), null, out local);
        }
    }
}
