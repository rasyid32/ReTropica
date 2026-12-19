using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace ReTropica.Presentation
{
    public sealed class MainMenuView : MonoBehaviour
    {
        [SerializeField] private GameObject home;
        [SerializeField] private GameObject information;
        [SerializeField] private GameObject options;
        [SerializeField] private Text informationTitle;
        [SerializeField] private Text informationBody;
        [SerializeField] private Button play;
        [SerializeField] private Button how;
        [SerializeField] private Button settings;
        [SerializeField] private Button records;
        [SerializeField] private Button credits;
        [SerializeField] private Button quit;
        [SerializeField] private Button informationBack;
        [SerializeField] private Button optionsBack;
        [SerializeField] private Slider master;
        [SerializeField] private Slider music;
        [SerializeField] private Slider effects;
        [SerializeField] private Toggle fullscreen;
        [SerializeField] private CanvasGroup fade;
        [SerializeField] private GameObject loadingLabel;
        [SerializeField] private AudioSource soundtrack;
        [SerializeField] private AudioSource interfaceSource;
        [SerializeField] private AudioClip click;
        private Button homeSelection;
        private Button tutorial;
        private GameObject guide;
        private RectTransform recordSheet;
        private bool navigating;
        public bool IsNavigating => navigating;

        private void Start()
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
            GamePresentation.ApplyVolume();
            master.SetValueWithoutNotify(GamePresentation.Master);
            music.SetValueWithoutNotify(GamePresentation.Music);
            effects.SetValueWithoutNotify(GamePresentation.Effects);
            fullscreen.SetIsOnWithoutNotify(Screen.fullScreen);
            play.onClick.AddListener(Play);
            how.onClick.AddListener(ShowInstructions);
            settings.onClick.AddListener(ShowOptions);
            records.onClick.AddListener(ShowRecords);
            credits.onClick.AddListener(ShowCredits);
            quit.onClick.AddListener(Quit);
            foreach (var control in new[] {play, how, settings, records, credits, quit, informationBack, optionsBack})
                FieldJournalUI.StyleChoice(control, control.GetComponentInChildren<Text>(true));
#if UNITY_WEBGL && !UNITY_EDITOR
            quit.gameObject.SetActive(false);
            FieldJournalUI.Vertical(play, how, settings, records, credits);
#else
            FieldJournalUI.Vertical(play, how, settings, records, credits, quit);
#endif
            FieldJournalUI.Vertical(master, music, effects, fullscreen, optionsBack);
            BuildGuide();
            informationBack.onClick.AddListener(Back);
            optionsBack.onClick.AddListener(Back);
            master.onValueChanged.AddListener(GamePresentation.SetMaster);
            music.onValueChanged.AddListener(AdjustMusic);
            effects.onValueChanged.AddListener(GamePresentation.SetEffects);
            fullscreen.onValueChanged.AddListener(GamePresentation.SetFullscreen);
            AdjustMusic(GamePresentation.Music);
            if (soundtrack.clip != null) soundtrack.Play();
            Select(play);
            StartCoroutine(AnimateFade(0f, .42f, false));
        }

        private void Update()
        {
            if (!navigating && (information.activeSelf || options.activeSelf) &&
                Keyboard.current?.escapeKey.wasPressedThisFrame == true)
                Back();
        }

        private void Play()
        {
            if (navigating) return;
            Click();
            navigating = true;
            if (loadingLabel != null) loadingLabel.SetActive(true);
            StartCoroutine(StartIsland());
        }

        private IEnumerator StartIsland()
        {
            yield return AnimateFade(1f, .28f, true);
            PlayerPrefs.Save();
            GamePresentation.Load(GamePresentation.Island);
        }

        private void ShowInstructions()
        {
            Display(how, "Cara bermain", string.Empty);
            guide.SetActive(true);
            informationBody.gameObject.SetActive(false);
            tutorial.gameObject.SetActive(true);
            var navigation = informationBack.navigation;
            navigation.mode = Navigation.Mode.Explicit;
            navigation.selectOnRight = tutorial;
            informationBack.navigation = navigation;
            var next = tutorial.navigation;
            next.mode = Navigation.Mode.Explicit;
            next.selectOnLeft = informationBack;
            tutorial.navigation = next;
        }

        private void BuildGuide()
        {
            var parent = (RectTransform)information.transform;
            var sheet = new GameObject("Panduan pemindai", typeof(RectTransform)).GetComponent<RectTransform>();
            FieldJournalUI.Place(sheet, parent, Vector2.up, Vector2.up, new Vector2(77, -205), new Vector2(630, 550));
            guide = sheet.gameObject;
            var keys = new[] { "WASD", "E", "Enter", "M", "Esc" };
            var labels = new[]
            {
                "Jelajahi pulau. Tombol panah juga berfungsi.",
                "Dekati lokasi dan pindai dengan Pemindai AI.",
                "Pilih Mulai restorasi. Bisa juga dengan klik.",
                "Buka peta pulau dan lihat tanda risiko.",
                "Jeda permainan dan hitung mundur."
            };
            for (int i = 0; i < keys.Length; i++)
            {
                FieldJournalUI.Key(sheet, keys[i], 0, i * 53 + 7, 71);
                FieldJournalUI.Type(sheet, labels[i], 27, FieldJournalUI.Cream, 91, i * 53, 540, 44);
            }
            FieldJournalUI.Type(sheet, "Dua tim bekerja otomatis. Waktu kerja 10, 20, atau 30 detik dimulai saat warga tiba.",
                26, FieldJournalUI.Cream, 0, 277, 605, 72);
            FieldJournalUI.Type(sheet,
                "Kerusakan bisa kembali dan memburuk. Tanggapi peringatan sebelum waktunya habis. Satu bencana mengakhiri sesi. Jelajahi selama yang kamu bisa.",
                26, FieldJournalUI.Cream, 0, 358, 605, 111);
            tutorial = FieldJournalUI.Choice(parent, "Ulangi tutorial", "ULANGI TUTORIAL", 328, 710, 324, 55, () =>
            {
                Island.IslandTutorial.RequestReplay();
                Play();
            });
            tutorial.gameObject.SetActive(false);
            guide.SetActive(false);
        }

        private void ShowRecords()
        {
            var best = PersonalBest.Read();
            Display(records, "Rekor terbaik", best.Sessions == 0
                ? "Belum ada rekor. Selesaikan satu sesi untuk mencatat perjalanan pertamamu."
                : string.Empty);
            if (best.Sessions == 0) return;
            informationBody.gameObject.SetActive(false);
            var sheet = new GameObject("Catatan rekor", typeof(RectTransform)).GetComponent<RectTransform>();
            recordSheet = FieldJournalUI.Place(sheet, (RectTransform)information.transform, Vector2.up, Vector2.up,
                new Vector2(78, -211), new Vector2(596, 453));
            var level = new[] { "I · Santai", "II · Berkembang", "III · Menantang", "IV · Kritis" };
            var values = new[] { PersonalBest.Clock(best.Time), best.Restorations.ToString(),
                level[Mathf.Clamp(best.Difficulty - 1, 0, 3)], best.Sessions.ToString() };
            var captions = new[] { "Waktu bertahan terlama", "Restorasi terbanyak", "Tingkat tertinggi", "Sesi selesai" };
            for (int i = 0; i < values.Length; i++)
            {
                int y = i * 87;
                FieldJournalUI.Type(sheet, values[i], i == 2 ? 34 : 55, FieldJournalUI.Paper, 0, y, 301, 72,
                    font: FieldJournalUI.DisplayFont);
                FieldJournalUI.Type(sheet, captions[i], 25, FieldJournalUI.Cream, 309, y + 4, 280, 61);
                FieldJournalUI.Patch(sheet, "Rule", new Color32(214, 211, 154, 144), Vector2.up, Vector2.up,
                    new Vector2(0, -y - 77), new Vector2(533, 1));
            }
            FieldJournalUI.Type(sheet, "Rekor bisa berasal dari sesi yang berbeda.", 23, FieldJournalUI.Cream, 0, 366, 568, 49);
        }

        private void ShowCredits()
        {
            Display(credits, "Kredit",
                "ReTropica\nGame Jam IT RUSH 2026\n\n" +
                "Lingkungan, karakter, dan animasi berasal dari produksi ReTropica.\n\n" +
                "Dibuat dengan Unity dan Blender. Musik, ambience, dan efek suara dibuat khusus untuk proyek ini.");
        }

        private void Display(Button origin, string title, string text)
        {
            Click();
            homeSelection = origin;
            informationTitle.text = title;
            informationBody.text = text;
            informationBody.gameObject.SetActive(true);
            if (recordSheet != null)
            {
                recordSheet.gameObject.SetActive(false);
                Destroy(recordSheet.gameObject);
            }
            guide.SetActive(false);
            tutorial.gameObject.SetActive(false);
            home.SetActive(false);
            information.SetActive(true);
            Select(informationBack);
        }

        private void ShowOptions()
        {
            Click();
            homeSelection = settings;
            home.SetActive(false);
            fullscreen.SetIsOnWithoutNotify(Screen.fullScreen);
            options.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(master.gameObject);
        }

        private void Back()
        {
            Click();
            PlayerPrefs.Save();
            information.SetActive(false);
            options.SetActive(false);
            home.SetActive(true);
            Select(homeSelection != null ? homeSelection : play);
        }

        private void Quit()
        {
            if (!navigating) GamePresentation.Quit();
        }

        private void AdjustMusic(float volume)
        {
            GamePresentation.SetMusic(volume);
            soundtrack.volume = volume * .62f;
        }

        private void Click()
        {
            if (click != null) interfaceSource.PlayOneShot(click, GamePresentation.Effects * .5f);
        }

        private IEnumerator AnimateFade(float target, float seconds, bool block)
        {
            float initial = fade.alpha;
            fade.blocksRaycasts = block;
            float elapsed = 0f;
            while (elapsed < seconds)
            {
                elapsed += Time.unscaledDeltaTime;
                fade.alpha = Mathf.Lerp(initial, target, Mathf.SmoothStep(0, 1, elapsed / seconds));
                yield return null;
            }
            fade.alpha = target;
        }

        private static void Select(Button target) => EventSystem.current?.SetSelectedGameObject(target.gameObject);
    }
}
