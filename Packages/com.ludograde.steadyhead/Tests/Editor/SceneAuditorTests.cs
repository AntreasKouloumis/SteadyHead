using System.Collections.Generic;
using LudoGrade.SteadyHead.Editor;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace LudoGrade.SteadyHead.Tests
{
    /// <summary>
    /// Builds small fixture scenes in code, one per check, runs the real scene scan and looks only at the hits on the
    /// fixture objects, so whatever else is open in the Editor does not affect the result.
    /// </summary>
    public sealed class SceneAuditorTests
    {
        private readonly List<GameObject> _created = new();
        private Camera _camera;

        [SetUp]
        public void SetUp()
        {
            GameObject cameraObject = Track(new GameObject("SH_Fixture_Camera"));
            _camera = cameraObject.AddComponent<Camera>();
            cameraObject.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        }

        [TearDown]
        public void TearDown()
        {
            for (int i = _created.Count - 1; i >= 0; i--)
                if (_created[i] != null)
                    Object.DestroyImmediate(_created[i]);

            _created.Clear();
        }

        [Test]
        public void PanelInTheDeadBand_IsFlagged()
        {
            MakeCanvas("SH_Fixture_DeadBand", 0.65f);
            List<AuditHit> hits = HitsOn(SceneAuditor.Scan(_camera), "SH_Fixture_DeadBand");
            Assert.IsTrue(HasRule(hits, "ui-dead-band"));
        }

        [Test]
        public void SmallAndCrowdedButtons_AreFlagged()
        {
            Canvas canvas = MakeCanvas("SH_Fixture_Crowded", 1.5f);
            MakeButton(canvas, "SmallA", new Vector2(0f, 0f), new Vector2(10f, 10f));
            MakeButton(canvas, "SmallB", new Vector2(15f, 0f), new Vector2(10f, 10f));

            List<AuditHit> hits = HitsOn(SceneAuditor.Scan(_camera), "SH_Fixture_Crowded");
            Assert.IsTrue(HasRule(hits, "target-size"));
            Assert.IsTrue(HasRule(hits, "target-spacing"));
            Assert.IsFalse(HasRule(hits, "ui-distance-far"));
        }

        [Test]
        public void WellPlacedPanel_HasNoHits()
        {
            Canvas canvas = MakeCanvas("SH_Fixture_Clean", 1.5f);
            MakeButton(canvas, "BigA", new Vector2(-80f, 0f), new Vector2(100f, 100f));
            MakeButton(canvas, "BigB", new Vector2(80f, 0f), new Vector2(100f, 100f));

            Assert.IsEmpty(HitsOn(SceneAuditor.Scan(_camera), "SH_Fixture_Clean"));
        }

        [Test]
        public void HeadLockedCanvas_IsFlagged()
        {
            Canvas canvas = MakeCanvas("SH_Fixture_HeadLocked", 1.5f);
            canvas.transform.SetParent(_camera.transform, true);

            List<AuditHit> hits = HitsOn(SceneAuditor.Scan(_camera), "SH_Fixture_HeadLocked");
            Assert.IsTrue(HasRule(hits, "field-of-view"));
        }

        [Test]
        public void AnimatorOnTheCamera_IsFlagged()
        {
            _camera.gameObject.AddComponent<Animator>();
            List<AuditHit> hits = HitsOn(SceneAuditor.Scan(_camera), "SH_Fixture_Camera");
            Assert.IsTrue(HasRule(hits, "camera-authority"));
        }

        [Test]
        public void SmoothMoveWithoutTeleportOrVignette_IsFlagged()
        {
            Track(new GameObject("SH_Fixture_Rig")).AddComponent<FakeContinuousMoveProvider>();
            AuditReport report = SceneAuditor.Scan(_camera);

            Assert.IsTrue(report.LocomotionFound.Contains(nameof(FakeContinuousMoveProvider)));
            Assert.IsTrue(HasRule(report.Hits, "loco-options"));
            Assert.IsTrue(HasRule(report.Hits, "vignette"));
        }

        [Test]
        public void MissingCamera_ReportsSetup()
        {
            AuditReport report = SceneAuditor.Scan(null);
            Assert.IsTrue(HasRule(report.Hits, "setup"));
        }

        private GameObject Track(GameObject gameObject)
        {
            _created.Add(gameObject);
            return gameObject;
        }

        private Canvas MakeCanvas(string name, float distance)
        {
            GameObject root = Track(new GameObject(name, typeof(RectTransform)));
            Canvas canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;

            RectTransform rect = (RectTransform)root.transform;
            rect.sizeDelta = new Vector2(400f, 300f);
            rect.localScale = Vector3.one * 0.001f;
            rect.SetPositionAndRotation(new Vector3(0f, 0f, distance), Quaternion.identity);
            return canvas;
        }

        private static void MakeButton(Canvas canvas, string name, Vector2 position, Vector2 size)
        {
            GameObject buttonObject = new(name, typeof(RectTransform));
            RectTransform rect = (RectTransform)buttonObject.transform;
            rect.SetParent(canvas.transform, false);
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            buttonObject.AddComponent<Button>();
        }

        private static List<AuditHit> HitsOn(AuditReport report, string fixtureName)
        {
            List<AuditHit> hits = new();
            foreach (AuditHit hit in report.Hits)
                if (hit.ObjectPath.Contains(fixtureName))
                    hits.Add(hit);

            return hits;
        }

        private static bool HasRule(List<AuditHit> hits, string rule)
        {
            foreach (AuditHit hit in hits)
                if (hit.Rule == rule)
                    return true;

            return false;
        }
    }
}
