using BepInEx;
using UnityEngine;
#if IL2CPP
using BepInEx.Unity.IL2CPP;
#else
using BepInEx.Unity.Mono;
#endif

namespace KtcTimeControl
{
#if IL2CPP
    [BepInPlugin(Id, Name, Version)]
    public class Plugin : BasePlugin
    {
        public const string Id = "onaaj.ktctimecontrol";
        public const string Name = "KTC Time Control";
        public const string Version = "1.0.0";

        internal static SpeedController Controller { get; private set; }

        public override void Load()
        {
            Controller = new SpeedController(Config, Log);
            AddComponent<Runner>();
        }
    }

    public class Runner : MonoBehaviour
    {
        public Runner(System.IntPtr pointer) : base(pointer)
        {
        }

        private void Update()
        {
            Plugin.Controller.Update();
        }

        private void LateUpdate()
        {
            Plugin.Controller.LateUpdate();
        }

        private void OnGUI()
        {
            Plugin.Controller.OnGUI();
        }

        private void OnDestroy()
        {
            Plugin.Controller.Release();
        }
    }
#else
    [BepInPlugin(Id, Name, Version)]
    public class Plugin : BaseUnityPlugin
    {
        public const string Id = "onaaj.ktctimecontrol";
        public const string Name = "KTC Time Control";
        public const string Version = "1.0.0";

        private SpeedController _controller;

        private void Awake()
        {
            _controller = new SpeedController(Config, Logger);
        }

        private void Update()
        {
            _controller.Update();
        }

        private void LateUpdate()
        {
            _controller.LateUpdate();
        }

        private void OnGUI()
        {
            _controller.OnGUI();
        }

        private void OnDestroy()
        {
            _controller.Release();
        }
    }
#endif
}
