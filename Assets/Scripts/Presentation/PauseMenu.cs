using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using ReTropica.Island;
using static ReTropica.Presentation.FieldJournalUI;

namespace ReTropica.Presentation
{
    [DefaultExecutionOrder(-30)]
    public sealed class PauseMenu : MonoBehaviour
    {
        [SerializeField] private CanvasGroup overlay;
        [SerializeField] private Button openButton;
        [SerializeField] private Button resume;
        [SerializeField] private Button restart;
        [SerializeField] private Button menu;
        [SerializeField] private Button quit;
        [SerializeField] private MonoBehaviour[] suspendedInput;
        [SerializeField] private AudioSource interfaceSource;
        [SerializeField] private AudioClip click;
        [SerializeField] private GameObject fieldReport;

        private bool[] previousInput;
        private GameObject previousSelection;
        private InputAction pause;
        private float previousScale;
        private bool leaving;
        private RectTransform card, settingsPage, confirmationPage;
        private Button settings, backSettings, cancelRestart;
        private Slider[] volumes;
        private Toggle full;
        public bool IsPaused { get; private set; }

        private void Awake()
        {
            previousInput = new bool[suspendedInput.Length];
            if (openButton != null) openButton.onClick.AddListener(Open);
            resume.onClick.AddListener(Resume);
            restart.onClick.AddListener(ConfirmRestart);
            menu.onClick.AddListener(ReturnToMenu);
            quit.onClick.AddListener(Quit);
            quit.gameObject.SetActive(false);
            BuildPages();
        }

        private void OnEnable()
        {
            pause = new InputAction("Pause", InputActionType.Button);
            pause.AddBinding("<Keyboard>/escape");
            pause.AddBinding("<Gamepad>/start");
            pause.Enable();
        }

        private void Update()
        {
            if (!leaving && pause.WasPressedThisFrame())
            {
                if (!IsPaused && fieldReport != null && fieldReport.activeInHierarchy &&
                    Keyboard.current?.escapeKey.wasPressedThisFrame == true) return;
                if (!IsPaused) Open();
                else if (settingsPage.gameObject.activeSelf) ShowHome(settings);
                else if (confirmationPage.gameObject.activeSelf) ShowHome(restart);
                else Resume();
            }
        }

        private void OnDisable()
        {
            pause?.Dispose();
            if (IsPaused) RestoreInput();
        }

        public void Open()
        {
            if (!isActiveAndEnabled || IsPaused || leaving) return;
            PlayClick();
            previousScale = Time.timeScale;
            previousSelection = EventSystem.current?.currentSelectedGameObject;
            Time.timeScale = 0f;
            IsPaused = true;
            for (int i = 0; i < suspendedInput.Length; i++)
            {
                previousInput[i] = suspendedInput[i].enabled;
                suspendedInput[i].enabled = false;
            }
            overlay.gameObject.SetActive(true);
            ShowHome(resume);
        }

        private void BuildPages()
        {
            card = (RectTransform)resume.transform.parent;
            foreach (var button in new[] { resume, restart, menu })
            {
                var caption = button.GetComponentInChildren<Text>(true);
                caption.text = button == restart ? "ULANGI PERMAINAN" : caption.text.ToUpperInvariant();
                StyleChoice(button, caption);
            }
            settings = Choice(card, "Pengaturan jeda", "PENGATURAN", 36, 265, 358, 53, ShowSettings);
            Vertical(resume, restart, settings, menu);

            settingsPage = Page("Pause settings");
            Type(settingsPage, "Pengaturan", 72, Cream, 0, 2, 570, 91, font: DisplayFont);
            volumes = new[]
            {
                Volume(settingsPage, "Volume utama", 111, GamePresentation.SetMaster),
                Volume(settingsPage, "Musik", 206, GamePresentation.SetMusic),
                Volume(settingsPage, "Efek suara", 301, GamePresentation.SetEffects)
            };
            var display = Patch(settingsPage, "Layar penuh", new Color32(0, 0, 0, 1), Vector2.up, Vector2.up,
                new Vector2(0, -409), new Vector2(440, 49));
            var hit = display.GetComponent<Image>();
            hit.raycastTarget = true;
            var indicator = Patch(display, "Fullscreen frame", Paper, Vector2.up, Vector2.up, new Vector2(0, -12), new Vector2(26, 26));
            full = display.gameObject.AddComponent<Toggle>();
            full.targetGraphic = indicator.GetComponent<Image>();
            full.graphic = Patch(indicator, "Marked", Forest, Vector2.up, Vector2.up,
                new Vector2(4, -4), new Vector2(18, 18)).GetComponent<Image>();
            full.onValueChanged.AddListener(GamePresentation.SetFullscreen);
            Type(display, "Layar penuh", 27, Cream, 41, 0, 390, 49);
            backSettings = Choice(settingsPage, "Kembali ke jeda", "KEMBALI", -10, 497, 195, 54, () => ShowHome(settings));
            Vertical(volumes[0], volumes[1], volumes[2], full, backSettings);

            confirmationPage = Page("Restart confirmation");
            Type(confirmationPage, "Mulai lagi?", 71, Cream, 0, 95, 625, 94, font: DisplayFont);
            Type(confirmationPage, "Perjalanan saat ini akan berakhir. Kamu akan kembali ke desa pada awal sesi baru.",
                29, Cream, 0, 204, 514, 91);
            cancelRestart = Choice(confirmationPage, "Batalkan mulai ulang", "LANJUTKAN SESI", -10, 327, 285, 52,
                () => ShowHome(restart));
            var confirm = Choice(confirmationPage, "Konfirmasi mulai ulang", "MULAI ULANG", -10, 390, 285, 52, Restart);
            Vertical(cancelRestart, confirm);
            settingsPage.gameObject.SetActive(false);
            confirmationPage.gameObject.SetActive(false);
        }

        private RectTransform Page(string name)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            return Place(rect, (RectTransform)overlay.transform, new Vector2(0, .5f), new Vector2(0, .5f),
                new Vector2(125, 0), new Vector2(580, 620));
        }

        private static Slider Volume(RectTransform page, string name, int y, UnityEngine.Events.UnityAction<float> change)
        {
            Type(page, name, 25, Cream, 0, y, 426, 31, font: Strong);
            var root = Patch(page, name, new Color32(0, 0, 0, 1), Vector2.up, Vector2.up,
                new Vector2(0, -y - 40), new Vector2(434, 33));
            root.GetComponent<Image>().raycastTarget = true;
            var track = Patch(root, "Track", Forest, new Vector2(0, .5f), new Vector2(0, .5f),
                new Vector2(10, 0), new Vector2(414, 4));
            var fill = Patch(track, "Fill", Moss, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);
            fill.anchorMax = Vector2.one;
            var handleArea = Patch(root, "Thumb track", Color.clear, Vector2.up, Vector2.up, new Vector2(10, 0), new Vector2(414, 33));
            var handle = Patch(handleArea, "Thumb", Paper, new Vector2(0, .5f), Vector2.one * .5f, Vector2.zero, new Vector2(15, 25));
            var slider = root.gameObject.AddComponent<Slider>();
            slider.fillRect = fill;
            slider.handleRect = handle;
            slider.targetGraphic = handle.GetComponent<Image>();
            var colors = slider.colors;
            colors.selectedColor = Amber;
            colors.highlightedColor = Amber;
            slider.colors = colors;
            slider.onValueChanged.AddListener(change);
            return slider;
        }

        private void ShowSettings()
        {
            card.gameObject.SetActive(false);
            settingsPage.gameObject.SetActive(true);
            volumes[0].SetValueWithoutNotify(GamePresentation.Master);
            volumes[1].SetValueWithoutNotify(GamePresentation.Music);
            volumes[2].SetValueWithoutNotify(GamePresentation.Effects);
            full.SetIsOnWithoutNotify(Screen.fullScreen);
            EventSystem.current?.SetSelectedGameObject(volumes[0].gameObject);
        }

        private void ConfirmRestart()
        {
            card.gameObject.SetActive(false);
            confirmationPage.gameObject.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(cancelRestart.gameObject);
        }

        private void ShowHome(Button selection)
        {
            settingsPage.gameObject.SetActive(false);
            confirmationPage.gameObject.SetActive(false);
            card.gameObject.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(selection.gameObject);
            PlayerPrefs.Save();
        }

        public void Resume()
        {
            if (!IsPaused || leaving) return;
            PlayClick();
            overlay.gameObject.SetActive(false);
            RestoreInput();
            EventSystem.current?.SetSelectedGameObject(previousSelection != null &&
                previousSelection.activeInHierarchy ? previousSelection : null);
        }

        public void Restart() => Leave(GamePresentation.Island);
        public void ReturnToMenu() => Leave(GamePresentation.Menu);

        public void LockForSessionEnd()
        {
            leaving = true;
            IsPaused = false;
            overlay.gameObject.SetActive(false);
            if (openButton != null) openButton.gameObject.SetActive(false);
            enabled = false;
        }

        public void Quit()
        {
            if (!IsPaused || leaving) return;
            leaving = true;
            GamePresentation.Quit();
        }

        private void Leave(string scene)
        {
            if (!IsPaused || leaving) return;
            leaving = true;
            PlayClick();
            IsPaused = false;
            var session = FindFirstObjectByType<IslandSession>();
            if (session != null) session.Leave(scene);
            else GamePresentation.Load(scene);
        }

        private void RestoreInput()
        {
            IsPaused = false;
            Time.timeScale = previousScale;
            for (int i = 0; i < suspendedInput.Length; i++)
                if (suspendedInput[i] != null) suspendedInput[i].enabled = previousInput[i];
        }

        private void PlayClick()
        {
            if (click != null) interfaceSource.PlayOneShot(click, GamePresentation.Effects * .5f);
        }
    }
}
