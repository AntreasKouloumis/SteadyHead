using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LudoGrade.SteadyHead.Editor
{
    /// <summary>Scans the open scene for the measurable comfort and interaction rules.</summary>
    public static class SceneAuditor
    {
        public static Camera FindXRCamera()
        {
            if (Camera.main != null)
                return Camera.main;

            Camera[] cameras = Object.FindObjectsByType<Camera>(FindObjectsSortMode.None);
            return cameras.Length > 0 ? cameras[0] : null;
        }

        public static AuditReport Scan(Camera xrCamera)
        {
            AuditReport report = new() { Scene = SceneManager.GetActiveScene().name };
            if (xrCamera == null)
            {
                report.Hits.Add(new AuditHit { Rule = "setup", Note = "No camera found. Pick the XR camera in the window." });
                return report;
            }

            report.Camera = PathOf(xrCamera.transform);
            Vector3 eye = xrCamera.transform.position;

            ScanCanvases(report, eye, xrCamera.transform);
            ScanInteractables(report, eye);
            ScanLocomotion(report);
            ScanCameraAuthority(report, xrCamera.transform);
            return report;
        }

        public static string WriteReport(AuditReport report, string folder = SteadyHeadInfo.DefaultFolder)
        {
            Directory.CreateDirectory(folder);
            string name = string.IsNullOrEmpty(report.Scene) ? "Scene" : report.Scene;
            string path = Path.Combine(folder, name + ".steadyhead.json");
            File.WriteAllText(path, report.ToJson());
            return path;
        }

        private static void ScanCanvases(AuditReport report, Vector3 eye, Transform cameraTransform)
        {
            foreach (Canvas canvas in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
            {
                if (canvas.renderMode != RenderMode.WorldSpace || !canvas.isRootCanvas)
                    continue;

                report.CanvasesScanned++;
                Transform canvasTransform = canvas.transform;

                if (canvasTransform.IsChildOf(cameraTransform))
                    report.Hits.Add(new AuditHit { Rule = "field-of-view", ObjectPath = PathOf(canvasTransform), Note = "World-space canvas parented to the camera (head-locked)." });

                bool poke = HasPoke(canvas.gameObject);
                float distance = Vector3.Distance(eye, canvasTransform.position);
                foreach (string rule in ComfortRules.CheckUiDistance(distance, poke))
                {
                    report.Hits.Add(new AuditHit
                    {
                        Rule = rule,
                        ObjectPath = PathOf(canvasTransform),
                        Measure = "distance_m",
                        Value = distance,
                        Limit = rule == "ui-distance-touch" ? ComfortRules.TouchMaxMetres : rule == "ui-dead-band" ? ComfortRules.DeadBandMaxMetres : ComfortRules.FarMinMetres,
                        Note = poke ? "Direct-touch (poke) panel." : "Ray or gaze panel.",
                    });
                }

                ScanSelectables(report, canvas, eye);
            }
        }

        private static void ScanSelectables(AuditReport report, Canvas canvas, Vector3 eye)
        {
            Selectable[] selectables = canvas.GetComponentsInChildren<Selectable>(true);
            List<(Selectable selectable, Rect worldRect)> rects = new();

            foreach (Selectable selectable in selectables)
            {
                RectTransform rectTransform = selectable.transform as RectTransform;
                if (rectTransform == null)
                    continue;

                Vector3[] corners = new Vector3[4];
                rectTransform.GetWorldCorners(corners);
                float width = Vector3.Distance(corners[0], corners[3]);
                float height = Vector3.Distance(corners[0], corners[1]);
                float distance = Vector3.Distance(eye, rectTransform.position);
                report.TargetsScanned++;

                float smaller = Mathf.Min(width, height);
                if (ComfortRules.TargetTooSmall(smaller, distance))
                {
                    report.Hits.Add(new AuditHit
                    {
                        Rule = "target-size",
                        ObjectPath = PathOf(rectTransform),
                        Measure = "angle_deg",
                        Value = ComfortRules.AngularSizeDegrees(smaller, distance),
                        Limit = ComfortRules.MinTargetDegrees,
                        Note = $"{smaller * 1000f:F0} mm at {distance:F2} m.",
                    });
                }

                Vector3 local0 = canvas.transform.InverseTransformPoint(corners[0]);
                Vector3 local2 = canvas.transform.InverseTransformPoint(corners[2]);
                rects.Add((selectable, Rect.MinMaxRect(Mathf.Min(local0.x, local2.x), Mathf.Min(local0.y, local2.y), Mathf.Max(local0.x, local2.x), Mathf.Max(local0.y, local2.y))));
            }

            float scale = Mathf.Max(0.0001f, canvas.transform.lossyScale.x);
            for (int i = 0; i < rects.Count; i++)
            {
                for (int j = i + 1; j < rects.Count; j++)
                {
                    float gap = EdgeGap(rects[i].worldRect, rects[j].worldRect) * scale;
                    if (gap >= ComfortRules.MinSpacingMetres)
                        continue;

                    report.Hits.Add(new AuditHit
                    {
                        Rule = "target-spacing",
                        ObjectPath = PathOf(rects[i].selectable.transform) + " | " + PathOf(rects[j].selectable.transform),
                        Measure = "gap_m",
                        Value = gap,
                        Limit = ComfortRules.MinSpacingMetres,
                    });
                }
            }
        }

        private static void ScanInteractables(AuditReport report, Vector3 eye)
        {
            foreach (MonoBehaviour behaviour in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
            {
                if (behaviour == null || !ComfortRules.IsInteractable(behaviour.GetType().Name))
                    continue;

                Collider collider = behaviour.GetComponentInChildren<Collider>();
                if (collider == null)
                    continue;

                report.TargetsScanned++;
                Vector3 size = collider.bounds.size;
                float smaller = Mathf.Min(size.x, Mathf.Min(size.y, size.z));
                if (smaller <= 0f)
                    smaller = Mathf.Max(size.x, Mathf.Max(size.y, size.z));

                float distance = Vector3.Distance(eye, collider.bounds.center);
                if (!ComfortRules.TargetTooSmall(smaller, distance))
                    continue;

                report.Hits.Add(new AuditHit
                {
                    Rule = "target-size",
                    ObjectPath = PathOf(behaviour.transform),
                    Measure = "angle_deg",
                    Value = ComfortRules.AngularSizeDegrees(smaller, distance),
                    Limit = ComfortRules.MinTargetDegrees,
                    Note = $"{behaviour.GetType().Name}, {smaller * 1000f:F0} mm at {distance:F2} m.",
                });
            }
        }

        private static void ScanLocomotion(AuditReport report)
        {
            HashSet<LocomotionKind> kinds = new();
            foreach (MonoBehaviour behaviour in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
            {
                if (behaviour == null)
                    continue;

                string typeName = behaviour.GetType().Name;
                if (!ComfortRules.TryClassifyLocomotion(typeName, out LocomotionKind kind))
                    continue;

                kinds.Add(kind);
                if (!report.LocomotionFound.Contains(typeName))
                    report.LocomotionFound.Add(typeName);
            }

            foreach (string rule in ComfortRules.CheckLocomotion(kinds))
                report.Hits.Add(new AuditHit { Rule = rule, Note = "Locomotion components found: " + string.Join(", ", report.LocomotionFound) });
        }

        private static void ScanCameraAuthority(AuditReport report, Transform cameraTransform)
        {
            for (Transform current = cameraTransform; current != null; current = current.parent)
            {
                if (current.GetComponent<Animator>() != null || current.GetComponent<Animation>() != null)
                    report.Hits.Add(new AuditHit { Rule = "camera-authority", ObjectPath = PathOf(current), Note = "Animator or Animation on the camera or its rig." });

                foreach (MonoBehaviour behaviour in current.GetComponents<MonoBehaviour>())
                    if (behaviour != null && ComfortRules.IsCameraMover(behaviour.GetType().Name))
                        report.Hits.Add(new AuditHit { Rule = "camera-authority", ObjectPath = PathOf(current), Note = behaviour.GetType().Name + " moves the camera." });
            }
        }

        private static bool HasPoke(GameObject root)
        {
            foreach (MonoBehaviour behaviour in root.GetComponentsInChildren<MonoBehaviour>(true))
                if (behaviour != null && ComfortRules.IsPoke(behaviour.GetType().Name))
                    return true;

            return false;
        }

        private static float EdgeGap(Rect a, Rect b)
        {
            float dx = Mathf.Max(0f, Mathf.Max(a.xMin - b.xMax, b.xMin - a.xMax));
            float dy = Mathf.Max(0f, Mathf.Max(a.yMin - b.yMax, b.yMin - a.yMax));
            return Mathf.Sqrt(dx * dx + dy * dy);
        }

        private static string PathOf(Transform transform)
        {
            string path = transform.name;
            for (Transform parent = transform.parent; parent != null; parent = parent.parent)
                path = parent.name + "/" + path;

            return path;
        }
    }
}
