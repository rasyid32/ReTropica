using ReTropica.Diagnosis;
using ReTropica.Player;
using ReTropica.Presentation;
using ReTropica.Restoration;
using ReTropica.Scanning;
using UnityEngine;
using UnityEngine.UI;

namespace ReTropica.Island
{
    internal sealed class IslandTutorial : MonoBehaviour
    {
        private enum Step { Walk, Nursery, Bridge, Confirm, Crew, Work, Map, Recurrence, Warning }
        private const string Seen = "ReTropica.Tutorial.Seen";
        private static bool replayRequested;

        private IslandSession session;
        private RestorationCoordinator crews;
        private ScanController scanner;
        private PlayerMoveInput movement;
        private RectTransform note;
        private Text heading, instruction, key;
        private CanvasGroup visibility;
        private Button next;
        private Step step;
        private Vector3 lastPosition;
        private float distance;
        private bool bound, mapIsOpen, closing;

        public static void RequestReplay() => replayRequested = true;

        public void Bind(RectTransform canvas, IslandSession islandSession, PlayerMovement player, RestorationCoordinator coordinator)
        {
            if (player == null) return;
            scanner = player.GetComponent<ScanController>();
            if (PlayerPrefs.GetInt(Seen) != 0 && !replayRequested)
            {
                MarkPromptLearned();
                return;
            }
            replayRequested = false;
            session = islandSession;
            movement = player.GetComponent<PlayerMoveInput>();
            crews = coordinator;
            lastPosition = player.transform.position;
            note = FieldJournalUI.Patch(canvas, "Catatan tutorial", Color.clear, Vector2.zero, Vector2.zero,
                new Vector2(47, 53), new Vector2(488, 121));
            visibility = note.gameObject.AddComponent<CanvasGroup>();
            var ink = FieldJournalUI.Wash(note).rectTransform;
            ink.offsetMin = new Vector2(-26, -12);
            ink.offsetMax = new Vector2(15, 12);
            heading = FieldJournalUI.Type(note, string.Empty, 34, FieldJournalUI.Paper, 0, 2, 486, 42, font: FieldJournalUI.DisplayFont);
            instruction = FieldJournalUI.Type(note, string.Empty, 22, FieldJournalUI.Cream, 0, 45, 485, 47);
            var cap = FieldJournalUI.Patch(note, "Tombol tutorial", FieldJournalUI.Paper, Vector2.up, Vector2.up,
                new Vector2(0, -92), new Vector2(74, 27));
            key = FieldJournalUI.Type(cap, string.Empty, 17, FieldJournalUI.Ink, 0, 0, 74, 27,
                TextAnchor.MiddleCenter, FieldJournalUI.Strong);
            next = FieldJournalUI.Choice(note, "Lanjutkan catatan", "MENGERTI", -9, 88, 147, 31, Acknowledge);
            next.GetComponentInChildren<Text>().fontSize = 18;
            var skip = FieldJournalUI.Choice(note, "Lewati tutorial", "LEWATI", 379, 88, 106, 31, Finish);
            skip.GetComponentInChildren<Text>().fontSize = 18;
            scanner.Completed += Read;
            crews.AnyJobChanged += Assigned;
            crews.WorkCompleted += Restored;
            bound = true;
            Present();
        }

        private void OnDestroy()
        {
            if (!bound || closing) return;
            scanner.Completed -= Read;
            crews.AnyJobChanged -= Assigned;
            crews.WorkCompleted -= Restored;
        }

        private void Update()
        {
            if (!bound) return;
            if (!session.IsPlaying)
            {
                note.gameObject.SetActive(false);
                return;
            }
            if (!note.gameObject.activeSelf) note.gameObject.SetActive(true);
            visibility.alpha = Mathf.MoveTowards(visibility.alpha, 1f, Time.unscaledDeltaTime * 7f);
            if (step != Step.Walk) return;
            var current = movement.transform.position;
            var delta = current - lastPosition;
            lastPosition = current;
            delta.y = 0;
            if (movement.Direction.sqrMagnitude <= .01f || delta.sqrMagnitude > .35f) return;
            distance += delta.magnitude;
            if (distance >= 1.25f) Advance(Step.Nursery);
        }

        public void MapChanged(bool open)
        {
            mapIsOpen = open;
            if (bound && open && step == Step.Map) Advance(Step.Recurrence);
        }

        private void Read(ScanResult scan)
        {
            if (scan.Status != ScanStatus.Scanned || scan.Target == null) return;
            if (step <= Step.Nursery && scan.Target.Identifier == "seedbed-01")
            {
                Advance(Step.Bridge);
            }
            else if (step <= Step.Bridge && scan.Target.Identifier == "bridge-03" &&
                     EnvironmentalDiagnosis.Evaluate(scan) is { IsRestorationEligible: true })
            {
                Advance(Step.Confirm);
            }
        }

        private void Assigned(RestorationJob job)
        {
            if (job?.Request.TargetId != "bridge-03") return;
            if ((step is Step.Crew or Step.Work) && job.State == RestorationJobState.Failed)
                Advance(Step.Bridge);
            else if (step == Step.Crew && job.State == RestorationJobState.Working)
                Advance(Step.Work);
            else if (step <= Step.Confirm && job.State is RestorationJobState.Requested or
                     RestorationJobState.Traveling or RestorationJobState.Gathering)
                Advance(Step.Crew);
        }

        private void Restored(RestorationCompletion result)
        {
            if (step <= Step.Work && result.Request.TargetId == "bridge-03")
                Advance(mapIsOpen ? Step.Recurrence : Step.Map);
            else if (step >= Step.Map && result.Request.TargetId == "mangrove-05")
                Finish();
        }

        private void Acknowledge()
        {
            if (step == Step.Recurrence) Advance(Step.Warning);
            else if (step == Step.Warning) Finish();
        }

        private void Advance(Step nextStep)
        {
            if (!bound || closing) return;
            step = nextStep;
            Present();
        }

        private void Present()
        {
            (heading.text, instruction.text) = step switch
            {
                Step.Walk => ("Selamat datang di ReTropica", "Berjalan beberapa langkah. Tombol panah juga bisa dipakai."),
                Step.Nursery => ("Singgah di pembibitan", "Ikuti papan Pembibitan, lalu pindai persemaian."),
                Step.Bridge => ("Periksa jembatan desa", "Ikuti jalan ke sungai dan pindai jembatan yang ditutup."),
                Step.Confirm => ("Panggil warga", "Konfirmasi dengan Enter atau klik Mulai restorasi."),
                Step.Crew => ("Warga menuju jembatan", "Lanjutkan menjelajah. Waktu kerja dimulai saat warga tiba."),
                Step.Work => ("Warga memperbaiki jembatan", "Lihat sisa waktu kerja di kiri atas sambil menjelajah."),
                Step.Map => ("Lihat pulau", "Jembatan sudah terbuka. Buka peta untuk melihat sekitarmu."),
                Step.Recurrence => ("Kerusakan bisa kembali", "Setelah rute awal terbuka, periksa lagi lokasi yang menunjukkan tanda risiko."),
                _ => ("Tanggapi peringatan kritis", "Tugaskan warga sebelum hitung mundur habis. Satu bencana mengakhiri sesi.")
            };
            visibility.alpha = .35f;
            key.text = step switch
            {
                Step.Walk => "WASD",
                Step.Nursery or Step.Bridge => "E",
                Step.Confirm => "Enter",
                Step.Map => "M",
                _ => string.Empty
            };
            key.transform.parent.gameObject.SetActive(key.text.Length > 0);
            next.gameObject.SetActive(step >= Step.Recurrence);
        }

        private void Finish()
        {
            if (closing) return;
            closing = true;
            PlayerPrefs.SetInt(Seen, 1);
            PlayerPrefs.Save();
            MarkPromptLearned();
            note.gameObject.SetActive(false);
            Destroy(this);
        }

        private void MarkPromptLearned()
        {
            var feedback = FindFirstObjectByType<ScanFeedback>();
            if (feedback != null) feedback.QuietWhenIdle();
        }
    }
}
