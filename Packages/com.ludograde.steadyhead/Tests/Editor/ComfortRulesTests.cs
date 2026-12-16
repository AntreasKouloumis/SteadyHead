using System.Collections.Generic;
using LudoGrade.SteadyHead.Editor;
using NUnit.Framework;

namespace LudoGrade.SteadyHead.Tests
{
    public sealed class ComfortRulesTests
    {
        [Test]
        public void AngularSize_48dpButtonAtTouchDistance_IsAboutThreeDegrees()
        {
            float degrees = ComfortRules.AngularSizeDegrees(0.022f, 0.44f);
            Assert.AreEqual(2.86f, degrees, 0.05f);
        }

        [Test]
        public void AngularSize_ZeroSize_IsZero() => Assert.AreEqual(0f, ComfortRules.AngularSizeDegrees(0f, 1f), 0.0001f);

        [Test]
        public void TargetTooSmall_TenMillimetresAtOneMetre_IsTooSmall() => Assert.IsTrue(ComfortRules.TargetTooSmall(0.01f, 1f));

        [Test]
        public void TargetTooSmall_TwentyTwoMillimetresAtTouchDistance_IsFine() => Assert.IsFalse(ComfortRules.TargetTooSmall(0.022f, 0.44f));

        [Test]
        public void UiDistance_TouchPanelAt44cm_BreaksNothing() => Assert.IsEmpty(ComfortRules.CheckUiDistance(0.44f, true));

        [Test]
        public void UiDistance_TouchPanelAt1m_BreaksTouchRule() => CollectionAssert.AreEqual(new[] { "ui-distance-touch" }, ComfortRules.CheckUiDistance(1f, true));

        [Test]
        public void UiDistance_PanelAt65cm_IsInDeadBandOnly()
        {
            CollectionAssert.AreEqual(new[] { "ui-dead-band" }, ComfortRules.CheckUiDistance(0.65f, false));
            CollectionAssert.AreEqual(new[] { "ui-dead-band" }, ComfortRules.CheckUiDistance(0.65f, true));
        }

        [Test]
        public void UiDistance_RayPanelAt1Point5m_BreaksNothing() => Assert.IsEmpty(ComfortRules.CheckUiDistance(1.5f, false));

        [Test]
        public void UiDistance_RayPanelAt40cm_BreaksFarRule() => CollectionAssert.AreEqual(new[] { "ui-distance-far" }, ComfortRules.CheckUiDistance(0.4f, false));

        [Test]
        public void UiDistance_RayPanelAt5m_BreaksFarRule() => CollectionAssert.AreEqual(new[] { "ui-distance-far" }, ComfortRules.CheckUiDistance(5f, false));

        [Test]
        public void Locomotion_SmoothOnly_BreaksAllThree()
        {
            List<string> broken = ComfortRules.CheckLocomotion(new HashSet<LocomotionKind> { LocomotionKind.ContinuousMove, LocomotionKind.ContinuousTurn });
            CollectionAssert.AreEquivalent(new[] { "loco-options", "smooth-turn-opt-in", "vignette" }, broken);
        }

        [Test]
        public void Locomotion_FullComfortSet_BreaksNothing()
        {
            HashSet<LocomotionKind> present = new()
            {
                LocomotionKind.ContinuousMove,
                LocomotionKind.ContinuousTurn,
                LocomotionKind.SnapTurn,
                LocomotionKind.Teleport,
                LocomotionKind.Vignette,
            };
            Assert.IsEmpty(ComfortRules.CheckLocomotion(present));
        }

        [Test]
        public void Locomotion_TeleportOnly_BreaksNothing() =>
            Assert.IsEmpty(ComfortRules.CheckLocomotion(new HashSet<LocomotionKind> { LocomotionKind.Teleport }));

        [Test]
        public void ClassifyLocomotion_KnownXriAndMetaTypes()
        {
            Assert.IsTrue(ComfortRules.TryClassifyLocomotion("ContinuousMoveProvider", out LocomotionKind move));
            Assert.AreEqual(LocomotionKind.ContinuousMove, move);
            Assert.IsTrue(ComfortRules.TryClassifyLocomotion("SnapTurnProvider", out LocomotionKind snap));
            Assert.AreEqual(LocomotionKind.SnapTurn, snap);
            Assert.IsTrue(ComfortRules.TryClassifyLocomotion("TunnelingVignetteController", out LocomotionKind vignette));
            Assert.AreEqual(LocomotionKind.Vignette, vignette);
            Assert.IsTrue(ComfortRules.TryClassifyLocomotion("FirstPersonLocomotor", out LocomotionKind locomotor));
            Assert.AreEqual(LocomotionKind.ContinuousMove, locomotor);
        }

        [Test]
        public void ClassifyLocomotion_UnrelatedType_IsFalse() => Assert.IsFalse(ComfortRules.TryClassifyLocomotion("PlayerHealth", out _));

        [Test]
        public void CameraMover_DetectsShakeAndBob()
        {
            Assert.IsTrue(ComfortRules.IsCameraMover("CameraShake"));
            Assert.IsTrue(ComfortRules.IsCameraMover("TraumaShake"));
            Assert.IsTrue(ComfortRules.IsCameraMover("HeadBobber"));
            Assert.IsFalse(ComfortRules.IsCameraMover("TrackedPoseDriver"));
        }

        [Test]
        public void Interactable_AndPoke_Names()
        {
            Assert.IsTrue(ComfortRules.IsInteractable("XRGrabInteractable"));
            Assert.IsTrue(ComfortRules.IsInteractable("PokeInteractable"));
            Assert.IsTrue(ComfortRules.IsInteractable("Grabbable"));
            Assert.IsFalse(ComfortRules.IsInteractable("XRRayInteractor"));
            Assert.IsTrue(ComfortRules.IsPoke("PokeInteractable"));
            Assert.IsFalse(ComfortRules.IsPoke("RayInteractable"));
        }

        [Test]
        public void Report_ToJson_HasWrapperAndEscapes()
        {
            AuditReport report = new() { Scene = "Lab", Camera = "XR Origin/Camera" };
            report.LocomotionFound.Add("SnapTurnProvider");
            report.Hits.Add(new AuditHit { Rule = "ui-dead-band", ObjectPath = "Menu \"Main\"", Measure = "distance_m", Value = 0.65f, Limit = 0.8f });
            string json = report.ToJson();

            StringAssert.Contains("\"tool\": \"SteadyHead\"", json);
            StringAssert.Contains("\"version\": \"0.1.0\"", json);
            StringAssert.Contains("\"locomotionFound\": [\"SnapTurnProvider\"]", json);
            StringAssert.Contains("\"object\": \"Menu \\\"Main\\\"\"", json);
            StringAssert.Contains("\"value\": 0.65", json);
        }

        [Test]
        public void Report_ToJson_EmptyHits_IsValidArray() => StringAssert.Contains("\"hits\": []", new AuditReport().ToJson());
    }
}
