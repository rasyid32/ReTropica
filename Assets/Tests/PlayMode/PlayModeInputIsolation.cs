#if UNITY_EDITOR
using System;
using NUnit.Framework.Interfaces;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestRunner;

[assembly: TestRunCallback(typeof(ReTropica.Tests.PlayModeInputIsolation))]

namespace ReTropica.Tests
{
    public sealed class PlayModeInputIsolation : ITestRunCallback
    {
        private InputSettings settings;
        private InputSettings.EditorInputBehaviorInPlayMode previousEditorBehavior;
        private InputSettings.BackgroundBehavior previousBackgroundBehavior;

        public void RunStarted(ITest testsToRun) { }

        public void TestStarted(ITest test)
        {
            if (!Application.isPlaying || test.IsSuite ||
                test.ClassName?.StartsWith("ReTropica.Tests.", StringComparison.Ordinal) != true)
            {
                return;
            }

            settings = InputSystem.settings;
            previousEditorBehavior = settings.editorInputBehaviorInPlayMode;
            previousBackgroundBehavior = settings.backgroundBehavior;

            // Queued keyboard and pointer events must reach the player loop when an Editor tab has focus.
            settings.editorInputBehaviorInPlayMode =
                InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        }

        public void TestFinished(ITestResult result)
        {
            if (!result.Test.IsSuite)
            {
                RestoreInputSettings();
            }
        }

        public void RunFinished(ITestResult testResults)
        {
            RestoreInputSettings();
        }

        private void RestoreInputSettings()
        {
            if (settings == null)
            {
                return;
            }

            settings.backgroundBehavior = previousBackgroundBehavior;
            settings.editorInputBehaviorInPlayMode = previousEditorBehavior;
            settings = null;
        }
    }
}
#endif
