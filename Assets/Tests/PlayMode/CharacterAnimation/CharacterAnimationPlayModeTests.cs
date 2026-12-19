#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using ReTropica.CharacterAnimation;
using ReTropica.Community;
using ReTropica.Restoration;
using ReTropica.Scanning;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace ReTropica.Tests
{
    public sealed class CharacterAnimationPlayModeTests
    {
        private const string Showcase = "Assets/Scenes/Validation/Character_Animation_Showcase.unity";
        private const string Restoration = "Assets/Scenes/Validation/Character_Restoration_Animation_Integration.unity";

        [UnityTest]
        public IEnumerator ElevenOutdoorActorsUseHumanoidAvatarsWithoutRootMotion()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Showcase, new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            var cast = GameObject.Find("Outdoor cast");
            Assert.That(cast, Is.Not.Null);
            var animators = cast.GetComponentsInChildren<Animator>();
            Assert.That(animators.Length, Is.EqualTo(11));
            foreach (var animator in animators)
            {
                Assert.That(animator.avatar.isValid && animator.avatar.isHuman, Is.True, animator.name);
                Assert.That(animator.applyRootMotion, Is.False, animator.name);
                Assert.That(animator.GetBoneTransform(HumanBodyBones.RightHand), Is.Not.Null);
                Assert.That(animator.GetComponent<EquipmentAttachment>().RightHandSocket, Is.Not.Null);
            }
        }

        [UnityTest]
        public IEnumerator RakeGripSurvivesCullingAndReentry()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Showcase, new LoadSceneParameters(LoadSceneMode.Single));
            var actor = GameObject.Find("Outdoor cast").transform.Find("Worker02");
            var gear = actor.GetComponentInChildren<EquipmentAttachment>();
            var animator = actor.GetComponentInChildren<Animator>();
            var end = Time.realtimeSinceStartup + 3f;
            while (gear.ActiveTool != VisibleTool.Rake && Time.realtimeSinceStartup < end)
                yield return null;

            Assert.That(animator.cullingMode, Is.EqualTo(AnimatorCullingMode.CullUpdateTransforms));
            Assert.That(gear.CurrentGrip, Is.Not.Null);
            Assert.That(gear.CurrentSecondaryGrip, Is.Not.Null);
            var before = actor.position;
            actor.position += Vector3.up * 90;
            yield return null;
            yield return null;
            var toolWhileCulled = gear.CurrentTool;
            actor.position = before;
            yield return null;
            yield return null;
            Assert.That(gear.CurrentTool, Is.SameAs(toolWhileCulled));
            Assert.That(Vector3.Distance(gear.CurrentGrip.position, gear.RightHandSocket.position), Is.LessThan(.003f));
            Assert.That(Vector3.Distance(gear.CurrentSecondaryGrip.position, gear.LeftHandSocket.position), Is.LessThan(.085f));
        }

        [UnityTest]
        public IEnumerator RestorationPresentationKeepsTwoAgentsReadinessDriversAndScanner()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Restoration, new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            var team = Object.FindFirstObjectByType<CommunityTeam>();
            Assert.That(team.Members.Count, Is.EqualTo(2));
            foreach (var member in team.Members)
            {
                Assert.That(member.Navigation.IsUsable, Is.True);
                Assert.That(member.GetComponent<RestorationWorkMotion>().enabled, Is.True);
                Assert.That(member.GetComponent<WorkerAnimationBridge>(), Is.Not.Null);
                Assert.That(member.GetComponentsInChildren<Animator>().Count(a => a.avatar.isHuman), Is.EqualTo(1));
            }
            var source = Object.FindFirstObjectByType<ScanController>();
            Assert.That(source.GetComponent<PlayerAnimationBridge>(), Is.Not.Null);
            Assert.That(source.Radius, Is.EqualTo(6f));
            Assert.That(source.GetComponent<CharacterController>().height, Is.EqualTo(1.45f));
        }

        [Test]
        public void WorksitePresentationUsesAuthoredTools()
        {
            Assert.That(WorkerAnimationBridge.ResolveTool("bridge-03"), Is.EqualTo(VisibleTool.Hammer));
            Assert.That(WorkerAnimationBridge.ResolveTool("culvert-04"), Is.EqualTo(VisibleTool.Rake));
            Assert.That(WorkerAnimationBridge.ResolveTool("mangrove-05"), Is.EqualTo(VisibleTool.Grabber));
            Assert.That(WorkerAnimationBridge.ResolveTool("unknown-target"), Is.EqualTo(VisibleTool.None));
        }
    }
}
#endif
