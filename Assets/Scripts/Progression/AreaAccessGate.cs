using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReTropica.Progression
{
    [DisallowMultipleComponent]
    public sealed class AreaAccessGate : MonoBehaviour
    {
        [SerializeField] private string[] prerequisites = Array.Empty<string>();
        [SerializeField] private GameObject closedBarrier;
        [SerializeField] private GameObject openDetails;

        public bool IsOpen { get; private set; }
        internal IReadOnlyList<string> Prerequisites => prerequisites;

        internal void Apply(bool open)
        {
            if (openDetails != null)
            {
                openDetails.SetActive(open);
            }
            closedBarrier.SetActive(!open);
            IsOpen = open;
        }
    }
}
