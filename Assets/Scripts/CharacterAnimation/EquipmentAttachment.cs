using UnityEngine;

namespace ReTropica.CharacterAnimation
{
    public enum VisibleTool { None, Scanner, Hammer, Rake, Grabber, Shovel, Toolbox, Basket }

    [DisallowMultipleComponent]
    [RequireComponent(typeof(Animator))]
    public sealed class EquipmentAttachment : MonoBehaviour
    {
        [SerializeField] private Transform rightHandSocket;
        [SerializeField] private Transform leftHandSocket;
        [SerializeField] private Transform backSocket;
        [SerializeField] private GameObject scanner;
        [SerializeField] private GameObject hammer;
        [SerializeField] private GameObject rake;
        [SerializeField] private GameObject grabber;
        [SerializeField] private GameObject shovel;
        [SerializeField] private GameObject toolbox;
        [SerializeField] private GameObject basket;
        [SerializeField] private GameObject backpack;

        private Animator animator;
        private Transform carried;
        private Transform grip;
        private Transform secondaryGrip;
        private Transform wornBackpack;
        private Transform backMount;
        private Transform facing;
        private bool working;

        public VisibleTool ActiveTool { get; private set; }
        public Transform RightHandSocket => rightHandSocket;
        public Transform LeftHandSocket => leftHandSocket;
        public Transform CurrentGrip => grip;
        public Transform CurrentSecondaryGrip => secondaryGrip;
        public Transform CurrentTool => carried;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            if (backpack == null || backSocket == null)
                return;
            wornBackpack = Instantiate(backpack, transform).transform;
            backMount = FindAnchor(wornBackpack, "Back_Mount");
        }

        public void Present(VisibleTool tool, Transform heading, bool workingPose)
        {
            facing = heading;
            working = workingPose;
            if (ActiveTool == tool)
                return;
            if (carried != null)
            {
                carried.gameObject.SetActive(false);
                Destroy(carried.gameObject);
            }
            carried = null;
            grip = null;
            secondaryGrip = null;
            ActiveTool = tool;
            var prefab = tool switch
            {
                VisibleTool.Scanner => scanner,
                VisibleTool.Hammer => hammer,
                VisibleTool.Rake => rake,
                VisibleTool.Grabber => grabber,
                VisibleTool.Shovel => shovel,
                VisibleTool.Toolbox => toolbox,
                VisibleTool.Basket => basket,
                _ => null
            };
            if (prefab == null || rightHandSocket == null)
                return;
            carried = Instantiate(prefab, transform).transform;
            grip = FindAnchor(carried, "Grip_Point");
            secondaryGrip = carried.Find("Secondary_Grip");
            AlignTool();
        }

        private static Transform FindAnchor(Transform prop, string anchorName) =>
            prop.Find(anchorName) is { } anchor ? anchor : prop;

        private void LateUpdate()
        {
            if (carried != null)
                AlignTool();
            if (wornBackpack != null)
            {
                var torsoForward = Vector3.ProjectOnPlane(Heading, Vector3.up).normalized;
                AlignAt(wornBackpack, backMount, backSocket.position, Quaternion.LookRotation(-torsoForward, Vector3.up));
            }
        }

        private Vector3 Heading => facing != null ? facing.forward : -transform.forward;

        private void AlignTool()
        {
            var forward = Heading.normalized;
            var side = Vector3.Cross(Vector3.up, forward).normalized;
            var upAxis = ActiveTool switch
            {
                VisibleTool.Scanner => Vector3.up + forward * .19f,
                VisibleTool.Rake when working && leftHandSocket != null => leftHandSocket.position - rightHandSocket.position,
                VisibleTool.Grabber when working => -Vector3.up * .90f + forward * .48f,
                VisibleTool.Hammer when working => rightHandSocket.up + forward * .21f,
                _ => Vector3.up * .64f - forward * .50f + side * .39f
            };
            upAxis.Normalize();
            var across = Vector3.ProjectOnPlane(forward, upAxis);
            if (across.sqrMagnitude < .001f)
                across = Vector3.ProjectOnPlane(transform.right, upAxis);
            AlignAt(carried, grip, rightHandSocket.position, Quaternion.LookRotation(across, upAxis));
        }

        private static void AlignAt(Transform model, Transform anchor, Vector3 point, Quaternion rotation)
        {
            model.rotation = rotation;
            model.position += point - anchor.position;
        }

        private void OnAnimatorIK(int layerIndex)
        {
            if (ActiveTool != VisibleTool.Rake || !working || secondaryGrip == null || leftHandSocket == null)
                return;
            AlignTool();
            var hand = animator.GetBoneTransform(HumanBodyBones.LeftHand);
            var gripOffset = leftHandSocket.position - hand.position;
            animator.SetIKPositionWeight(AvatarIKGoal.LeftHand, .94f);
            animator.SetIKPosition(AvatarIKGoal.LeftHand, secondaryGrip.position - gripOffset);
        }
    }
}
