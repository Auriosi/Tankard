using System;

using Gh;

namespace Tankard
{
    public static class Events
    {
        public delegate void GameLoadedHandler(SaveLoadManager manager);

        public static event GameLoadedHandler OnGameLoaded;

        internal static void FireGameLoaded(SaveLoadManager manager)
        {
            TankardPlugin.Log.LogInfo("Firing OnGameLoaded event.");
            OnGameLoaded?.Invoke(manager);
        }
    }
}