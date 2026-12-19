using UnityEngine;

namespace ReTropica.Restoration
{
    public enum WorkGesture
    {
        Rake,
        Hammer,
        Collect
    }

    [CreateAssetMenu(menuName = "ReTropica/Work Activity")]
    public sealed class WorkActivityProfile : ScriptableObject
    {
        [SerializeField] private string activityName;
        [SerializeField] private WorkGesture gesture;
        [SerializeField, Min(0.25f)] private float cycleSeconds = 1.15f;
        [SerializeField] private GameObject toolPrefab;

        public string ActivityName => activityName;
        public WorkGesture Gesture => gesture;
        public float CycleSeconds => cycleSeconds;
        public GameObject ToolPrefab => toolPrefab;
    }
}
