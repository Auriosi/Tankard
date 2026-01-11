using HarmonyLib;

namespace Tankard
{
    public static class Hooks
    {
        // General Events

        [HarmonyPatch(typeof(Gh.Tk.GameBooter), "OnFinishedBooting")]
        [HarmonyPrefix]
        public static void BeforeGameBooted()
        {
            TankardPlugin.Log.LogDebug("Game has finished booting.");
            Events.InvokeBeforeGameBooted();
        }

        [HarmonyPatch(typeof(Gh.Tk.GameBooter), "OnFinishedBooting")]
        [HarmonyPostfix]
        public static void AfterGameBooted()
        {
            TankardPlugin.Log.LogDebug("Game has finished booting.");
            Events.InvokeAfterGameBooted();
        }

        [Obsolete("Unimplemented", true)]
        public static void OnSettingsChanged()
        {
            throw new NotImplementedException();
        }

        // Main Menu Events

        [Obsolete("Unimplemented", true)]
        public static void OnEnterMainMenu()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void OnEnterSubMainMenu()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void OnExitSubMainMenu()
        {
            throw new NotImplementedException();
        }

        // In Game Events

        // Level

        [Obsolete("Unimplemented", true)]
        public static void OnLevelLoaded()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void OnLevelBegin()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void OnLevelQuit()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void OnLevelSettingsChanged()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void OnTimeScaleChanged()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void OnEnterPauseMenu()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void OnExitPauseMenu()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void OnCashChanged()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void OnRatingChanged()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void OnSubRatingChanged()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void OnEventScheduled()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void BeforeEventTriggered()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void OnEventTriggered()
        {
            throw new NotImplementedException();
        }

        // Actors

        [Obsolete("Unimplemented", true)]
        public static void BeforePatronSpawned()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void OnPatronSpawned()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void BeforeStaffSpawned()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void OnStaffSpawned()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void BeforeJobAssigned()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void OnJobAssigned()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void BeforeJobCompleted()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void OnJobCompleted()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void BeforeJobFailed()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void OnJobFailed()
        {
            throw new NotImplementedException();
        }

        // Items

        [Obsolete("Unimplemented", true)]
        public static void BeforeItemSpawn()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void OnItemSpawn()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void BeforeItemPickedUp()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void OnItemPickedUp()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void BeforeItemDropped()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void OnItemDropped()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void BeforeItemUsed()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void OnItemUsed()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void BeforeItemEnterInventory()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void OnItemEnterInventory()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void BeforeItemExitInventory()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void OnItemExitInventory()
        {
            throw new NotImplementedException();
        }

        // Build Mode

        [Obsolete("Unimplemented", true)]
        public static void OnEnterBuildMode()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void OnExitBuildMode()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void OnPlaceObject()
        {
            throw new NotImplementedException();
        }

        [Obsolete("Unimplemented", true)]
        public static void OnRemoveObject()
        {
            throw new NotImplementedException();
        }

        /*
        [HarmonyPatch(typeof(Gh.SaveLoadManager), "set_IsLoading")]
        [HarmonyPostfix]
        public static void OnIsLoadingChanged(bool value, Gh.SaveLoadManager __instance)
        {
            if (value == false)
            {
                TankardPlugin.Log.LogInfo("Detected game load completion.");
                Events.FireGameLoaded(__instance);
            }
        }
        */
    }
}