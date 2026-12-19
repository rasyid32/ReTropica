using ReTropica.ScanUI;
using UnityEngine;
using UnityEngine.UI;

namespace ReTropica.Community
{
    [DisallowMultipleComponent]
    public sealed class CommunityStatusFeedback : MonoBehaviour
    {
        [SerializeField] private CommunityTeam team;
        [SerializeField] private CommunityRestorationReceiver receiver;
        [SerializeField] private GameObject panel;
        [SerializeField] private Text heading;
        [SerializeField] private Text detail;
        [SerializeField, Min(0.1f)] private float alertSeconds = 4f;

        private float alertUntil;
        private bool alertVisible;

        private void OnEnable()
        {
            team.StateChanged += ShowTeam;
            team.AssignmentFailed += ShowAlert;
            receiver.RequestDeclined += ShowAlert;
            ShowTeam(team.State);
        }

        private void OnDisable()
        {
            if (team != null)
            {
                team.StateChanged -= ShowTeam;
                team.AssignmentFailed -= ShowAlert;
            }
            if (receiver != null)
            {
                receiver.RequestDeclined -= ShowAlert;
            }
        }

        private void Update()
        {
            if (alertVisible && Time.unscaledTime >= alertUntil)
            {
                alertVisible = false;
                ShowTeam(team.State);
            }
        }

        private void ShowTeam(CommunityTeamState state)
        {
            if (alertVisible)
            {
                return;
            }
            var label = state switch
            {
                CommunityTeamState.Assigned => "Permintaan diterima",
                CommunityTeamState.Traveling => "Warga menuju lokasi",
                CommunityTeamState.Gathering => "Warga berkumpul",
                CommunityTeamState.ReadyToRestore => "Warga siap memulai restorasi",
                _ => null
            };
            panel.SetActive(label != null);
            if (label != null)
            {
                heading.text = label;
                detail.text = team.ActiveRequest?.Diagnosis.TargetName ?? string.Empty;
            }
        }

        private void ShowAlert(RestorationRequest request, CommunityDecline decline)
        {
            heading.text = decline switch
            {
                CommunityDecline.TeamBusy => "Tim sedang tidak tersedia",
                CommunityDecline.PathUnavailable => "Warga tidak dapat mencapai lokasi",
                CommunityDecline.SiteUnavailable => "Ruang kerja tidak tersedia",
                CommunityDecline.DiagnosisChanged => "Kondisi berubah. Pindai ulang.",
                _ => "Sasaran tidak tersedia"
            };
            detail.text = request.Diagnosis.TargetName ?? string.Empty;
            alertUntil = Time.unscaledTime + alertSeconds;
            alertVisible = true;
            panel.SetActive(true);
        }
    }
}
