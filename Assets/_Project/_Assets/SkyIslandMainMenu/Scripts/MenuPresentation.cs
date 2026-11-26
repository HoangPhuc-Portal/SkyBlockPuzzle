using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using BlockBlast.Mascot;

namespace BlockBlast.Menu
{
    public sealed class MenuPresentation : MonoBehaviour
    {
        public enum EffectQuality
        {
            Low, Medium, High
        }
        public EffectQuality quality = EffectQuality.Medium;
        public RectTransform composition, playArt, dragon, explorer;
        public Animator explorerAnimator;
        public DragonMascot dragonIdle;
        public MenuDragonAnimation dragonAnimation;
        public Button settings;
        public CanvasGroup fade;
        public Image[] motes, smoke, leaves, mist;
        public Image island;
        [SerializeField] Vector2 smokeOrigin = new Vector2(349, 452);

        Vector3 playScale, dragonScale;
        Vector2 dragonPosition;
        Quaternion dragonRotation;
        float clock;
        bool reacting;
        bool settingsWasInteractable;
        bool dragonIdleWasEnabled;
        static readonly int Depart = Animator.StringToHash("ExplorerDepart");
        static readonly int Idle = Animator.StringToHash("ExplorerIdle");

        public bool IsReacting => reacting;
        public float AnimationTime => clock;

        void Awake()
        {
            dragonIdleWasEnabled = dragonIdle != null && dragonIdle.enabled;
            if (playArt != null)
            {
                playScale = playArt.localScale;
            }

            if (dragon != null)
            {
                dragonScale = dragon.localScale;
                dragonPosition = dragon.anchoredPosition;
                dragonRotation = dragon.localRotation;
            }
        }

        void OnEnable()
        {
            clock = 0;
            reacting = false;
            if (fade != null)
            {
                fade.alpha = 0;
            }
        }

        void Update()
        {
            clock += Mathf.Min(Time.unscaledDeltaTime, .1f);
            if (!reacting && playArt != null)
            {
                playArt.localScale = playScale * (1 + .012f * Mathf.Sin(clock * Mathf.PI * 2 / 3));
            }

            int level = (int)quality;
            for (int i = 0; motes != null && i < motes.Length; i++)
            {
                var mote = motes[i];
                if (mote == null || !mote.gameObject.activeInHierarchy)
                {
                    continue;
                }

                mote.enabled = i < 6 + level * 6;
                float phase = Mathf.Repeat(clock / (4.5f + i * .11f) + i * .618f, 1);
                float x = -360 + (i * 137 % 720), y = -360 + (i * 71 % 550);
                if (reacting && dragon != null && dragon.gameObject.activeInHierarchy && i < 8)
                {
                    x = dragon.anchoredPosition.x + Mathf.Sin(i * 2.4f) * 60;
                    y = dragon.anchoredPosition.y + 90;
                }

                mote.rectTransform.anchoredPosition = new Vector2(x + 18 * Mathf.Sin(clock + i), y + phase * 70);
                mote.color = new Color(i % 2 == 0 ? .5f : 1, 1, .8f, Mathf.Sin(phase * Mathf.PI) * .7f);
            }

            for (int i = 0; smoke != null && i < smoke.Length; i++)
            {
                var puff = smoke[i];
                if (puff == null || !puff.gameObject.activeInHierarchy)
                {
                    continue;
                }

                float phase = Mathf.Repeat(clock / 7 + i / 3f, 1);
                puff.enabled = level > 0;
                puff.rectTransform.anchoredPosition = smokeOrigin + new Vector2(phase * 25, phase * 90);
                puff.rectTransform.localScale = Vector3.one * (.4f + phase);
                puff.color = new Color(1, 1, 1, Mathf.Sin(phase * Mathf.PI) * .17f);
            }

            for (int i = 0; leaves != null && i < leaves.Length; i++)
            {
                var leaf = leaves[i];
                if (leaf == null || !leaf.gameObject.activeInHierarchy)
                {
                    continue;
                }

                float phase = Mathf.Repeat(clock / (12 + i * 2) + i * .31f, 1);
                leaf.enabled = i < level + 1;
                leaf.rectTransform.anchoredPosition = new Vector2(Mathf.Lerp(-530, 530, phase), -190 - i * 100 + 35 * Mathf.Sin(phase * 8));
                leaf.rectTransform.localRotation = Quaternion.Euler(0, 0, phase * 250);
                leaf.color = new Color(1, 1, 1, Mathf.Sin(phase * Mathf.PI) * .75f);
            }

            for (int i = 0; mist != null && i < mist.Length; i++)
            {
                var puff = mist[i];
                if (puff == null || !puff.gameObject.activeInHierarchy)
                {
                    continue;
                }

                float phase = Mathf.Repeat(clock / 3.8f + i * .25f, 1);
                puff.enabled = i < 2 + level;
                puff.rectTransform.anchoredPosition = new Vector2((i - 1.5f) * 38 + phase * 12, -710 + phase * 30);
                puff.rectTransform.localScale = Vector3.one * (.65f + phase * .6f);
                puff.color = new Color(.8f, 1, 1, Mathf.Sin(phase * Mathf.PI) * .3f);
            }
        }

        // Characters are optional: the current artwork already includes them.
        public IEnumerator PlayReaction()
        {
            if (reacting)
            {
                yield break;
            }

            reacting = true;
            if (settings != null)
            {
                settingsWasInteractable = settings.interactable;
                settings.interactable = false;
            }

            if (dragonIdle != null)
            {
                dragonIdleWasEnabled = dragonIdle.enabled;
                dragonIdle.enabled = false;
            }

            if (dragonAnimation != null && dragonAnimation.isActiveAndEnabled)
            {
                dragonAnimation.PlayReaction();
            }

            PlayExplorer(Depart);
            float elapsed = 0;
            while (elapsed < 1.6f)
            {
                elapsed += Time.unscaledDeltaTime;
                float progress = Mathf.Clamp01(elapsed / .2f);
                if (playArt != null)
                {
                    playArt.localScale = playScale * (1 - .08f * Mathf.Sin(progress * Mathf.PI));
                }

                if (dragon != null && dragon.gameObject.activeInHierarchy)
                {
                    float fly = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.7f, 1.3f, elapsed));
                    dragon.anchoredPosition = dragonPosition + new Vector2(-24 * fly, 140 * fly);
                    dragon.localRotation = dragonRotation * Quaternion.Euler(0, 0, 5 * Mathf.Sin(fly * Mathf.PI));
                    dragon.localScale = dragonScale * (1 + .025f * Mathf.Sin(elapsed * 6));
                }

                if (fade != null)
                {
                    fade.alpha = Mathf.InverseLerp(1.3f, 1.6f, elapsed);
                }

                yield return null;
            }

            if (playArt != null)
            {
                playArt.localScale = playScale;
            }
        }

        void PlayExplorer(int state)
        {
            if (explorerAnimator != null && explorerAnimator.isActiveAndEnabled &&
                explorerAnimator.runtimeAnimatorController != null && explorerAnimator.HasState(0, state))
            {
                explorerAnimator.Play(state, 0, 0);
            }
        }

        public void Restore()
        {
            if (reacting && settings != null)
            {
                settings.interactable = settingsWasInteractable;
            }

            reacting = false;
            if (fade != null)
            {
                fade.alpha = 0;
            }

            if (playArt != null)
            {
                playArt.localScale = playScale;
            }

            if (dragon != null)
            {
                dragon.anchoredPosition = dragonPosition;
                dragon.localScale = dragonScale;
                dragon.localRotation = dragonRotation;
            }

            if (dragonAnimation != null && dragonAnimation.isActiveAndEnabled)
            {
                dragonAnimation.ResetIdle();
            }
            else if (dragonIdle != null)
            {
                dragonIdle.enabled = dragonIdleWasEnabled;
            }

            PlayExplorer(Idle);
        }

        void OnDisable()
        {
            StopAllCoroutines();
            Restore();
        }
    }
}
