using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace LudoGrade.SteadyHead.Editor
{
    public static class SteadyHeadInfo
    {
        public const string Tool = "SteadyHead";
        public const string Version = "0.1.0";
        public const string DefaultFolder = "SteadyHeadReports";
    }

    /// <summary>One measured rule breach in the scene.</summary>
    public sealed class AuditHit
    {
        public string Rule = string.Empty;
        public string ObjectPath = string.Empty;
        public string Measure = string.Empty;
        public float Value;
        public float Limit;
        public string Note = string.Empty;
    }

    /// <summary>The scan result: rule breaches, the locomotion and comfort components found, and the camera used.</summary>
    public sealed class AuditReport
    {
        public string Scene = string.Empty;
        public string Camera = string.Empty;
        public readonly List<AuditHit> Hits = new();
        public readonly List<string> LocomotionFound = new();
        public int CanvasesScanned;
        public int TargetsScanned;

        public string ToJson()
        {
            StringBuilder json = new();
            json.Append("{\n");
            Field(json, "tool", SteadyHeadInfo.Tool, 1);
            Field(json, "version", SteadyHeadInfo.Version, 1);
            Field(json, "scene", Scene, 1);
            Field(json, "camera", Camera, 1);
            json.Append("  \"canvasesScanned\": ").Append(CanvasesScanned.ToString(CultureInfo.InvariantCulture)).Append(",\n");
            json.Append("  \"targetsScanned\": ").Append(TargetsScanned.ToString(CultureInfo.InvariantCulture)).Append(",\n");
            json.Append("  \"locomotionFound\": [");
            for (int i = 0; i < LocomotionFound.Count; i++)
                json.Append(i == 0 ? "" : ", ").Append(Quote(LocomotionFound[i]));
            json.Append("],\n  \"hits\": [");

            for (int i = 0; i < Hits.Count; i++)
            {
                AuditHit hit = Hits[i];
                json.Append(i == 0 ? "\n" : ",\n").Append("    {\n");
                Field(json, "rule", hit.Rule, 3);
                Field(json, "object", hit.ObjectPath, 3);
                Field(json, "measure", hit.Measure, 3);
                json.Append("      \"value\": ").Append(Round(hit.Value)).Append(",\n");
                json.Append("      \"limit\": ").Append(Round(hit.Limit)).Append(",\n");
                json.Append("      \"note\": ").Append(Quote(hit.Note)).Append('\n');
                json.Append("    }");
            }

            json.Append(Hits.Count > 0 ? "\n  ]\n" : "]\n").Append('}');
            return json.ToString();
        }

        private static string Round(float value) => System.Math.Round(value, 4).ToString(CultureInfo.InvariantCulture);

        private static void Field(StringBuilder json, string name, string value, int depth) =>
            json.Append(new string(' ', depth * 2)).Append(Quote(name)).Append(": ").Append(Quote(value)).Append(",\n");

        public static string Quote(string value)
        {
            StringBuilder quoted = new("\"");
            foreach (char c in value ?? string.Empty)
            {
                if (c == '"' || c == '\\')
                    quoted.Append('\\').Append(c);
                else if (c < ' ')
                    quoted.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                else
                    quoted.Append(c);
            }

            return quoted.Append('"').ToString();
        }
    }
}
