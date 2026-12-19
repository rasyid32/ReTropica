using System.Collections.Generic;
using UnityEngine;

namespace ReTropica.ScanUI.Validation
{
    /// <summary>Records confirmations in ScanUI_Validation without applying any gameplay effect.</summary>
    [DisallowMultipleComponent]
    public sealed class ValidationRestorationReceiver : MonoBehaviour, IRestorationRequestReceiver
    {
        private readonly HashSet<string> acceptedTargets = new();

        public int AcceptedCount => acceptedTargets.Count;
        public int DeliveryCount { get; private set; }
        public RestorationRequest? LastRequest { get; private set; }

        public RestorationAcceptance TryAccept(RestorationRequest request)
        {
            DeliveryCount++;
            if (!acceptedTargets.Add(request.TargetId))
            {
                return RestorationAcceptance.AlreadyAccepted;
            }

            LastRequest = request;
            return RestorationAcceptance.Accepted;
        }
    }
}
