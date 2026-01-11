using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Tankard.Controllers;

namespace Tankard
{
    [BepInPlugin("com.tankard.tankardapi", "Tankard", "1.0.0")]
    [BepInProcess("TavernKeeper.exe")]
    public class TankardPlugin : BasePlugin
    {
        public const float SINGLETON_TIMEOUT = 3f;

        public static TankardPlugin Instance;
        public new static BepInEx.Logging.ManualLogSource Log;

        private static TankardAchievementController _achievements;
        public static TankardAchievementController Achievements
        {
            get
            {
                if (_achievements == null)
                {
                    float endTime = UnityEngine.Time.time + SINGLETON_TIMEOUT;
                    while (UnityEngine.Time.time < endTime)
                    {
                        var achievementController = FetchSingletonController<Gh.Tk.AchievementController>();
                        if (achievementController != null)
                        {
                            _achievements = new TankardAchievementController(achievementController);
                            break;
                        }
                    }
                }
                return _achievements;
            }
        }

        private static TankardAudioController _audio;
        public static TankardAudioController Audio
        {
            get
            {
                if (_audio == null)
                {
                    float endTime = UnityEngine.Time.time + SINGLETON_TIMEOUT;
                    while (UnityEngine.Time.time < endTime)
                    {
                        var audioController = FetchSingletonController<Gh.AudioController>();
                        if (audioController != null)
                        {
                            _audio = new TankardAudioController(audioController);
                            break;
                        }
                    }
                }
                return _audio;
            }
        }

        private static TankardBuildController _build;
        public static TankardBuildController Build
        {
            get
            {
                if (_build == null)
                {
                    float endTime = UnityEngine.Time.time + SINGLETON_TIMEOUT;
                    while (UnityEngine.Time.time < endTime)
                    {
                        var buildController = FetchSingletonController<Gh.Tk.BuildController>();
                        if (buildController != null)
                        {
                            _build = new TankardBuildController(buildController);
                            break;
                        }
                    }
                }
                return _build;
            }
        }

        private static TankardCollectibleCardController _collectibleCards;
        public static TankardCollectibleCardController CollectibleCards
        {
            get
            {
                if (_collectibleCards == null)
                {
                    float endTime = UnityEngine.Time.time + SINGLETON_TIMEOUT;
                    while (UnityEngine.Time.time < endTime)
                    {
                        var collectibleCardController = FetchSingletonController<Gh.Tk.CollectibleCardController>();
                        if (collectibleCardController != null)
                        {
                            _collectibleCards = new TankardCollectibleCardController(collectibleCardController);
                            break;
                        }
                    }
                }
                return _collectibleCards;
            }
        }

        private static TankardCursorController _cursor;
        public static TankardCursorController Cursor
        {
            get
            {
                if (_cursor == null)
                {
                    float endTime = UnityEngine.Time.time + SINGLETON_TIMEOUT;
                    while (UnityEngine.Time.time < endTime)
                    {
                        var cursorController = FetchSingletonController<Gh.Tk.CursorController>();
                        if (cursorController != null)
                        {
                            _cursor = new TankardCursorController(cursorController);
                            break;
                        }
                    }
                }
                return _cursor;
            }
        }

        private static TankardDiscordController _discord;
        public static TankardDiscordController Discord
        {
            get
            {
                if (_discord == null)
                {
                    float endTime = UnityEngine.Time.time + SINGLETON_TIMEOUT;
                    while (UnityEngine.Time.time < endTime)
                    {
                        var discordController = FetchSingletonController<Gh.Tk.DiscordController>();
                        if (discordController != null)
                        {
                            _discord = new TankardDiscordController(discordController);
                            break;
                        }
                    }
                }
                return _discord;
            }
        }

        private static TankardEconomyController _economy;
        public static TankardEconomyController Economy
        {
            get
            {
                if (_economy == null)
                {
                    float endTime = UnityEngine.Time.time + SINGLETON_TIMEOUT;
                    while (UnityEngine.Time.time < endTime)
                    {
                        var economyController = FetchSingletonController<Gh.Tk.EconomyController>();
                        if (economyController != null)
                        {
                            _economy = new TankardEconomyController(economyController);
                            break;
                        }
                    }
                }
                return _economy;
            }
        }

        private static TankardEnvironmentLightingController _environmentLighting;
        public static TankardEnvironmentLightingController EnvironmentLighting
        {
            get
            {
                if (_environmentLighting == null)
                {
                    float endTime = UnityEngine.Time.time + SINGLETON_TIMEOUT;
                    while (UnityEngine.Time.time < endTime)
                    {
                        var environmentLightingController = FetchSingletonController<Gh.Tk.EnvironmentLightingController>();
                        if (environmentLightingController != null)
                        {
                            _environmentLighting = new TankardEnvironmentLightingController(environmentLightingController);
                            break;
                        }
                    }
                }
                return _environmentLighting;
            }
        }

        private static TankardEventCameraController _eventCamera;
        public static TankardEventCameraController EventCameraController
        {
            get
            {
                if (_eventCamera == null)
                {
                    float endTime = UnityEngine.Time.time + SINGLETON_TIMEOUT;
                    while (UnityEngine.Time.time < endTime)
                    {
                        var eventCameraController = FetchSingletonController<Gh.Tk.EventCameraController>();
                        if (eventCameraController != null)
                        {
                            _eventCamera = new TankardEventCameraController(eventCameraController);
                            break;
                        }
                    }
                }
                return _eventCamera;
            }
        }

        private static TankardGameController _game;
        public static TankardGameController Game
        {
            get
            {
                if (_game == null)
                {
                    float endTime = UnityEngine.Time.time + SINGLETON_TIMEOUT;
                    while (UnityEngine.Time.time < endTime)
                    {
                        var gameController = FetchSingletonController<Gh.Tk.GameController>();
                        if (gameController != null)
                        {
                            _game = new TankardGameController(gameController);
                            break;
                        }
                    }
                }
                return _game;
            }
        }

        private static TankardInputController _input;
        public static TankardInputController Input
        {
            get
            {
                if (_input == null)
                {
                    float endTime = UnityEngine.Time.time + SINGLETON_TIMEOUT;
                    while (UnityEngine.Time.time < endTime)
                    {
                        var inputController = FetchSingletonController<Gh.InputController>();
                        if (inputController != null)
                        {
                            _input = new TankardInputController(inputController);
                            break;
                        }
                    }
                }
                return _input;
            }
        }

        private static TankardLoanController _loan;
        public static TankardLoanController Loan
        {
            get
            {
                if (_loan == null)
                {
                    float endTime = UnityEngine.Time.time + SINGLETON_TIMEOUT;
                    while (UnityEngine.Time.time < endTime)
                    {
                        var loanController = FetchSingletonController<Gh.Tk.LoanController>();
                        if (loanController != null)
                        {
                            _loan = new TankardLoanController(loanController);
                            break;
                        }
                    }
                }
                return _loan;
            }
        }

        private static TankardPrefabController _prefab;
        public static TankardPrefabController Prefab
        {
            get
            {
                if (_prefab == null)
                {
                    float endTime = UnityEngine.Time.time + SINGLETON_TIMEOUT;
                    while (UnityEngine.Time.time < endTime)
                    {
                        var prefabController = FetchSingletonController<Gh.Tk.PrefabController>();
                        if (prefabController != null)
                        {
                            _prefab = new TankardPrefabController(prefabController);
                            break;
                        }
                    }
                }
                return _prefab;
            }
        }

        private static TankardRoutesController _routes;
        public static TankardRoutesController Routes
        {
            get
            {
                if (_routes == null)
                {
                    float endTime = UnityEngine.Time.time + SINGLETON_TIMEOUT;
                    while (UnityEngine.Time.time < endTime)
                    {
                        var routesController = FetchSingletonController<Gh.Tk.RoutesController>();
                        if (routesController != null)
                        {
                            _routes = new TankardRoutesController(routesController);
                            break;
                        }
                    }
                }
                return _routes;
            }
        }

        private static TankardStyleController _style;
        public static TankardStyleController Style
        {
            get
            {
                if (_style == null)
                {
                    float endTime = UnityEngine.Time.time + SINGLETON_TIMEOUT;
                    while (UnityEngine.Time.time < endTime)
                    {
                        var styleController = FetchSingletonController<Gh.Tk.StyleController>();
                        if (styleController != null)
                        {
                            _style = new TankardStyleController(styleController);
                            break;
                        }
                    }
                }
                return _style;
            }
        }

        private static TankardUIController _ui;
        public static TankardUIController UI
        {
            get
            {
                if (_ui == null)
                {
                    float endTime = UnityEngine.Time.time + SINGLETON_TIMEOUT;
                    while (UnityEngine.Time.time < endTime)
                    {
                        var uiController = FetchSingletonController<Gh.Tk.UIController>();
                        if (uiController != null)
                        {
                            _ui = new TankardUIController(uiController);
                            break;
                        }
                    }
                }
                return _ui;
            }
        }

        private static TankardUIDecorationController _uiDecoration;
        public static TankardUIDecorationController UIDecoration
        {
            get
            {
                if (_uiDecoration == null)
                {
                    float endTime = UnityEngine.Time.time + SINGLETON_TIMEOUT;
                    while (UnityEngine.Time.time < endTime)
                    {
                        var uiDecorationController = FetchSingletonController<Gh.Tk.UIDecorationController>();
                        if (uiDecorationController != null)
                        {
                            _uiDecoration = new TankardUIDecorationController(uiDecorationController);
                            break;
                        }
                    }
                }
                return _uiDecoration;
            }
        }
        
        private static TankardWorldmapController _worldmap;
        public static TankardWorldmapController Worldmap
        {
            get
            {
                if (_worldmap == null)
                {
                    float endTime = UnityEngine.Time.time + SINGLETON_TIMEOUT;
                    while (UnityEngine.Time.time < endTime)
                    {
                        var worldmapController = FetchSingletonController<Gh.Tk.WorldmapController>();
                        if (worldmapController != null)
                        {
                            _worldmap = new TankardWorldmapController(worldmapController);
                            break;
                        }
                    }
                }
                return _worldmap;
            }
        }

        private static Singleton FetchSingletonController<Singleton>() where Singleton : Gh.SingletonMonoBehaviour<Singleton>
        {
            return Gh.SingletonMonoBehaviour<Singleton>.Instance;
        }

        public override void Load()
        {
            Instance = this;
            Log = base.Log;

            Harmony.CreateAndPatchAll(typeof(Hooks));

            Log.LogInfo("The Tankard API is ready!");
        }
    }
}