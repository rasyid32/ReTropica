using System;
using ReTropica.Diagnosis;
using ReTropica.Scanning;
using ReTropica.ScanUI;
using UnityEngine;

namespace ReTropica.Community
{
    [DisallowMultipleComponent]
    public sealed class CommunityRestorationReceiver : MonoBehaviour, IRestorationRequestReceiver
    {
        [SerializeField] private CommunityTeam team;
        [SerializeField] private CommunityWorksite[] worksites = Array.Empty<CommunityWorksite>();

        public event Action<RestorationRequest, CommunityDecline> RequestDeclined;

        public RestorationAcceptance TryAccept(RestorationRequest request)
        {
            var target = request.Target;
            if (target == null || !target.isActiveAndEnabled || target.Identifier != request.TargetId)
            {
                return Decline(request, CommunityDecline.TargetUnavailable);
            }

            var latest = EnvironmentalDiagnosis.Evaluate(request.ValidatedScan);
            if (latest is not { } current || !current.IsRestorationEligible ||
                current.Severity != request.Severity || current.EstimatedWorkSeconds != request.EstimatedWorkSeconds)
            {
                return Decline(request, CommunityDecline.DiagnosisChanged);
            }
            if (!isActiveAndEnabled || team == null || !team.isActiveAndEnabled)
            {
                return Decline(request, CommunityDecline.TeamBusy);
            }
            if (team.ActiveRequest is { } active && active.TargetId == request.TargetId)
            {
                return RestorationAcceptance.AlreadyAccepted;
            }

            foreach (var site in worksites)
            {
                if (site != null && site.Target == target && site.TargetId == request.TargetId)
                {
                    var outcome = team.TryAssign(request, site);
                    return outcome == CommunityDecline.None
                        ? RestorationAcceptance.Accepted : Decline(request, outcome);
                }
            }
            return Decline(request, CommunityDecline.SiteUnavailable);
        }

        private RestorationAcceptance Decline(RestorationRequest request, CommunityDecline reason)
        {
            RequestDeclined?.Invoke(request, reason);
            return RestorationAcceptance.Unavailable;
        }
    }
}
