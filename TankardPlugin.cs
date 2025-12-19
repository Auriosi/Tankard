using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Gh;

namespace Tankard
{
    [BepInPlugin("com.tankard.tankardapi", "Tankard", "1.0.0")]
    [BepInProcess("TavernKeeper.exe")]
    public class TankardPlugin : BasePlugin
    {
        public static TankardPlugin Instance;
        public new static BepInEx.Logging.ManualLogSource Log;

        public override void Load()
        {
            Instance = this;
            Log = base.Log;

            Harmony.CreateAndPatchAll(typeof(Hooks));

            Log.LogInfo("The Tankard API is ready!");
        }
    }
}