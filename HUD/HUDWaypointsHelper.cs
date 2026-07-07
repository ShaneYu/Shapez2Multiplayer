using System;
using HarmonyLib;
using Unity.Core.View;

namespace Shapez2Multiplayer.UI
{
    public static class HUDWaypointsHelper
    {
        /// <summary>
        /// Delegate signature matching: private void JumpToWaypointInternal(IPlayerWaypoint waypoint, bool storePosition = true)
        /// Note: The first parameter acts as the instance pointer ('this') for the target object.
        /// </summary>
        public delegate void JumpToWaypointInternalDelegate(HUDWaypoints instance, IPlayerWaypoint waypoint,
            bool storePosition);

        /// <summary>
        /// Directly executes the private JumpToWaypointInternal method within HUDWaypoints.
        /// </summary>
        public static JumpToWaypointInternalDelegate InvokeJumpToWaypointInternal { get; private set; }

        /// <summary>
        /// Directly reads or writes the private Viewport backing field on a HUDWaypoints instance.
        /// </summary>
        public static AccessTools.FieldRef<HUDWaypoints, Viewport> ViewportField { get; private set; }

        /// <summary>
        /// Reflected binding setup. Call this once inside your main mod initialization/Awake method.
        /// </summary>
        /// <param name="harmony">Your mod's active Harmony instance.</param>
        public static void Initialize(Harmony harmony)
        {
            if (harmony == null)
            {
                throw new ArgumentNullException(nameof(harmony),
                    "Harmony instance cannot be null when initializing HUDWaypointsHelper.");
            }

            try
            {
                // Locate the private JumpToWaypointInternal method via signature types
                var targetMethod = AccessTools.Method(
                    typeof(HUDWaypoints),
                    "JumpToWaypointInternal",
                    new Type[] { typeof(IPlayerWaypoint), typeof(bool) }
                );

                if (targetMethod != null)
                {
                    // Create a high-performance open instance delegate link
                    InvokeJumpToWaypointInternal =
                        AccessTools.MethodDelegate<JumpToWaypointInternalDelegate>(targetMethod);
                }
                else
                {
                    UnityEngine.Debug.LogError(
                        "[HUDWaypointsHelper] Critical Error: Could not locate private method 'JumpToWaypointInternal' in HUDWaypoints assembly.");
                }

                // Bind a high-performance ref accessor to the private 'Viewport' field
                ViewportField = AccessTools.FieldRefAccess<HUDWaypoints, Viewport>("Viewport");
                if (ViewportField == null)
                {
                    UnityEngine.Debug.LogError(
                        "[HUDWaypointsHelper] Critical Error: Could not locate private field 'Viewport' inside HUDWaypoints.");
                }
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogError(
                    $"[HUDWaypointsHelper] Reflection binding failed critically: {ex.Message}\n{ex.StackTrace}");
            }
        }
    }
}