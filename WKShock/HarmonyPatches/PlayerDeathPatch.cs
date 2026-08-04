using HarmonyLib;
using UnityEngine;
using PiShockLibrary.Enums;

namespace WKShock.HarmonyPatches
{
    [HarmonyPatch(typeof(ENT_Player))]
    public class PlayerDeathPatch
    {
        [HarmonyPatch("Kill")]
        [HarmonyPrefix]
        public static void Prefix(bool ___dead, out bool __state)
        {
            __state = ___dead;
        }

        [HarmonyPatch("Kill")]
        [HarmonyPostfix]
        public static void Postfix(bool ___dead, bool __state)
        {
            if (WKShockPlugin.PiShock == null || WKShockPlugin.PiShock.Controller == null) return;
            if (!WKShockPlugin.PiShock.ModEnabled.Value) return;

            if (__state || !___dead) return;

            Debug.Log("Player died.");

            if (WKShockPlugin.PiShock.EnableDeathShock.Value)
            {
                WKShockPlugin.PiShock.Controller.OperatePiShock(
                    WKShockPlugin.PiShock.DeathShockIntensity.Value, 
                    WKShockPlugin.PiShock.DeathShockDuration.Value, 
                    PiShockOperations.Shock
                );
            }
            
            if (WKShockPlugin.PiShock.EnableDeathVibrate.Value)
            {
                WKShockPlugin.PiShock.Controller.OperatePiShock(
                    WKShockPlugin.PiShock.DeathVibrateIntensity.Value,
                    WKShockPlugin.PiShock.DeathVibrateDuration.Value,
                    PiShockOperations.Vibrate
                    );
            }
        }
    }
}