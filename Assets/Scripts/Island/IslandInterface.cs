using ReTropica.Player;
using ReTropica.Presentation;
using ReTropica.Restoration;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static ReTropica.Presentation.FieldJournalUI;

namespace ReTropica.Island
{
    [RequireComponent(typeof(IslandSession))]
    public sealed class IslandInterface : MonoBehaviour
    {
        private static readonly string[] Levels = { "I · Santai", "II · Berkembang", "III · Menantang", "IV · Kritis" };
        private static readonly Vector2 TopMiddle = new(.5f, 1);
        private static readonly Vector2 LeftMiddle = new(0, .5f);

        [SerializeField] private PlayerMovement player;
        [SerializeField] private Texture2D islandMap;
        [SerializeField] private Vector2 mapCenter;
        [SerializeField, Min(1)] private float mapWidth = 100;

        private IslandLifecycle island;
        private IslandSession session;
        private IslandTutorial tutorial;
        private RectTransform canvas, hud, bar, warningPanel, map, mapDrawing, marker, mapLabels, legend;
        private Text health, clock, stats, crew, notice, warning, warningLocation, warningClock;
        private CanvasGroup failureFade, noticeFade;
        private Text[] riskMarkers;
        private float nextPaint, noticeUntil;
        private bool mapExpanded;

        private void Awake()
        {
            island = GetComponent<IslandLifecycle>();
            session = GetComponent<IslandSession>();
            var container = new GameObject("Survival HUD", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            container.transform.SetParent(transform, false);
            canvas = (RectTransform)container.transform;
            var host = container.GetComponent<Canvas>();
            host.renderMode = RenderMode.ScreenSpaceOverlay;
            host.sortingOrder = 180;
            var scaler = container.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = .5f;

            hud = Patch(canvas, "Island summary", Color.clear, Vector2.one, Vector2.one,
                new Vector2(-41, -26), new Vector2(340, 139));
            Wash(hud);
            Type(hud, "KESEHATAN PULAU", 17, Paper, 127, 12, 208, 24, font: Strong);
            health = Type(hud, string.Empty, 53, Cream, 2, 5, 116, 54, font: DisplayFont);
            clock = Type(hud, string.Empty, 20, Cream, 127, 37, 208, 25, font: Strong);
            var track = Patch(hud, "Health track", Forest, Vector2.up, Vector2.up,
                new Vector2(4, -68), new Vector2(327, 3));
            bar = Patch(track, "Health fill", Moss, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);
            bar.anchorMax = Vector2.one;
            stats = Type(hud, string.Empty, 20, Cream, 4, 76, 327, 24);
            crew = Type(hud, string.Empty, 19, Paper, 4, 102, 327, 24, font: Strong);

            var noticePanel = Patch(canvas, "Catatan pemulihan", Color.clear, TopMiddle, TopMiddle,
                new Vector2(0, -126), new Vector2(538, 46));
            Wash(noticePanel);
            noticeFade = noticePanel.gameObject.AddComponent<CanvasGroup>();
            noticeFade.alpha = 0;
            notice = Type(noticePanel, string.Empty, 23, Cream, 0, 1, 538, 44, TextAnchor.MiddleCenter);
            warningPanel = Patch(canvas, "Critical warning", Color.clear, TopMiddle, TopMiddle,
                new Vector2(0, -32), new Vector2(554, 76));
            Wash(warningPanel);
            Patch(warningPanel, "Amber rule", Clay, Vector2.up, Vector2.up, new Vector2(16, -6), new Vector2(2, 62));
            Type(warningPanel, "!", 37, Amber, 24, 10, 32, 53, TextAnchor.MiddleCenter, DisplayFont);
            warning = Type(warningPanel, string.Empty, 21, Amber, 58, 11, 342, 25, font: Strong);
            warningLocation = Type(warningPanel, string.Empty, 21, Cream, 58, 38, 342, 31);
            warningClock = Type(warningPanel, string.Empty, 43, Cream, 407, 10, 129, 61, TextAnchor.MiddleRight, DisplayFont);
            warningClock.horizontalOverflow = HorizontalWrapMode.Overflow;
            warningPanel.gameObject.SetActive(false);

            if (islandMap != null && player != null) BuildMap();
            tutorial = gameObject.AddComponent<IslandTutorial>();
            tutorial.Bind(canvas, session, player, island.Coordinator);
            island.Coordinator.WorkCompleted += ShowRecovery;
            session.FailureStarted += OnFailureStarted;
            session.FailurePresented += ShowFailure;
        }

        private void OnDestroy()
        {
            island.Coordinator.WorkCompleted -= ShowRecovery;
            session.FailureStarted -= OnFailureStarted;
            session.FailurePresented -= ShowFailure;
        }

        private void Update()
        {
            if (failureFade != null)
            {
                failureFade.alpha = Mathf.MoveTowards(failureFade.alpha, 1, Time.unscaledDeltaTime * 4);
                return;
            }
            if (map != null && session.IsPlaying && Keyboard.current?.mKey.wasPressedThisFrame == true)
            {
                mapExpanded = !mapExpanded;
                map.sizeDelta = new Vector2(mapExpanded ? 374 : 190, mapExpanded ? 428 : 225);
                mapDrawing.sizeDelta = Vector2.one * (mapExpanded ? 366 : 182);
                mapLabels.gameObject.SetActive(mapExpanded);
                legend.gameObject.SetActive(mapExpanded);
                if (tutorial != null) tutorial.MapChanged(mapExpanded);
            }
            if (marker != null)
            {
                PositionMarker(marker, player.transform.position);
                var facing = player.FacingDirection;
                marker.localEulerAngles = new Vector3(0, 0, -Mathf.Atan2(facing.x, facing.z) * Mathf.Rad2Deg);
            }
            noticeFade.alpha = Mathf.MoveTowards(noticeFade.alpha,
                session.IsPlaying && Time.unscaledTime < noticeUntil && !warningPanel.gameObject.activeSelf ? 1f : 0f,
                Time.unscaledDeltaTime * 5);
            if (Time.unscaledTime < nextPaint) return;
            nextPaint = Time.unscaledTime + .2f;
            bar.anchorMax = new Vector2(island.Health / 100f, 1);
            health.text = $"{island.Health}%";
            clock.text = $"{PersonalBest.Clock(session.ActiveSeconds)}  ·  {LevelName}";
            stats.text = $"{island.CompletedCount} pulih   /   {island.KnownDamageCount} terdeteksi";
            var coordinator = island.Coordinator;
            crew.text = coordinator.SecondCrew == null ? $"Tim · {CrewStatus(coordinator)}" :
                $"A  {CrewStatus(coordinator)}    ·    B  {CrewStatus(coordinator.SecondCrew)}";
            var critical = island.CriticalSite;
            warningPanel.gameObject.SetActive(critical != null && session.State is IslandSession.SessionState.Playing or IslandSession.SessionState.Paused);
            if (warningPanel.gameObject.activeSelf)
            {
                warning.text = critical.Risk.ToUpperInvariant();
                warningLocation.text = island.CriticalCount > 1 ? $"{critical.Area}  ·  +{island.CriticalCount - 1} risiko" : critical.Area;
                warningClock.text = PersonalBest.Clock(island.CriticalSeconds);
                warningClock.color = island.CriticalSeconds <= 10 ? Amber : Cream;
            }
            if (map != null) PaintRisks();
        }

        private static string CrewStatus(RestorationCoordinator crew) => crew.CurrentJob?.State switch
        {
            RestorationJobState.Working => "bekerja",
            RestorationJobState.Gathering => "bersiap",
            RestorationJobState.Requested or RestorationJobState.Traveling => "menuju lokasi",
            RestorationJobState.Returning or RestorationJobState.Completed or RestorationJobState.Failed => "kembali",
            _ => crew.Available ? "siap" : "sibuk"
        };

        private string LevelName => Levels[Mathf.Clamp(island.DifficultyLevel - 1, 0, Levels.Length - 1)];

        private void ShowRecovery(RestorationCompletion work)
        {
            var where = work.Request.Diagnosis.TargetName;
            var site = work.Request.Target.GetComponent<IslandDamageSite>();
            notice.text = site == null ? $"{where} pulih." : site.Environment switch
            {
                IslandDamageSite.Habitat.Drainage => $"{where} kembali mengalir.",
                IslandDamageSite.Habitat.ForestLitter => $"{where} bersih dari sampah.",
                IslandDamageSite.Habitat.Mangrove => $"{where} pulih. Alur pasang kembali terbuka.",
                _ => $"{where} pulih."
            };
            noticeUntil = Time.unscaledTime + 3.3f;
        }

        private void BuildMap()
        {
            map = Patch(canvas, "Island map", Ink, Vector2.one, Vector2.one,
                new Vector2(-40, -173), new Vector2(190, 225));
            Key(map, "M", 7, 6, 29);
            Type(map, "Peta pulau", 23, Cream, 44, 4, 108, 31, font: DisplayFont);
            var compass = Type(map, "↑ U", 18, Paper, 0, 0, 42, 36, TextAnchor.MiddleCenter, Strong);
            Place(compass.rectTransform, map, Vector2.one, Vector2.one, new Vector2(-5, -4), new Vector2(42, 36));
            mapDrawing = Patch(map, "Peta dan koordinat", Forest, Vector2.up, Vector2.up,
                new Vector2(4, -39), new Vector2(182, 182));
            var image = Texture(mapDrawing, "Static island overview", "Peta", new Color32(228, 231, 208, 255));
            image.texture = islandMap;
            mapLabels = Patch(mapDrawing, "Map regions", Color.clear, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);
            mapLabels.anchorMax = Vector2.one;
            var regions = new (string name, float x, float z)[]
            {
                ("Desa", -14, -17), ("Hutan", -16, 27), ("Perbukitan", 12, 19),
                ("Bakau", 32, 4), ("Pesisir", 21, -19)
            };
            foreach (var region in regions)
            {
                var tag = Type(mapLabels, region.name, 19, Cream, 0, 0, 104, 23, TextAnchor.MiddleCenter, Strong);
                tag.gameObject.AddComponent<Shadow>().effectColor = Ink;
                PositionMarker(tag.rectTransform, new Vector3(region.x, 0, region.z));
            }
            mapLabels.gameObject.SetActive(false);
            legend = Type(map, "▲ Kamu     ● Risiko     ! Kritis", 18, Cream, 4, 405, 366, 22,
                TextAnchor.MiddleCenter, Strong).rectTransform;
            legend.gameObject.SetActive(false);
            riskMarkers = new Text[5];
            for (int i = 0; i < riskMarkers.Length; i++)
            {
                var mark = Type(mapDrawing, string.Empty, 25, Cream, 0, 0, 25, 25, TextAnchor.MiddleCenter, Strong);
                mark.gameObject.AddComponent<Shadow>().effectColor = Ink;
                mark.gameObject.SetActive(false);
                riskMarkers[i] = mark;
            }
            var pin = new GameObject("Player position and facing", typeof(RectTransform), typeof(IslandMapPin)).GetComponent<IslandMapPin>();
            pin.color = Mint;
            pin.raycastTarget = false;
            marker = Place(pin.rectTransform, mapDrawing, Vector2.one * .5f, Vector2.one * .5f, Vector2.zero, new Vector2(18, 23));
        }

        private void PaintRisks()
        {
            var priority = island.CriticalSite;
            int count = 0;
            if (priority != null) PaintRisk(priority, riskMarkers[count++], true);
            foreach (var site in island.Sites)
            {
                if (count == riskMarkers.Length) break;
                if (site == priority || site.IsHealthy || !island.IsAccessible(site) || island.IsAssigned(site) ||
                    (!island.IsKnown(site) && site.Condition.CurrentSeverity < Diagnosis.DamageSeverity.Medium)) continue;
                PaintRisk(site, riskMarkers[count++], island.SecondsToFailure(site) <= 30);
            }
            for (int i = count; i < riskMarkers.Length; i++) riskMarkers[i].gameObject.SetActive(false);
        }

        private void PaintRisk(IslandDamageSite site, Text risk, bool critical)
        {
            var position = site.Target.Anchor.position;
            if (!island.IsKnown(site))
                position = new Vector3(Mathf.Round(position.x / 7) * 7, position.y, Mathf.Round(position.z / 7) * 7);
            risk.text = critical ? "!" : "●";
            risk.color = critical ? Amber : Cream;
            risk.fontSize = critical ? 30 : 19;
            PositionMarker(risk.rectTransform, position);
            if (critical)
            {
                var gap = Vector2.Scale(risk.rectTransform.anchorMin - marker.anchorMin, mapDrawing.rect.size);
                if (Mathf.Abs(gap.x) < 22 && Mathf.Abs(gap.y) < 20)
                {
                    var side = gap.x < 0 ? -1 : 1;
                    if (risk.rectTransform.anchorMin.x < .12f) side = 1;
                    else if (risk.rectTransform.anchorMin.x > .88f) side = -1;
                    risk.rectTransform.anchoredPosition = new Vector2(side * 22 - gap.x, 0);
                }
            }
            if (!risk.gameObject.activeSelf) risk.gameObject.SetActive(true);
        }

        private void PositionMarker(RectTransform element, Vector3 position)
        {
            var uv = new Vector2((position.x - mapCenter.x) / mapWidth + .5f,
                (position.z - mapCenter.y) / mapWidth + .5f);
            element.anchorMin = element.anchorMax = new Vector2(Mathf.Clamp(uv.x, .045f, .955f), Mathf.Clamp(uv.y, .045f, .955f));
            element.pivot = Vector2.one * .5f;
            element.anchoredPosition = Vector2.zero;
        }

        private void OnFailureStarted()
        {
            warningPanel.gameObject.SetActive(false);
            hud.gameObject.SetActive(false);
            if (map != null) map.gameObject.SetActive(false);
            noticeFade.alpha = 0f;
            var scannerHUD = FindFirstObjectByType<ReTropica.Scanning.ScanFeedback>();
            if (scannerHUD != null) scannerHUD.gameObject.SetActive(false);
            var reports = FindFirstObjectByType<ReTropica.ScanUI.ScanResultView>();
            if (reports != null && reports.TryGetComponent<Canvas>(out var reportsCanvas))
                reportsCanvas.enabled = false;
        }

        private void ShowFailure()
        {
            var failure = Patch(canvas, "Game over overlay", new Color32(18, 31, 25, 70),
                Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);
            failure.anchorMax = Vector2.one;
            failure.GetComponent<Image>().raycastTarget = true;
            failureFade = failure.gameObject.AddComponent<CanvasGroup>();
            failureFade.alpha = 0;
            Texture(failure, "Evening shade", "EdgeShade", Ink);
            var content = new GameObject("Session results", typeof(RectTransform)).GetComponent<RectTransform>();
            Place(content, failure, LeftMiddle, LeftMiddle, new Vector2(110, 0), new Vector2(870, 670));
            Type(content, "AKHIR PERJALANAN", 23, Amber, 0, 8, 590, 38, font: Strong);
            Type(content, "Pulau Membutuhkanmu", 76, Cream, 0, 49, 837, 104, font: DisplayFont);
            Patch(content, "Ink rule", Amber, Vector2.up, Vector2.up, new Vector2(2, -162), new Vector2(115, 2));
            var (kind, cause) = session.FailureSite.Failure;
            Type(content, kind, 33, Paper, 0, 189, 790, 45, font: DisplayFont);
            Type(content, session.FailureSite.Target.DisplayName, 24, Cream, 0, 235, 668, 35, font: Strong);
            Type(content, cause, 26, Cream, 0, 282, 623, 70);
            Type(content, PersonalBest.Clock(session.ActiveSeconds), 56, Cream, 0, 371, 210, 68, font: DisplayFont);
            Type(content, "Waktu bertahan", 20, Paper, 3, 437, 197, 29);
            Type(content, $"{island.CompletedCount}", 56, Cream, 223, 371, 172, 68, font: DisplayFont);
            Type(content, "Lokasi pulih", 20, Paper, 225, 437, 162, 29);
            Type(content, $"{island.Health}%", 56, Cream, 413, 371, 162, 68, font: DisplayFont);
            Type(content, "Kesehatan akhir", 20, Paper, 415, 437, 167, 29);
            Type(content, LevelName, 26, Paper, 585, 390, 280, 48, font: Strong);
            if (session.NewRecords != NewRecord.None)
                Type(content, "REKOR BARU", 22, Amber, 0, 478, 600, 34, font: Strong);
            var retry = Choice(content, "Coba Lagi", "COBA LAGI", -12, 539, 235, 58, session.Retry);
            var back = Choice(content, "Kembali ke Menu", "KEMBALI KE MENU", 233, 539, 308, 58, session.ReturnToMenu);
            var navigation = retry.navigation;
            navigation.mode = Navigation.Mode.Explicit;
            navigation.selectOnRight = back;
            retry.navigation = navigation;
            navigation = back.navigation;
            navigation.mode = Navigation.Mode.Explicit;
            navigation.selectOnLeft = retry;
            back.navigation = navigation;
            EventSystem.current?.SetSelectedGameObject(retry.gameObject);
        }
    }
}
