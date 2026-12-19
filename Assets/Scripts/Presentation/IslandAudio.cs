using ReTropica.Island;
using ReTropica.Restoration;
using ReTropica.Scanning;
using ReTropica.ScanUI;
using UnityEngine;

namespace ReTropica.Presentation
{
    [DisallowMultipleComponent]
    public sealed class IslandAudio : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private CharacterController movement;
        [SerializeField] private ScanController scanner;
        [SerializeField] private ScanResultView scanView;
        [SerializeField] private RestorationCoordinator restoration;
        [SerializeField] private IslandLifecycle island;
        [SerializeField] private AudioClip music;
        [SerializeField] private AudioClip forest;
        [SerializeField] private AudioClip river;
        [SerializeField] private AudioClip coast;
        [SerializeField] private AudioClip tap;
        [SerializeField] private AudioClip stepA;
        [SerializeField] private AudioClip stepB;
        [SerializeField] private AudioClip pulse;
        [SerializeField] private AudioClip scanClear;
        [SerializeField] private AudioClip scanBlocked;
        [SerializeField] private AudioClip accepted;
        [SerializeField] private AudioClip hammer;
        [SerializeField] private AudioClip clear;
        [SerializeField] private AudioClip restored;
        [SerializeField] private AudioClip risk;

        private AudioSource score;
        private AudioSource air;
        private AudioSource stream;
        private AudioSource surf;
        private AudioSource interfaceSource;
        private AudioSource work;
        private AudioSource secondWork;
        private Vector3 lastPosition;
        private float stepDistance;
        private bool alternateStep;
        private float heartbeat;
        private double nextTool, nextSecondTool;
        private float nextScanFeedback;
        private AudioClip scheduledScan;
        private int previousHealth = -1;
        private bool workWasPaused;
        private bool endingMix;
        private float fadeLeft;
        private Vector4 endGains;
        private IslandSession session;

        private void Start()
        {
            GamePresentation.ApplyVolume();
            score = Loop("Island music", music, GamePresentation.Music * .56f);
            air = Loop("Forest and birds", forest, .22f);
            stream = Loop("River ambience", river, 0);
            surf = Loop("Coastal ambience", coast, 0);
            interfaceSource = Source("Player and interface");
            work = WorkSource("Worksite sound A");
            if (restoration.SecondCrew != null) secondWork = WorkSource("Worksite sound B");
            lastPosition = player.position;
            scanner.Completed += OnScan;
            restoration.AnyJobChanged += OnJob;
            restoration.WorkCompleted += OnRestored;
            island.Changed += OnHealth;
            session = island.GetComponent<IslandSession>();
            island.CriticalWarningRaised += OnCriticalWarning;
            if (session != null) session.FailureStarted += OnFailure;
            scanView.ClosePressed += Click;
            previousHealth = island.Health;
        }

        private void OnDestroy()
        {
            if (scanner != null) scanner.Completed -= OnScan;
            if (restoration != null)
            {
                restoration.AnyJobChanged -= OnJob;
                restoration.WorkCompleted -= OnRestored;
            }
            if (island != null)
            {
                island.Changed -= OnHealth;
                island.CriticalWarningRaised -= OnCriticalWarning;
            }
            if (session != null) session.FailureStarted -= OnFailure;
            if (scanView != null) scanView.ClosePressed -= Click;
        }

        private void Update()
        {
            if (endingMix)
            {
                FadeIsland();
                return;
            }
            if (session != null && session.State == IslandSession.SessionState.Loading)
                return;
            bool paused = Time.timeScale <= 0;
            if (paused != workWasPaused)
            {
                if (paused) work.Pause(); else work.UnPause();
                if (secondWork != null)
                {
                    if (paused) secondWork.Pause(); else secondWork.UnPause();
                }
                workWasPaused = paused;
            }

            heartbeat += Time.unscaledDeltaTime;
            if (heartbeat >= .15f)
            {
                MixAmbience(heartbeat, paused);
                heartbeat = 0;
            }

            if (paused)
            {
                lastPosition = player.position;
                return;
            }

            if (scheduledScan != null && Time.time >= nextScanFeedback)
            {
                Speak(scheduledScan, .53f);
                scheduledScan = null;
            }

            UpdateFootsteps();
            PlayWork(restoration.CurrentJob, work, ref nextTool);
            if (secondWork != null) PlayWork(restoration.SecondCrew.CurrentJob, secondWork, ref nextSecondTool);
        }

        private void PlayWork(RestorationJob job, AudioSource source, ref double next)
        {
            if (job is not { State: RestorationJobState.Working } || Time.timeAsDouble < next) return;
            source.transform.position = job.Worksite.NavigationSite.Approach.position;
            bool strikes = job.Worksite.Activity.Gesture == WorkGesture.Hammer;
            source.PlayOneShot(strikes ? hammer : clear, GamePresentation.Effects * (strikes ? .34f : .27f));
            next = Time.timeAsDouble + (strikes ? 1.30 : 1.76);
        }

        private void MixAmbience(float dt, bool paused)
        {
            Vector3 position = player.position;
            var flat = new Vector2(position.x, position.z);
            float shore = Mathf.Clamp01((flat.x - 12f) * .053f);
            float riverbed = -2f + .10f * (flat.x + 2f) * (flat.x + 2f) / 9f;
            float nearRiver = 1 - Mathf.Clamp01(Mathf.Abs(flat.y - riverbed) / 12f);
            float effectsVolume = GamePresentation.Effects * (paused ? .48f : 1f);
            float rate = 1 - Mathf.Exp(-dt * 1.9f);
            air.volume = Mathf.Lerp(air.volume, effectsVolume * (1 - shore * .69f) * .35f, rate);
            stream.volume = Mathf.Lerp(stream.volume, effectsVolume * nearRiver * (1 - shore * .8f) * .25f, rate);
            surf.volume = Mathf.Lerp(surf.volume, effectsVolume * shore * .36f, rate);
            score.volume = Mathf.Lerp(score.volume, GamePresentation.Music * (paused ? .37f : .56f), rate);
        }

        private void UpdateFootsteps()
        {
            Vector3 position = player.position;
            float distance = Vector3.ProjectOnPlane(position - lastPosition, Vector3.up).magnitude;
            lastPosition = position;
            if (!movement.isGrounded || distance > 2)
            {
                stepDistance = 0;
                return;
            }
            if (distance < .004f) return;
            stepDistance += distance;
            if (stepDistance < .89f) return;
            stepDistance %= .89f;
            alternateStep = !alternateStep;
            Speak(alternateStep ? stepA : stepB, .19f);
        }

        private void OnScan(ScanResult result)
        {
            Speak(pulse, .46f);
            scheduledScan = result.Status == ScanStatus.Scanned ? scanClear : scanBlocked;
            nextScanFeedback = Time.time + .17f;
        }

        private void OnJob(RestorationJob job)
        {
            if (job is { State: RestorationJobState.Requested }) Speak(accepted, .55f);
            if (job is not { State: RestorationJobState.Working }) return;
            if (restoration.SecondCrew?.CurrentJob == job) nextSecondTool = Time.timeAsDouble + .57;
            else nextTool = Time.timeAsDouble + .36;
        }

        private void OnRestored(RestorationCompletion _) => Speak(restored, .61f);
        private void Click() => Speak(tap, .35f);

        private void OnHealth()
        {
            if (session == null && previousHealth >= 0 && island.Health < previousHealth) Speak(risk, .34f);
            previousHealth = island.Health;
        }

        private void OnCriticalWarning() => Speak(risk, .53f);

        private void OnFailure()
        {
            endingMix = true;
            fadeLeft = .48f;
            endGains = new Vector4(score.volume, air.volume, stream.volume, surf.volume);
            work.Stop();
            if (secondWork != null) secondWork.Stop();
            scheduledScan = null;
            interfaceSource.Stop();
            Speak(risk, .63f);
        }

        private void FadeIsland()
        {
            if (fadeLeft <= 0) return;
            fadeLeft = Mathf.Max(0, fadeLeft - Time.unscaledDeltaTime);
            float level = Mathf.SmoothStep(0, 1, fadeLeft / .48f);
            score.volume = endGains.x * level;
            air.volume = endGains.y * level;
            stream.volume = endGains.z * level;
            surf.volume = endGains.w * level;
            if (fadeLeft > 0) return;
            score.Stop();
            air.Stop();
            stream.Stop();
            surf.Stop();
        }

        private AudioSource WorkSource(string name)
        {
            var source = Source(name);
            source.spatialBlend = .85f;
            source.minDistance = 1.4f;
            source.maxDistance = 14f;
            source.rolloffMode = AudioRolloffMode.Linear;
            return source;
        }

        private void Speak(AudioClip clip, float gain)
        {
            if (clip != null) interfaceSource.PlayOneShot(clip, gain * GamePresentation.Effects);
        }

        private AudioSource Source(string name)
        {
            var container = new GameObject(name);
            container.transform.SetParent(transform, false);
            var source = container.AddComponent<AudioSource>();
            source.playOnAwake = false;
            return source;
        }

        private AudioSource Loop(string name, AudioClip clip, float volume)
        {
            var source = Source(name);
            source.loop = true;
            source.clip = clip;
            source.volume = volume;
            source.Play();
            return source;
        }
    }
}
