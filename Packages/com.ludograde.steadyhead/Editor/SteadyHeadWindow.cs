using System.IO;
using UnityEditor;
using UnityEngine;

namespace LudoGrade.SteadyHead.Editor
{
    /// <summary>Window > Analysis > SteadyHead: scan the open XR scene and export the report for the agent skill.</summary>
    public sealed class SteadyHeadWindow : EditorWindow
    {
        private Camera _camera;
        private AuditReport _report;
        private Vector2 _scroll;

        [MenuItem("Window/Analysis/SteadyHead")]
        public static void Open() => GetWindow<SteadyHeadWindow>("SteadyHead");

        private void OnGUI()
        {
            EditorGUILayout.LabelField("XR comfort audit", EditorStyles.boldLabel);
            _camera = (Camera)EditorGUILayout.ObjectField("XR camera", _camera, typeof(Camera), true);

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Scan open scene"))
                {
                    if (_camera == null)
                        _camera = SceneAuditor.FindXRCamera();
                    _report = SceneAuditor.Scan(_camera);
                }

                using (new EditorGUI.DisabledScope(_report == null))
                {
                    if (GUILayout.Button("Export report"))
                        Debug.Log("[SteadyHead] Report written to " + Path.GetFullPath(SceneAuditor.WriteReport(_report)));
                }
            }

            if (_report == null)
                return;

            EditorGUILayout.Space();
            EditorGUILayout.LabelField($"{_report.Hits.Count} issue(s), {_report.CanvasesScanned} canvas(es), {_report.TargetsScanned} target(s)", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("Locomotion found", _report.LocomotionFound.Count == 0 ? "none" : string.Join(", ", _report.LocomotionFound));

            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            foreach (AuditHit hit in _report.Hits)
                EditorGUILayout.HelpBox($"{hit.Rule}: {hit.ObjectPath}\n{hit.Measure} {hit.Value:F3} (limit {hit.Limit:F3}) {hit.Note}", MessageType.Warning);
            EditorGUILayout.EndScrollView();
        }
    }
}
