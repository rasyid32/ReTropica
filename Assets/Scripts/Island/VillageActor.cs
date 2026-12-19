using UnityEngine;

namespace ReTropica.Island
{
    [DisallowMultipleComponent]
    public sealed class VillageActor : MonoBehaviour
    {
        public enum Activity { Rest, Walk, Sit, Play }
        private static readonly int MoveSpeed = Animator.StringToHash("MoveSpeed");
        private static readonly int MotionRate = Animator.StringToHash("MotionRate");
        private static readonly int Locomotion = Animator.StringToHash("Base Layer.Locomotion");
        private static readonly int SitDown = Animator.StringToHash("Base Layer.Sit Down");
        private static readonly int Playing = Animator.StringToHash("Base Layer.Playing");

        [SerializeField] private Animator animator;
        [SerializeField] private Activity activity;
        [SerializeField] private Transform[] waypoints;
        [SerializeField, Min(.1f)] private float speed = 1.05f;
        [SerializeField, Min(0)] private float delay;
        [SerializeField] private Vector2 pause = new(.5f, 1.4f);

        private int waypoint;
        private int state;
        private float resumeAt;

        private void Start()
        {
            resumeAt = Time.time + delay;
            animator.SetFloat(MotionRate, 1f);
            if (activity == Activity.Rest || activity == Activity.Walk)
            {
                state = Locomotion;
                animator.Play(Locomotion, 0, Mathf.Repeat(transform.position.x * .31f + transform.position.z * .17f, 1));
            }
        }

        private void Update()
        {
            if (activity == Activity.Sit)
            {
                if (Time.time >= resumeAt) Transition(SitDown, .24f);
                return;
            }
            if (activity == Activity.Rest || waypoints.Length == 0) return;

            if (Time.time < resumeAt)
            {
                animator.SetFloat(MoveSpeed, 0, .13f, Time.deltaTime);
                return;
            }

            var target = waypoints[waypoint].position;
            var direction = Vector3.ProjectOnPlane(target - transform.position, Vector3.up);
            if (Vector3.Distance(target, transform.position) <= .06f)
            {
                waypoint = (waypoint + 1) % waypoints.Length;
                resumeAt = Time.time + Random.Range(pause.x, pause.y);
                if (activity == Activity.Play && waypoint != 1) Transition(Playing);
                animator.SetFloat(MoveSpeed, 0, .13f, Time.deltaTime);
                return;
            }

            Transition(Locomotion);
            animator.SetFloat(MoveSpeed, speed, .12f, Time.deltaTime);
            if (direction.sqrMagnitude > .0025f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(-direction), 1f - Mathf.Exp(-9f * Time.deltaTime));
            transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        }

        private void Transition(int next, float duration = .17f)
        {
            if (state == next) return;
            state = next;
            animator.CrossFadeInFixedTime(next, duration);
        }
    }
}
