using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.Mono;
using Coatsink.Common;
using Rewired;
using UnityEngine;

namespace TiempoRapido
{
    [BepInPlugin("alepev.tiemporapido", "Tiempo Rapido", "1.5.0")]
    public class Plugin : BaseUnityPlugin
    {
        private const float Minimo = 1f;
        private const float Turbo = 24f;
        private const float SegundosVisible = 2.5f;
        private const float SegundosAparicion = 0.18f;
        private const float StickActivar = 0.6f;
        private const float StickSoltar = 0.35f;
        private const float FactorFrenado = 4f;
        private const float SegundosPorCuadroMaximo = 0.05f;

        private ConfigEntry<KeyCode> _teclaMas;
        private ConfigEntry<KeyCode> _teclaMenos;
        private ConfigEntry<KeyCode> _teclaAlternar;
        private ConfigEntry<bool> _mando;
        private ConfigEntry<float> _maximo;
        private ConfigEntry<float> _paso;
        private ConfigEntry<float> _suavizado;

        private ConfigEntry<float> _espera;
        private ConfigEntry<float> _pasosPorSegundo;
        private ConfigEntry<NombreTema> _tema;
        private readonly Barra _barra = new Barra();

        private float _aplicada = Minimo;
        private float _deltaMaximoOriginal;
        private float _ultimaElegida;
        private float _sentidoPresionado;
        private float _proximoPaso;
        private float _alfa;
        private bool _stickActivo;
        private float _visibleHasta;
        private bool _arrastrando;

        public float Objetivo { get; private set; } = Minimo;

        private void Awake()
        {
            _teclaMas = Config.Bind("Teclas", "Acelerar", KeyCode.Period, "Aumenta la velocidad. Mantener para subir de forma continua.");
            _teclaMenos = Config.Bind("Teclas", "Frenar", KeyCode.Comma, "Reduce la velocidad. Mantener para bajar de forma continua.");
            _teclaAlternar = Config.Bind("Teclas", "Alternar", KeyCode.T, "Alterna entre 1x y la última velocidad elegida.");
            _mando = Config.Bind("Mando", "Activado", true, "Stick derecho arriba o abajo para ajustar; presionarlo para alternar.");
            _maximo = Config.Bind("Velocidad", "VelocidadMaxima", 12f, new ConfigDescription("Velocidad máxima. A 12x un día dura 20 segundos; a 24x, 10 segundos, con menos fluidez.", new AcceptableValueRange<float>(1.5f, 24f)));
            _paso = Config.Bind("Velocidad", "Incremento", 1f, new ConfigDescription("Cambio por cada pulsación.", new AcceptableValueRange<float>(0.1f, 5f)));
            _suavizado = Config.Bind("Velocidad", "Rampa", 5f, new ConfigDescription("Cuánto sube la velocidad por segundo hasta llegar a la elegida; al frenar es 4 veces más rápido.", new AcceptableValueRange<float>(0.5f, 20f)));
            _espera = Config.Bind("Mantener", "Espera", 0.6f, new ConfigDescription("Segundos que hay que mantener la tecla o el stick antes de que siga cambiando.", new AcceptableValueRange<float>(0.2f, 2f)));
            _pasosPorSegundo = Config.Bind("Mantener", "PasosPorSegundo", 3f, new ConfigDescription("Cuántos incrementos por segundo se aplican al mantener.", new AcceptableValueRange<float>(0.5f, 15f)));
            _tema = Config.Bind("Diseno", "Tema", NombreTema.Automatico, "Automatico usa el diseño del mapa en juego; los demás fijan uno.");
            _ultimaElegida = _maximo.Value;
            _deltaMaximoOriginal = Time.maximumDeltaTime;
            Logger.LogInfo("Listo.");
        }

        public void Elegir(float valor)
        {
            Objetivo = Mathf.Clamp(valor, Minimo, _maximo.Value);
            if (Objetivo > Minimo)
            {
                _ultimaElegida = Objetivo;
            }
            _visibleHasta = Time.unscaledTime + SegundosVisible;
        }

        public void Pulsar(float sentido)
        {
            float maximo = _maximo.Value;
            if (sentido > 0f && Objetivo >= maximo && maximo < Turbo)
            {
                Objetivo = Turbo;
                _visibleHasta = Time.unscaledTime + SegundosVisible;
            }
            else if (sentido < 0f && Objetivo > maximo)
            {
                Elegir(maximo);
            }
            else
            {
                Elegir(Objetivo + sentido * _paso.Value);
            }
        }

        public void Mantener(float sentido)
        {
            if (sentido > 0f && Objetivo >= _maximo.Value)
            {
                return;
            }
            Elegir(Objetivo + sentido * _paso.Value);
        }

        public void Avanzar(float direccion, float delta)
        {
            if (Mathf.Approximately(direccion, 0f))
            {
                _sentidoPresionado = 0f;
                return;
            }

            float sentido = Mathf.Sign(direccion);
            if (sentido != _sentidoPresionado)
            {
                _sentidoPresionado = sentido;
                _proximoPaso = _espera.Value;
                Pulsar(sentido);
                Logger.LogInfo($"Velocidad elegida: {Objetivo:0.0}x (actual {Time.timeScale:0.0}x)");
                return;
            }

            _visibleHasta = Time.unscaledTime + SegundosVisible;
            _proximoPaso -= delta;
            while (_proximoPaso <= 0f)
            {
                Mantener(sentido);
                _proximoPaso += 1f / _pasosPorSegundo.Value;
            }
        }

        private static Game JuegoActual()
        {
            Managers managers = SingletonMonoBehaviour<Managers>.Inst;
            return managers != null ? managers.game : null;
        }

        private static bool Disponible()
        {
            Game juego = JuegoActual();
            return juego != null && juego.state == Game.State.Playing && !NetworkBigBoss.IsOnline;
        }

        private void Update()
        {
            if (Disponible() && Time.timeScale > 0f)
            {
                LeerControles();
            }
            _alfa = Mathf.MoveTowards(_alfa, DebeVerse() ? 1f : 0f, Time.unscaledDeltaTime / SegundosAparicion);
        }

        private void LeerControles()
        {
            float direccion = 0f;
            bool alternar = Input.GetKeyDown(_teclaAlternar.Value);
            if (Input.GetKey(_teclaMas.Value)) direccion += 1f;
            if (Input.GetKey(_teclaMenos.Value)) direccion -= 1f;

            if (_mando.Value && ReInput.isReady)
            {
                float eje = 0f;
                foreach (Joystick joystick in ReInput.controllers.Joysticks)
                {
                    IGamepadTemplate plantilla = joystick.GetTemplate<IGamepadTemplate>();
                    if (plantilla == null) continue;
                    float valor = plantilla.rightStick.vertical.value;
                    if (Mathf.Abs(valor) > Mathf.Abs(eje)) eje = valor;
                    alternar |= plantilla.rightStick.press.justPressed;
                }
                _stickActivo = Mathf.Abs(eje) > (_stickActivo ? StickSoltar : StickActivar);
                if (_stickActivo) direccion += Mathf.Sign(eje);
            }

            if (alternar)
            {
                Elegir(Objetivo > Minimo ? Minimo : _ultimaElegida);
                Logger.LogInfo($"Velocidad elegida: {Objetivo:0.0}x (actual {Time.timeScale:0.0}x)");
                return;
            }

            Avanzar(direccion, Mathf.Min(Time.unscaledDeltaTime, 0.1f));
        }

        private void LateUpdate()
        {
            float actual = Time.timeScale;
            bool esNuestra = Mathf.Approximately(actual, _aplicada);

            if (!Disponible())
            {
                if (actual > Minimo)
                {
                    Time.timeScale = Minimo;
                }
                _aplicada = Minimo;
                AjustarDeltaMaximo();
                if (NetworkBigBoss.IsOnline)
                {
                    Objetivo = Minimo;
                }
                return;
            }

            if (!esNuestra && actual < Minimo)
            {
                return;
            }

            float delta = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            float ritmo = Objetivo < _aplicada ? _suavizado.Value * FactorFrenado : _suavizado.Value;
            _aplicada = Mathf.MoveTowards(_aplicada, Objetivo, ritmo * delta);
            if (!Mathf.Approximately(actual, _aplicada))
            {
                Time.timeScale = _aplicada;
            }
            AjustarDeltaMaximo();
        }

        private void AjustarDeltaMaximo()
        {
            float necesario = Mathf.Max(_deltaMaximoOriginal, _aplicada * SegundosPorCuadroMaximo);
            if (!Mathf.Approximately(Time.maximumDeltaTime, necesario))
            {
                Time.maximumDeltaTime = necesario;
            }
        }

        private void OnDestroy()
        {
            if (_aplicada > Minimo && Mathf.Approximately(Time.timeScale, _aplicada))
            {
                Time.timeScale = Minimo;
            }
            Time.maximumDeltaTime = _deltaMaximoOriginal;
            _barra.Liberar();
        }

        private bool DebeVerse()
        {
            return Disponible() && (Objetivo > Minimo || _aplicada > Minimo || _arrastrando || Time.unscaledTime < _visibleHasta);
        }

        private Tema TemaActual()
        {
            if (_tema.Value != NombreTema.Automatico)
            {
                return Tema.Obtener(_tema.Value);
            }
            BiomeHolder mapa = BiomeHolder.Inst;
            return Tema.Obtener(mapa != null ? (NombreTema)mapa.BiomeIndex : NombreTema.Base);
        }

        private void OnGUI()
        {
            if (_alfa <= 0f || !Disponible())
            {
                _arrastrando = false;
                return;
            }

            LeerRaton(Barra.Riel(), _maximo.Value - Minimo);
            if (Event.current.type == EventType.Repaint)
            {
                _barra.Dibujar(TemaActual(), Idioma.Obtener(Language.current.languageCode), Objetivo, _aplicada, Minimo, _maximo.Value, _paso.Value, _alfa);
            }
        }

        private void LeerRaton(Rect barra, float rango)
        {
            Event evento = Event.current;
            Rect zona = new Rect(barra.x - 10f, barra.y - 10f, barra.width + 20f, barra.height + 20f);
            if (evento.type == EventType.MouseDown && evento.button == 0 && zona.Contains(evento.mousePosition))
            {
                _arrastrando = true;
            }
            else if (evento.rawType == EventType.MouseUp)
            {
                _arrastrando = false;
            }

            if (_arrastrando && (evento.type == EventType.MouseDown || evento.type == EventType.MouseDrag))
            {
                float valor = Minimo + rango * Mathf.Clamp01((evento.mousePosition.x - barra.x) / barra.width);
                Elegir(Minimo + Mathf.Round((valor - Minimo) / _paso.Value) * _paso.Value);
                evento.Use();
            }
        }
    }
}
