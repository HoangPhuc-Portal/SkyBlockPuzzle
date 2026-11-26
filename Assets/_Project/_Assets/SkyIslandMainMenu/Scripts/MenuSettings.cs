using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using BlockBlast.Managers;
using BlockBlast.UI;

namespace BlockBlast.Menu
{
    // Uses the same preference keys, audio service and feedback as Gameplay, without its round dependencies.
    public sealed class MenuSettings : MonoBehaviour
    {
        public GameObject popup;
        public Button open, close, play;
        public Slider music, sfx;
        public Toggle haptic;
        ButtonFeedback feedback;
        bool popupOpen;
        bool playWasInteractable;

        public bool IsOpen => popup != null && popup.activeInHierarchy;

        void Awake()
        {
            feedback = open.GetComponent<ButtonFeedback>();
            feedback?.UseControlledFeedback();
            music.wholeNumbers = sfx.wholeNumbers = false;
            music.SetValueWithoutNotify(Mathf.Lerp(music.minValue, music.maxValue, Mathf.Clamp01(PlayerPrefs.GetFloat("UI.Music", .7f))));
            sfx.SetValueWithoutNotify(Mathf.Lerp(sfx.minValue, sfx.maxValue, Mathf.Clamp01(PlayerPrefs.GetFloat("UI.SFX", 1))));
            haptic.SetIsOnWithoutNotify(PlayerPrefs.GetInt("UI.Haptic", 1) != 0);
            popup.SetActive(false);
        }

        void OnEnable()
        {
            open.onClick.AddListener(Open);
            close.onClick.AddListener(Close);
            music.onValueChanged.AddListener(Music);
            sfx.onValueChanged.AddListener(Sfx);
            haptic.onValueChanged.AddListener(Haptic);
            SynchronizePopup();
        }

        public void Open()
        {
            if (!isActiveAndEnabled || IsOpen || !play.interactable)
            {
                return;
            }

            popup.SetActive(true);
            popup.transform.SetAsLastSibling();
            SynchronizePopup();
        }

        public void Close()
        {
            popup.SetActive(false);
            SynchronizePopup();
            PlayerPrefs.Save();
        }

        void SynchronizePopup()
        {
            bool visible = IsOpen;
            if (popupOpen == visible)
            {
                return;
            }

            popupOpen = visible;
            if (visible)
            {
                playWasInteractable = play.interactable;
                play.interactable = false;
            }
            else
            {
                play.interactable = playWasInteractable;
            }

            feedback?.SetExpanded(visible);
        }

        void Music(float value)
        {
            PlayerPrefs.SetFloat("UI.Music", music.normalizedValue);
            AudioManager.Instance?.SetMusicVolume(music.normalizedValue);
        }

        void Sfx(float value)
        {
            PlayerPrefs.SetFloat("UI.SFX", sfx.normalizedValue);
            AudioManager.Instance?.SetSfxVolume(sfx.normalizedValue);
        }

        void Haptic(bool value)
        {
            PlayerPrefs.SetInt("UI.Haptic", value ? 1 : 0);
            if (value)
            {
                Haptics.Pulse();
            }
        }

        void OnApplicationPause(bool paused)
        {
            if (paused)
            {
                PlayerPrefs.Save();
            }
        }

        void Update()
        {
            SynchronizePopup();
            if (IsOpen && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                Close();
            }
        }

        void OnDisable()
        {
            open.onClick.RemoveListener(Open);
            close.onClick.RemoveListener(Close);
            music.onValueChanged.RemoveListener(Music);
            sfx.onValueChanged.RemoveListener(Sfx);
            haptic.onValueChanged.RemoveListener(Haptic);
            Close();
            feedback?.ResetScale();
        }
    }
}
