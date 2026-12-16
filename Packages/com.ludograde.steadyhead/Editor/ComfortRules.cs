using System;
using System.Collections.Generic;

namespace LudoGrade.SteadyHead.Editor
{
    public enum LocomotionKind
    {
        ContinuousMove,
        ContinuousTurn,
        SnapTurn,
        Teleport,
        Vignette,
    }

    /// <summary>
    /// The measurable rules from Meta's Horizon OS design guidelines (see skills/steadyhead/references). Pure logic, no
    /// Unity calls, so every threshold is unit tested.
    /// </summary>
    public static class ComfortRules
    {
        public const float TouchMaxMetres = 0.46f;
        public const float DeadBandMinMetres = 0.5f;
        public const float DeadBandMaxMetres = 0.8f;
        public const float FarMinMetres = 0.8f;
        public const float FarMaxMetres = 3f;
        public const float MinTargetDegrees = 2.5f;
        public const float MinSpacingMetres = 0.012f;
        public const float RunningSpeed = 2.8f;

        /// <summary>The angle in degrees an object of this size subtends at this distance.</summary>
        public static float AngularSizeDegrees(float sizeMetres, float distanceMetres)
        {
            if (sizeMetres <= 0f)
                return 0f;

            if (distanceMetres <= 0f)
                return 180f;

            return (float)(2.0 * Math.Atan(sizeMetres / (2.0 * distanceMetres)) * 180.0 / Math.PI);
        }

        /// <summary>The rule ids a world-space UI panel at this distance breaks, given whether it is meant for direct touch.</summary>
        public static List<string> CheckUiDistance(float distanceMetres, bool directTouch)
        {
            List<string> broken = new();

            if (distanceMetres > DeadBandMinMetres && distanceMetres < DeadBandMaxMetres)
                broken.Add("ui-dead-band");

            if (directTouch)
            {
                if (distanceMetres > TouchMaxMetres && !broken.Contains("ui-dead-band"))
                    broken.Add("ui-distance-touch");
            }
            else if ((distanceMetres < FarMinMetres && !broken.Contains("ui-dead-band")) || distanceMetres > FarMaxMetres)
            {
                broken.Add("ui-distance-far");
            }

            return broken;
        }

        public static bool TargetTooSmall(float smallerSideMetres, float distanceMetres) =>
            AngularSizeDegrees(smallerSideMetres, distanceMetres) < MinTargetDegrees;

        /// <summary>The comfort rule ids broken by the set of locomotion components present.</summary>
        public static List<string> CheckLocomotion(ICollection<LocomotionKind> present)
        {
            List<string> broken = new();
            bool continuousMove = present.Contains(LocomotionKind.ContinuousMove);
            bool continuousTurn = present.Contains(LocomotionKind.ContinuousTurn);

            if ((continuousMove || continuousTurn) && !present.Contains(LocomotionKind.Teleport))
                broken.Add("loco-options");

            if (continuousTurn && !present.Contains(LocomotionKind.SnapTurn))
                broken.Add("smooth-turn-opt-in");

            if (continuousMove && !present.Contains(LocomotionKind.Vignette))
                broken.Add("vignette");

            return broken;
        }

        private static readonly (string fragment, LocomotionKind kind)[] LocomotionNames =
        {
            ("ContinuousMoveProvider", LocomotionKind.ContinuousMove),
            ("DynamicMoveProvider", LocomotionKind.ContinuousMove),
            ("FirstPersonLocomotor", LocomotionKind.ContinuousMove),
            ("ContinuousTurnProvider", LocomotionKind.ContinuousTurn),
            ("SnapTurnProvider", LocomotionKind.SnapTurn),
            ("TeleportationProvider", LocomotionKind.Teleport),
            ("TeleportInteractor", LocomotionKind.Teleport),
            ("TunnelingVignette", LocomotionKind.Vignette),
            ("Vignette", LocomotionKind.Vignette),
        };

        /// <summary>
        /// Maps a component type name from the XR Interaction Toolkit or Meta Interaction SDK to a locomotion kind, by name,
        /// so the package needs neither SDK as a dependency.
        /// </summary>
        public static bool TryClassifyLocomotion(string typeName, out LocomotionKind kind)
        {
            kind = default;
            if (string.IsNullOrEmpty(typeName))
                return false;

            foreach ((string fragment, LocomotionKind candidate) in LocomotionNames)
            {
                if (typeName.IndexOf(fragment, StringComparison.Ordinal) < 0)
                    continue;

                kind = candidate;
                return true;
            }

            return false;
        }

        /// <summary>True for component names that move a camera without the player: shakes and bobs.</summary>
        public static bool IsCameraMover(string typeName) =>
            !string.IsNullOrEmpty(typeName)
            && (typeName.IndexOf("Shake", StringComparison.OrdinalIgnoreCase) >= 0
                || typeName.IndexOf("HeadBob", StringComparison.OrdinalIgnoreCase) >= 0
                || typeName.IndexOf("CameraBob", StringComparison.OrdinalIgnoreCase) >= 0);

        /// <summary>True for interactable component names from the XR Interaction Toolkit or Meta Interaction SDK.</summary>
        public static bool IsInteractable(string typeName) =>
            !string.IsNullOrEmpty(typeName)
            && (typeName.EndsWith("Interactable", StringComparison.Ordinal) || typeName == "Grabbable");

        /// <summary>True when an interactable is meant for direct touch (poke) rather than ray.</summary>
        public static bool IsPoke(string typeName) =>
            !string.IsNullOrEmpty(typeName) && typeName.IndexOf("Poke", StringComparison.Ordinal) >= 0;
    }
}
