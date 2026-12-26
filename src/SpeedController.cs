using BepInEx.Configuration;
using BepInEx.Logging;
using Coatsink.Common;
using Rewired;
using UnityEngine;

namespace KtcTimeControl
{
    public class SpeedController
    {
        private const float Minimum = 1f;
        private const float Turbo = 24f;
        private const float VisibleSeconds = 2.5f;
        private const float FadeSeconds = 0.18f;
        private const float StickPressThreshold = 0.6f;
        private const float StickReleaseThreshold = 0.35f;
        private const float BrakeFactor = 4f;
        private const float MaximumSecondsPerFrame = 0.05f;
        private const float ShareInterval = 0.1f;
        private const float ShareRepeat = 1f;

        private readonly ManualLogSource _log;
        private readonly ConfigEntry<KeyCode> _fasterKey;
        private readonly ConfigEntry<KeyCode> _slowerKey;
        private readonly ConfigEntry<KeyCode> _toggleKey;
        private readonly ConfigEntry<bool> _gamepad;
        private readonly ConfigEntry<float> _maximum;
        private readonly ConfigEntry<float> _step;
        private readonly ConfigEntry<float> _ramp;

        private readonly ConfigEntry<float> _holdDelay;
        private readonly ConfigEntry<float> _stepsPerSecond;
        private readonly ConfigEntry<ThemeName> _themeSetting;
        private readonly ConfigEntry<bool> _animatedSetting;
        private readonly ConfigEntry<bool> _online;
        private readonly SpeedBar _bar = new SpeedBar();

        private float _applied = Minimum;
        private readonly float _originalMaximumDelta;
        private float _lastChosen;
        private float _heldDirection;
        private float _nextStep;
        private float _alpha;
        private bool _stickActive;
        private float _visibleUntil;
        private bool _dragging;
        private bool _guestPresent;
        private float _shared = Minimum;
        private float _hostSpeed = Minimum;
        private float _shownHostSpeed = Minimum;
        private float _lastShare;
        private OnlineRow _row;
        private bool _rowFailed;

        public float Target { get; private set; } = Minimum;

        public SpeedController(ConfigFile config, ManualLogSource log)
        {
            _log = log;
            _fasterKey = config.Bind("Keys", "Faster", KeyCode.Period, "Raises the speed. Hold to keep raising it.");
            _slowerKey = config.Bind("Keys", "Slower", KeyCode.Comma, "Lowers the speed. Hold to keep lowering it.");
            _toggleKey = config.Bind("Keys", "Toggle", KeyCode.T, "Switches between 1x and the last chosen speed.");
            _gamepad = config.Bind("Gamepad", "Enabled", true, "Right stick up or down changes the speed; pressing it switches.");
            _maximum = config.Bind("Speed", "MaximumSpeed", 12f, new ConfigDescription("Top speed before the 24x jump. At 12x a day lasts 20 seconds; at 24x, 10 seconds and less smooth.", new AcceptableValueRange<float>(1.5f, 24f)));
            _online = config.Bind("Online", "Enabled", false, "Lets the host change the speed in online games. The game sends the speed to the guest.");
            _step = config.Bind("Speed", "Step", 1f, new ConfigDescription("Change per press.", new AcceptableValueRange<float>(0.1f, 5f)));
            _ramp = config.Bind("Speed", "Ramp", 5f, new ConfigDescription("How much the speed rises per second until it reaches the chosen one; slowing down is 4 times faster.", new AcceptableValueRange<float>(0.5f, 20f)));
            _holdDelay = config.Bind("Hold", "Delay", 0.6f, new ConfigDescription("Seconds to hold a key or the stick before the speed keeps changing.", new AcceptableValueRange<float>(0.2f, 2f)));
            _stepsPerSecond = config.Bind("Hold", "StepsPerSecond", 3f, new ConfigDescription("Steps applied per second while holding.", new AcceptableValueRange<float>(0.5f, 15f)));
            _themeSetting = config.Bind("Design", "Theme", ThemeName.Automatic, "Automatic uses the design of the current campaign; the others fix one.");
            _animatedSetting = config.Bind("Design", "Animated", true, "The design moves and changes as time speeds up. Set to false for a still design.");
            _lastChosen = _maximum.Value;
            _originalMaximumDelta = Time.maximumDeltaTime;
            _log.LogInfo("Ready.");
        }

        public void SetTarget(float value)
        {
            Target = Mathf.Clamp(value, Minimum, _maximum.Value);
            if (Target > Minimum)
            {
                _lastChosen = Target;
            }
            _visibleUntil = Time.unscaledTime + VisibleSeconds;
        }

        public void Press(float sign)
        {
            float maximum = _maximum.Value;
            if (sign > 0f && Target >= maximum && maximum < Turbo)
            {
                Target = Turbo;
                _visibleUntil = Time.unscaledTime + VisibleSeconds;
            }
            else if (sign < 0f && Target > maximum)
            {
                SetTarget(maximum);
            }
            else
            {
                SetTarget(Target + sign * _step.Value);
            }
        }

        public void Hold(float sign)
        {
            if (sign > 0f && Target >= _maximum.Value)
            {
                return;
            }
            SetTarget(Target + sign * _step.Value);
        }

        public void Advance(float direction, float delta)
        {
            if (Mathf.Approximately(direction, 0f))
            {
                _heldDirection = 0f;
                return;
            }

            float sign = Mathf.Sign(direction);
            if (sign != _heldDirection)
            {
                _heldDirection = sign;
                _nextStep = _holdDelay.Value;
                Press(sign);
                _log.LogInfo($"Chosen speed: {Target:0.0}x (current {Time.timeScale:0.0}x)");
                return;
            }

            _visibleUntil = Time.unscaledTime + VisibleSeconds;
            _nextStep -= delta;
            while (_nextStep <= 0f)
            {
                Hold(sign);
                _nextStep += 1f / _stepsPerSecond.Value;
            }
        }

        private static Game CurrentGame()
        {
            Managers managers = SingletonMonoBehaviour<Managers>.Inst;
            return managers != null ? managers.game : null;
        }

        private static bool IsInState(Game.State state)
        {
            Game game = CurrentGame();
            return game != null && game.state == state;
        }

        private static bool IsGuest()
        {
            return NetworkBigBoss.IsOnline && !NetworkBigBoss.HasWorldAuth;
        }

        private bool CanControl()
        {
            return IsInState(Game.State.Playing) && !IsGuest() && (!NetworkBigBoss.IsOnline || _online.Value);
        }

        private bool CanShow()
        {
            return CanControl() || (IsGuest() && IsInState(Game.State.NetworkClientPlaying));
        }

        public void Update()
        {
            if (CanControl() && Time.timeScale > 0f)
            {
                ReadControls();
            }
            _alpha = Mathf.MoveTowards(_alpha, ShouldShow() ? 1f : 0f, Time.unscaledDeltaTime / FadeSeconds);
        }

        private void ReadControls()
        {
            float direction = 0f;
            bool toggle = Input.GetKeyDown(_toggleKey.Value);
            if (Input.GetKey(_fasterKey.Value)) direction += 1f;
            if (Input.GetKey(_slowerKey.Value)) direction -= 1f;

            if (_gamepad.Value && ReInput.isReady)
            {
                float axis = 0f;
                var joysticks = ReInput.controllers.Joysticks;
                for (int i = 0; i < ReInput.controllers.joystickCount; i++)
                {
                    Joystick joystick = joysticks[i];
                    IGamepadTemplate template = joystick.GetTemplate<IGamepadTemplate>();
                    if (template == null) continue;
                    float value = template.rightStick.vertical.value;
                    if (Mathf.Abs(value) > Mathf.Abs(axis)) axis = value;
                    toggle |= template.rightStick.press.justPressed;
                }
                _stickActive = Mathf.Abs(axis) > (_stickActive ? StickReleaseThreshold : StickPressThreshold);
                if (_stickActive) direction += Mathf.Sign(axis);
            }

            if (toggle)
            {
                SetTarget(Target > Minimum ? Minimum : _lastChosen);
                _log.LogInfo($"Chosen speed: {Target:0.0}x (current {Time.timeScale:0.0}x)");
                return;
            }

            Advance(direction, Mathf.Min(Time.unscaledDeltaTime, 0.1f));
        }

        public void LateUpdate()
        {
            UpdateMenu();
            if (IsGuest())
            {
                FollowHost();
                return;
            }
            _hostSpeed = Minimum;
            _shownHostSpeed = Minimum;

            bool guestPresent = NetworkBigBoss.IsOnline && NetworkBigBoss.IsClientPresent;
            if (guestPresent && !_guestPresent)
            {
                Reset();
            }
            _guestPresent = guestPresent;
            ApplySpeed();
            ShareSpeed();
        }

        private void UpdateMenu()
        {
            Menu menu = SingletonMonoBehaviour<Menu>.Inst;
            if (menu == null || _rowFailed)
            {
                return;
            }

            if (_row == null || !_row.BelongsTo(menu))
            {
                try
                {
                    _row = new OnlineRow(menu, enabled => _online.Value = enabled);
                }
                catch (System.Exception error)
                {
                    _rowFailed = true;
                    _log.LogError($"The online option could not be added to the menu. Use the settings file instead. {error}");
                    return;
                }
            }

            if (_row.IsVisible)
            {
                _row.Refresh(_online.Value);
            }
        }

        private void Reset()
        {
            if (_applied > Minimum && Mathf.Approximately(Time.timeScale, _applied))
            {
                Time.timeScale = Minimum;
            }
            _applied = Minimum;
            Target = Minimum;
        }

        private void FollowHost()
        {
            Reset();
            _guestPresent = false;
            _shared = Minimum;

            float current = Time.timeScale;
            if (current >= Minimum && !Mathf.Approximately(current, _hostSpeed))
            {
                _hostSpeed = current;
                _visibleUntil = Time.unscaledTime + VisibleSeconds;
            }
            float delta = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            _shownHostSpeed = Mathf.MoveTowards(_shownHostSpeed, _hostSpeed, _ramp.Value * BrakeFactor * delta);
            AdjustMaximumDelta(current);
        }

        private void ShareSpeed()
        {
            float current = Time.timeScale;
            if (!_guestPresent || current < Minimum)
            {
                _shared = Minimum;
                return;
            }

            float elapsed = Time.unscaledTime - _lastShare;
            bool changed = !Mathf.Approximately(current, _shared);
            if ((changed && elapsed >= ShareInterval) || (current > Minimum && elapsed >= ShareRepeat))
            {
                SingletonMonoBehaviour<Managers>.Inst.world.SendTimescale();
                _shared = current;
                _lastShare = Time.unscaledTime;
            }
        }

        private void ApplySpeed()
        {
            float current = Time.timeScale;
            bool isOurs = Mathf.Approximately(current, _applied);

            if (!CanControl())
            {
                if (current > Minimum)
                {
                    Time.timeScale = Minimum;
                }
                _applied = Minimum;
                AdjustMaximumDelta(_applied);
                if (NetworkBigBoss.IsOnline && !_online.Value)
                {
                    Target = Minimum;
                }
                return;
            }

            if (!isOurs && current < Minimum)
            {
                return;
            }

            float delta = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            float rate = Target < _applied ? _ramp.Value * BrakeFactor : _ramp.Value;
            _applied = Mathf.MoveTowards(_applied, Target, rate * delta);
            if (!Mathf.Approximately(current, _applied))
            {
                Time.timeScale = _applied;
            }
            AdjustMaximumDelta(_applied);
        }

        private void AdjustMaximumDelta(float speed)
        {
            float needed = Mathf.Max(_originalMaximumDelta, speed * MaximumSecondsPerFrame);
            if (!Mathf.Approximately(Time.maximumDeltaTime, needed))
            {
                Time.maximumDeltaTime = needed;
            }
        }

        public void Release()
        {
            if (_applied > Minimum && Mathf.Approximately(Time.timeScale, _applied))
            {
                Time.timeScale = Minimum;
            }
            Time.maximumDeltaTime = _originalMaximumDelta;
            _bar.Release();
        }

        private bool ShouldShow()
        {
            return CanShow() && (Target > Minimum || _hostSpeed > Minimum || _applied > Minimum || _dragging || Time.unscaledTime < _visibleUntil);
        }

        private ThemeName CurrentTheme()
        {
            if (_themeSetting.Value != ThemeName.Automatic)
            {
                return _themeSetting.Value;
            }
            BiomeHolder biomes = BiomeHolder.Inst;
            return biomes != null ? (ThemeName)biomes.BiomeIndex : ThemeName.Base;
        }

        public void OnGUI()
        {
            if (_alpha <= 0f || !CanShow())
            {
                _dragging = false;
                return;
            }

            bool guest = IsGuest();
            if (guest)
            {
                _dragging = false;
            }
            else
            {
                ReadMouse(SpeedBar.Track(), _maximum.Value - Minimum);
            }
            if (Event.current.type == EventType.Repaint)
            {
                _bar.Draw(CurrentTheme(), BarLanguage.Get(Language.current.languageCode), _animatedSetting.Value, guest ? _hostSpeed : Target, guest ? _shownHostSpeed : _applied, Minimum, _maximum.Value, _step.Value, _alpha);
            }
        }

        private void ReadMouse(Rect barra, float range)
        {
            Event currentEvent = Event.current;
            Rect area = new Rect(barra.x - 10f, barra.y - 10f, barra.width + 20f, barra.height + 20f);
            if (currentEvent.type == EventType.MouseDown && currentEvent.button == 0 && area.Contains(currentEvent.mousePosition))
            {
                _dragging = true;
            }
            else if (currentEvent.rawType == EventType.MouseUp)
            {
                _dragging = false;
            }

            if (_dragging && (currentEvent.type == EventType.MouseDown || currentEvent.type == EventType.MouseDrag))
            {
                float value = Minimum + range * Mathf.Clamp01((currentEvent.mousePosition.x - barra.x) / barra.width);
                SetTarget(Minimum + Mathf.Round((value - Minimum) / _step.Value) * _step.Value);
                currentEvent.Use();
            }
        }
    }
}
