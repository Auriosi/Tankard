using Gh;
using HarmonyLib;

namespace Tankard
{
    public static class Hooks
    {
        [HarmonyPatch(typeof(SaveLoadManager), "set_IsLoading")]
        [HarmonyPostfix]
        public static void OnIsLoadingChanged(bool value, SaveLoadManager __instance)
        {
            if (value == false)
            {
                TankardPlugin.Log.LogInfo("Detected game load completion, firing OnGameLoaded event.");
                Events.FireGameLoaded(__instance);
            }
        }
    }
}