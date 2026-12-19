using ReTropica.Community;
using UnityEngine;

namespace ReTropica.Restoration
{
    [DisallowMultipleComponent]
    public sealed class RestorationWorksite : MonoBehaviour
    {
        [SerializeField] private CommunityWorksite navigationSite;
        [SerializeField] private WorkActivityProfile activity;
        [SerializeField] private GameObject portableKits;
        [SerializeField] private MonoBehaviour completionEffect;

        public CommunityWorksite NavigationSite => navigationSite;
        public WorkActivityProfile Activity => activity;
        public bool IsConfigured => isActiveAndEnabled && navigationSite != null &&
            activity != null && activity.ToolPrefab != null;
        internal bool TryApplyCompletion(RestorationCompletion completion) =>
            ReferenceEquals(completionEffect, null) || (completionEffect != null && completionEffect.isActiveAndEnabled &&
                completionEffect is IRestorationCompletionEffect effect && effect.TryApply(completion));

        internal void ShowPortableKits(bool visible)
        {
            if (portableKits != null)
            {
                portableKits.SetActive(visible);
            }
        }
    }
}
