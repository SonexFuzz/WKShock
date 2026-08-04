using HarmonyLib;
using UnityEngine;
using PiShockLibrary.Enums;

namespace WKShock.HarmonyPatches
{
    [HarmonyPatch(typeof(ENT_Player))]
    public class PlayerDamagePatch
    {
        [HarmonyPatch("Damage")]
        [HarmonyPrefix]
        public static void Prefix(float ___health, out float __state)
        {
            __state = ___health;
        }

        [HarmonyPatch("Damage")]
        [HarmonyPostfix]
        public static void Postfix(ENT_Player __instance, bool __result, float ___health, float __state)
        {
            if (WKShockPlugin.PiShock == null || WKShockPlugin.PiShock.Controller == null) return;
            if (!WKShockPlugin.PiShock.ModEnabled.Value) return;
            
            float healthLost = __state - ___health;
            
            if (healthLost <= 0f) return;
            
            if (___health <= 0f || __result == true) return;

            Debug.Log($"Player hit for {healthLost} damage.");

            if (WKShockPlugin.PiShock.EnableShock.Value)
            {
                WKShockPlugin.PiShock.Controller.OperatePiShock(
                    WKShockPlugin.PiShock.ShockIntensity.Value, 
                    WKShockPlugin.PiShock.ShockDuration.Value, 
                    PiShockOperations.Shock
                );
            }

            if (WKShockPlugin.PiShock.EnableVibrate.Value)
            {
                WKShockPlugin.PiShock.Controller.OperatePiShock(
                    WKShockPlugin.PiShock.VibrateIntensity.Value, 
                    WKShockPlugin.PiShock.VibrateDuration.Value, 
                    PiShockOperations.Vibrate
                );
            }
        }
    }
}