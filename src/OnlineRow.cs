using System;
using System.Collections.Generic;
#if !IL2CPP
using System.Reflection;
#endif
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace KtcTimeControl
{
    public class OnlineRow
    {
        private const float ScreenMargin = 6f;
        private const string English = "ONLINE SPEED";

        private static readonly Dictionary<string, string> Labels = new Dictionary<string, string>
        {
            ["es"] = "VELOCIDAD ONLINE",
            ["fr"] = "VITESSE EN LIGNE",
            ["de"] = "ONLINE-TEMPO",
            ["it"] = "VELOCITÀ ONLINE",
            ["pt"] = "VELOCIDADE ONLINE",
            ["ru"] = "СКОРОСТЬ ОНЛАЙН",
            ["jp"] = "オンライン速度",
            ["ko"] = "온라인 속도",
            ["zh"] = "多人速度"
        };

        private readonly Menu _menu;
        private readonly RectTransform _overlay;
        private readonly RectTransform _panel;
        private readonly RectTransform _list;
        private readonly Toggle _toggle;
        private readonly LocalizedText _label;
        private readonly LocalizedText _value;
        private float _height;
        private string _language;

        public OnlineRow(Menu menu, Action<bool> setEnabled)
        {
            _menu = menu;
            _overlay = OptionsPanel(menu).GetComponent<RectTransform>();
            _panel = _overlay.Find("Options Panel").GetComponent<RectTransform>();
            _list = _panel.Find("Options").GetComponent<RectTransform>();

            Toggle fullScreen = _list.Find("Full Screen").GetComponent<Toggle>();
            Toggle tutorials = _list.Find("Tutorials").GetComponent<Toggle>();
            GameObject row = UnityEngine.Object.Instantiate(fullScreen.gameObject, _list, false);
            try
            {
                row.name = "KTC Online Speed";
                row.transform.SetSiblingIndex(tutorials.transform.GetSiblingIndex());
                _toggle = row.GetComponent<Toggle>();
                _toggle.onValueChanged = new Toggle.ToggleEvent();
                _toggle.onValueChanged.AddListener(ToUnity(enabled => { _menu.buttonPressSound.Play(); setEnabled(enabled); }));
                _label = row.transform.Find("Label").GetComponent<LocalizedText>();
                _value = row.transform.Find("ToggleControls/Current").GetComponent<LocalizedText>();
                Link(tutorials);
            }
            catch
            {
                UnityEngine.Object.Destroy(row);
                throw;
            }
        }

        public bool IsVisible => _overlay != null && _overlay.gameObject.activeInHierarchy;

        public bool BelongsTo(Menu menu)
        {
            return _menu == menu && _toggle != null;
        }

        public void Refresh(bool enabled)
        {
            Resize();
            Texts texts = Language.current;
            if (texts.languageName != _language)
            {
                _language = texts.languageName;
                _label.SetText(texts.languageCode != null && Labels.TryGetValue(texts.languageCode, out string label) ? label : English, true);
            }
            _toggle.SetIsOnWithoutNotify(enabled);
            _value.SetKey(enabled ? "menuToggleOn" : "menuToggleOff");
        }

        private void Resize()
        {
            float current = _panel.sizeDelta.y;
            if (Mathf.Approximately(current, _height))
            {
                return;
            }
            float rows = _list.childCount;
            _height = Mathf.Max(current, Mathf.Min(current * rows / (rows - 1f), _overlay.rect.height - 2f * ScreenMargin));
            _panel.sizeDelta = new Vector2(_panel.sizeDelta.x, _height);
        }

        private void Link(Toggle below)
        {
            Navigation own = below.navigation;
            own.selectOnDown = below;
            own.selectOnLeft = null;
            own.selectOnRight = null;
            _toggle.navigation = own;

            foreach (Selectable item in _list.GetComponentsInChildren<Selectable>(true))
            {
                Navigation navigation = item.navigation;
                if (item != _toggle && navigation.selectOnDown == below)
                {
                    navigation.selectOnDown = _toggle;
                    item.navigation = navigation;
                }
            }

            Navigation next = below.navigation;
            next.selectOnUp = _toggle;
            below.navigation = next;
        }

        private static UnityAction<bool> ToUnity(Action<bool> action)
        {
#if IL2CPP
            return action;
#else
            return new UnityAction<bool>(action);
#endif
        }

        private static CanvasGroup OptionsPanel(Menu menu)
        {
#if IL2CPP
            return menu.optionsPanel;
#else
            FieldInfo field = typeof(Menu).GetField("optionsPanel", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            return (CanvasGroup)field.GetValue(menu);
#endif
        }
    }
}
