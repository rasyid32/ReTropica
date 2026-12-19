using UnityEngine;

namespace ReTropica.CharacterAnimation
{
    /// <summary>Presentation-only timing and staging for the animation showcase.</summary>
    public sealed class AnimationShowcasePreview : MonoBehaviour
    {
        public enum Demo { Idle, Walk, Sit, Rest, Play, Hammer, Rake, Grabber, Carry }

        [SerializeField] private Animator animator;
        [SerializeField] private EquipmentAttachment equipment;
        [SerializeField] private Demo demo;
        [SerializeField] private float phase;
        [SerializeField] private Transform facing;

        private Vector3 origin;
        private Quaternion rotation;
        private float start;
        private string previous;

        private void Start()
        {
            origin = transform.localPosition;
            rotation = transform.localRotation;
            start = Time.time + phase;
        }

        private void Update()
        {
            var elapsed = Time.time - start;
            if (elapsed < 0)
                return;
            switch (demo)
            {
                case Demo.Walk:
                    Walk(elapsed, false);
                    break;
                case Demo.Play:
                    if (Mathf.Repeat(elapsed, 7.2f) < 3.3f)
                        Walk(elapsed, true);
                    else
                        Switch("Playing", .19f);
                    break;
                case Demo.Sit:
                case Demo.Rest:
                    if (previous == null)
                        Switch("Sit Down", .13f);
                    break;
                case Demo.Hammer:
                    ShowWork(VisibleTool.Hammer, "Hammering", true);
                    break;
                case Demo.Rake:
                    ShowWork(VisibleTool.Rake, "Raking", true);
                    break;
                case Demo.Grabber:
                    ShowWork(VisibleTool.Grabber, "Picking Debris", true);
                    break;
                case Demo.Carry:
                    ShowWork(VisibleTool.Hammer, "Carry Tools", false);
                    break;
            }
        }

        private void Walk(float elapsed, bool child)
        {
            const float tau = 2 * Mathf.PI;
            var t = Mathf.Repeat(elapsed * (child ? .24f : .16f), 1);
            var amplitude = child ? .82f : 1.05f;
            var offset = new Vector3(amplitude * Mathf.Sin(tau * t), 0, amplitude * .48f * (1 - Mathf.Cos(tau * t)));
            transform.localPosition = origin + rotation * offset;
            var direction = rotation * new Vector3(Mathf.Cos(tau * t), 0, .48f * Mathf.Sin(tau * t));
            var visualRotation = Quaternion.LookRotation(-direction);
            transform.localRotation = Quaternion.Slerp(transform.localRotation, visualRotation, Time.deltaTime * 8f);
            Switch("Locomotion", .15f);
            animator.SetFloat("MoveSpeed", child ? 2.20f : 1.18f, .09f, Time.deltaTime);
        }

        private void ShowWork(VisibleTool tool, string state, bool working)
        {
            equipment.Present(tool, facing, working);
            Switch(state, .14f);
        }

        private void Switch(string state, float fade)
        {
            if (previous == state)
                return;
            previous = state;
            animator.CrossFadeInFixedTime("Base Layer." + state, fade, 0, state == "Sit Down" ? 0 : phase * .30f);
        }
    }
}
