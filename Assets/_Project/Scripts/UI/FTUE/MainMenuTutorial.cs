using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace BlockBlast.UI.FTUE
{
    public sealed class MainMenuTutorial : MonoBehaviour
    {
        public CanvasGroup overlay, letter;
        public RectTransform hand;
        public TMP_Text prompt;
        public Button continueButton, skipButton, playButton;
        public PlaySceneLoader loader;
        public Selectable[] menuControls;
        public Canvas playCanvas;
        public Behaviour menuPresentation;
        readonly Dictionary<Selectable, bool> previous = new Dictionary<Selectable, bool>();
        TutorialStage stage;
        bool active, busy, presentationEnabled, previousOverride;
        int previousOrder;
        Vector3 playScale;
        Coroutine transition;
        float clock;

        IEnumerator Start()
        {
            overlay.gameObject.SetActive(false);
            yield return null;
            if (overlay == null || letter == null || playButton == null || loader == null || playCanvas == null)
                yield break;
            stage = TutorialProgress.Load();
            if (stage >= TutorialStage.MainMenuComplete) yield break;
            Begin(stage == TutorialStage.PlaySpotlight);
        }
        void OnEnable()
        {
            continueButton.onClick.AddListener(Continue);
            skipButton.onClick.AddListener(Skip);
            loader.PlayAccepted += PlayAccepted;
        }
        void OnDisable()
        {
            continueButton.onClick.RemoveListener(Continue);
            skipButton.onClick.RemoveListener(Skip);
            loader.PlayAccepted -= PlayAccepted;
            Cleanup();
        }
        void Begin(bool spotlight)
        {
            active = true;
            previous.Clear();
            foreach (var control in menuControls)
            {
                if (control == null) continue;
                previous[control] = control.interactable;
                control.interactable = false;
            }
            playScale = playButton.transform.localScale;
            presentationEnabled = menuPresentation != null && menuPresentation.enabled;
            if (menuPresentation != null) menuPresentation.enabled = false;
            previousOverride = playCanvas.overrideSorting;
            previousOrder = playCanvas.sortingOrder;
            overlay.gameObject.SetActive(true);
            overlay.blocksRaycasts = overlay.interactable = true;
            if (spotlight) ShowSpotlight();
            else
            {
                stage = TutorialStage.Welcome;
                TutorialProgress.Save(stage);
                hand.gameObject.SetActive(false);
                prompt.gameObject.SetActive(false);
                letter.gameObject.SetActive(true);
                transition = StartCoroutine(ShowLetter());
            }
        }
        IEnumerator ShowLetter()
        {
            busy = true;
            continueButton.interactable = false;
            yield return UITween.RunRealtime(.3f, t =>
            {
                overlay.alpha = t;
                letter.alpha = t;
                letter.transform.localScale = Vector3.one * Mathf.Lerp(.92f, 1, UITween.Quad(t));
            });
            busy = false;
            continueButton.interactable = true;
            transition = null;
        }
        public void Continue()
        {
            if (!active || busy || stage != TutorialStage.Welcome) return;
            busy = true;
            continueButton.interactable = false;
            transition = StartCoroutine(CloseLetter());
        }
        IEnumerator CloseLetter()
        {
            yield return UITween.RunRealtime(.18f, t =>
            {
                letter.alpha = 1 - t;
                letter.transform.localScale = Vector3.one * Mathf.Lerp(1, .92f, t);
            });
            ShowSpotlight();
            transition = null;
        }
        void ShowSpotlight()
        {
            stage = TutorialStage.PlaySpotlight;
            TutorialProgress.Save(stage);
            busy = false;
            letter.gameObject.SetActive(false);
            overlay.alpha = 1;
            playButton.interactable = true;
            playCanvas.overrideSorting = true;
            playCanvas.sortingOrder = overlay.GetComponent<Canvas>().sortingOrder + 1;
            UpdateSpotlightVisuals();
            hand.gameObject.SetActive(true);
            prompt.gameObject.SetActive(true);
        }
        void Update()
        {
            if (!active) return;
            clock += Time.unscaledDeltaTime;
            if (stage == TutorialStage.Welcome && !busy)
            {
                var text = continueButton.GetComponentInChildren<TMP_Text>();
                if (text != null) text.alpha = .65f + .35f * (.5f + .5f * Mathf.Sin(clock * 3));
            }
            if (stage != TutorialStage.PlaySpotlight) return;
            UpdateSpotlightVisuals();
        }

        void UpdateSpotlightVisuals()
        {
            var rect = (RectTransform)playButton.transform;
            var canvas = playButton.GetComponentInParent<Canvas>().rootCanvas;
            var camera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            float tap = .5f + .5f * Mathf.Sin(clock * 3);
            playButton.transform.localScale = playScale * (1 + .025f * tap);
            var overlayRect = (RectTransform)hand.parent;
            Vector2 touch = rect.rect.min + Vector2.Scale(rect.rect.size, new Vector2(.72f, .36f));
            var touchScreen = RectTransformUtility.WorldToScreenPoint(camera, rect.TransformPoint(touch));
            RectTransformUtility.ScreenPointToLocalPointInRectangle(overlayRect, touchScreen, camera, out Vector2 touchLocal);
            hand.anchoredPosition = touchLocal + Vector2.down * Mathf.Lerp(14, 0, tap);
            hand.localScale = Vector3.one * Mathf.Lerp(.9f, 1, tap);

            var center = RectTransformUtility.WorldToScreenPoint(camera, rect.TransformPoint(rect.rect.center));
            RectTransformUtility.ScreenPointToLocalPointInRectangle(overlayRect, center, camera, out Vector2 centerLocal);
            prompt.rectTransform.anchoredPosition = centerLocal + Vector2.up * 180;
        }
        void PlayAccepted()
        {
            if (!active || stage != TutorialStage.PlaySpotlight) return;
            TutorialProgress.Save(TutorialStage.MainMenuComplete);
            Cleanup();
        }
        public void Skip()
        {
            if (!active) return;
            TutorialProgress.Save(TutorialStage.Skipped);
            Cleanup();
        }
        void Cleanup()
        {
            if (!active) return;
            active = false;
            if (transition != null) StopCoroutine(transition);
            transition = null;
            foreach (var pair in previous) if (pair.Key != null) pair.Key.interactable = pair.Value;
            previous.Clear();
            playButton.transform.localScale = playScale;
            playCanvas.overrideSorting = previousOverride;
            playCanvas.sortingOrder = previousOrder;
            if (menuPresentation != null) menuPresentation.enabled = presentationEnabled;
            overlay.blocksRaycasts = overlay.interactable = false;
            overlay.gameObject.SetActive(false);
        }
    }
}
