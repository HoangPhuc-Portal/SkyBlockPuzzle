using System.Collections;
using BlockBlast.Core;
using BlockBlast.Data;
using BlockBlast.Grid;
using BlockBlast.Managers;
using BlockBlast.Shape;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlockBlast.UI.FTUE
{
    // Reserve the first hand before TrayManager.Start decides whether to spawn it.
    [DefaultExecutionOrder(-40)]
    public sealed class GameplayTutorialController : MonoBehaviour
    {
        private const int DemoRow = 3;
        private const int DemoColumn = 0;
        private const int SecondColumn = 3;
        private const int ThirdColumn = 5;
        private const string PlayerTurn = "Your turn! Drag a block onto the board.";

        [SerializeField] private GridBoard board;
        [SerializeField] private TrayManager tray;
        [SerializeField] private GameManager manager;
        [SerializeField] private SettingsPanel settings;
        [SerializeField] private ShapeData lineTwo, lineThree;
        [SerializeField] private Image backdrop;
        [SerializeField] private CanvasGroup paper, hand;
        [SerializeField] private Button gotIt, skip;
        [SerializeField] private TMP_Text prompt;
        [SerializeField] private Image[] guideCells;
        [SerializeField] private Image secondMarker, thirdMarker;
        [SerializeField, Min(.1f)] private float dragSeconds = 1.35f;
        [SerializeField, Min(0)] private float reminderAfter = 5f;
        [SerializeField, Min(0)] private float showHandAfter = 9f;
        [SerializeField, Min(.1f)] private float celebrationSeconds = 1.5f;

        private Coroutine sequence;
        private DraggableShape demoPiece, second, third;
        private bool reserved, rulesOpen, sampleSpawned, demoPlaced, practicing, pendingCelebration;
        private float idleSeconds, celebrateUntil;
        private Canvas uiCanvas;

        private IEnumerator Start()
        {
            var stage = TutorialProgress.Load();
            if (!HasReferences())
            {
                Debug.LogWarning("Gameplay tutorial references are incomplete.", this);
                yield break;
            }

            uiCanvas = GetComponentInParent<Canvas>().rootCanvas;
            HideVisuals();
            gotIt.onClick.AddListener(GotIt);
            skip.onClick.AddListener(Skip);
            pendingCelebration = stage == TutorialStage.PlayerTurn || stage == TutorialStage.GameplayTutorialCompleted;
            if (!TutorialProgress.ShouldStartGameplay(stage) || manager.IsInputLocked ||
                manager.CurrentScore != 0 || !board.IsEmpty())
            {
                yield break;
            }

            reserved = manager.TutorialInputLocked = true;
            yield return null;
            if (!reserved)
            {
                yield break;
            }

            if (stage == TutorialStage.PreparingTutorialBlocks || stage == TutorialStage.AutoDragDemo)
            {
                SetBlocker(0);
                sequence = StartCoroutine(Demonstrate());
            }
            else
            {
                TutorialProgress.Save(TutorialStage.GameplayRules);
                rulesOpen = true;
                SetBlocker(0);
                paper.gameObject.SetActive(true);
                gotIt.interactable = false;
                sequence = StartCoroutine(OpenLetter());
            }
        }

        private bool HasReferences()
        {
            return board != null && tray != null && manager != null && lineTwo != null && lineThree != null &&
                backdrop != null && paper != null && hand != null && gotIt != null && skip != null && prompt != null &&
                secondMarker != null && thirdMarker != null &&
                GetComponentInParent<Canvas>() != null && guideCells != null && guideCells.Length == 5 &&
                System.Array.TrueForAll(guideCells, cell => cell != null);
        }

        private void OnEnable()
        {
            GameEvents.OnCellsCleared += OnCellsCleared;
            GameEvents.OnGameOver += StopPractice;
            GameEvents.OnBoardReset += OnBoardReset;
            if (tray != null)
            {
                tray.HandChanged += OnHandChanged;
            }
        }

        private void OnDisable()
        {
            GameEvents.OnCellsCleared -= OnCellsCleared;
            GameEvents.OnGameOver -= StopPractice;
            GameEvents.OnBoardReset -= OnBoardReset;
            if (tray != null)
            {
                tray.HandChanged -= OnHandChanged;
            }

            if (gotIt != null)
            {
                gotIt.onClick.RemoveListener(GotIt);
            }

            if (skip != null)
            {
                skip.onClick.RemoveListener(Skip);
            }

            StopSequence();
            if (demoPiece != null)
            {
                demoPiece.CancelTutorialDrag();
            }
            ReleaseReservation();
            practicing = pendingCelebration = false;
            if (uiCanvas != null)
            {
                HideVisuals();
            }
        }

        private IEnumerator OpenLetter()
        {
            yield return UITween.RunRealtime(.27f, t =>
            {
                paper.alpha = t;
                paper.transform.localScale = Vector3.one * Mathf.Lerp(.93f, 1, UITween.Quad(t));
                SetBackdropAlpha(.64f * t);
            });
            gotIt.interactable = true;
            sequence = null;
        }

        private void GotIt()
        {
            if (!reserved || !rulesOpen || !gotIt.interactable)
            {
                return;
            }

            rulesOpen = gotIt.interactable = false;
            sequence = StartCoroutine(CloseLetterAndDemonstrate());
        }

        private IEnumerator CloseLetterAndDemonstrate()
        {
            TutorialProgress.Save(TutorialStage.PreparingTutorialBlocks);
            yield return UITween.RunRealtime(.17f, t =>
            {
                paper.alpha = 1 - t;
                paper.transform.localScale = Vector3.one * Mathf.Lerp(1, .93f, t);
                SetBackdropAlpha(.64f * (1 - t));
            });
            paper.gameObject.SetActive(false);
            yield return Demonstrate();
        }

        private IEnumerator Demonstrate()
        {
            // Keep the secondary action below the tray while all three blocks are visible.
            var skipRect = (RectTransform)skip.transform;
            skipRect.anchorMin = new Vector2(skipRect.anchorMin.x, .118f);
            skipRect.anchorMax = new Vector2(skipRect.anchorMax.x, .161f);

            TutorialProgress.Save(TutorialStage.PreparingTutorialBlocks);
            var two = HorizontalLine(lineTwo, 2);
            var three = HorizontalLine(lineThree, 3);
            if (two == null || three == null || Camera.main == null || !board.IsEmpty() ||
                !tray.SpawnTutorialHand(new[] { three, two, three }))
            {
                FallBackToNormalPlay();
                yield break;
            }

            sampleSpawned = true;
            demoPiece = tray.Pieces[0];
            second = tray.Pieces[1];
            third = tray.Pieces[2];
            yield return new WaitForSecondsRealtime(.2f);

            TutorialProgress.Save(TutorialStage.AutoDragDemo);
            Vector2 start = demoPiece.ScreenCenter;
            hand.alpha = 0;
            hand.gameObject.SetActive(true);
            yield return UITween.RunRealtime(.34f, t =>
            {
                hand.alpha = t;
                PlaceHand(start, Vector2.Lerp(new Vector2(64, -45), Vector2.zero, UITween.Quad(t)), 1);
            });
            yield return UITween.RunRealtime(.12f, t => PlaceHand(start, Vector2.zero, Mathf.Lerp(1, .86f, t)));

            if (!demoPiece.BeginTutorialDrag(start))
            {
                FallBackToNormalPlay();
                yield break;
            }

            yield return UITween.RunRealtime(dragSeconds, t =>
            {
                Vector2 end = demoPiece.TutorialDropPointer(DemoRow, DemoColumn);
                float eased = Mathf.SmoothStep(0, 1, t);
                Vector2 pointer = Vector2.Lerp(start, end, eased);
                pointer.x += Mathf.Sin(t * Mathf.PI) * (end.x - start.x) * .12f;
                demoPiece.MoveTutorialDrag(pointer);
                PlaceHand(pointer, Vector2.zero, Mathf.Lerp(.86f, 1, t));
            });

            demoPlaced = demoPiece.EndTutorialDrag(DemoRow, DemoColumn);
            demoPiece = null;
            if (!demoPlaced)
            {
                FallBackToNormalPlay();
                yield break;
            }

            yield return UITween.RunRealtime(.22f, t => hand.alpha = 1 - t);
            hand.gameObject.SetActive(false);
            HideBlocker();
            ReleaseReservation();
            // From PlayerTurn onward the demo is finished, even if the app closes here.
            TutorialProgress.Save(TutorialStage.PlayerTurn);
            practicing = pendingCelebration = true;
            idleSeconds = 0;
            sequence = null;
        }

        private static ShapeRuntimeData HorizontalLine(ShapeData shape, int width)
        {
            foreach (var variant in shape.Variants())
            {
                if (variant.rows == 1 && variant.columns == width && variant.Cells.Count == width)
                {
                    return variant;
                }
            }

            return null;
        }

        private void Skip()
        {
            if (!reserved)
            {
                return;
            }

            StopSequence();
            TutorialProgress.Save(TutorialStage.Skipped);
            EndGuidedSetup();
        }

        private void FallBackToNormalPlay()
        {
            Debug.LogWarning("Gameplay tutorial could not place its demo. Starting a regular hand.", this);
            sequence = null;
            EndGuidedSetup();
        }

        private void StopSequence()
        {
            if (sequence != null)
            {
                StopCoroutine(sequence);
                sequence = null;
            }
        }

        private void EndGuidedSetup()
        {
            if (demoPiece != null)
            {
                demoPiece.CancelTutorialDrag();
                demoPiece = null;
            }

            rulesOpen = false;
            HideVisuals();
            if (!demoPlaced && sampleSpawned)
            {
                tray.ClearHand();
            }

            ReleaseReservation();
            if (!demoPlaced)
            {
                tray.SpawnNewHand();
            }
        }

        private void ReleaseReservation()
        {
            if (reserved)
            {
                reserved = false;
                if (manager != null)
                {
                    manager.TutorialInputLocked = false;
                }
            }
        }

        private void Update()
        {
            if (celebrateUntil > 0)
            {
                if (Time.unscaledTime >= celebrateUntil)
                {
                    StopPractice();
                }
                else
                {
                    prompt.transform.parent.gameObject.SetActive(settings == null || !settings.IsOpen);
                    PositionPrompt();
                }

                return;
            }

            if (!practicing)
            {
                return;
            }

            if (manager.IsInputLocked || (settings != null && settings.IsOpen) ||
                (second != null && second.IsPlayerDragging) || (third != null && third.IsPlayerDragging))
            {
                idleSeconds = 0;
                HidePracticeVisuals();
                return;
            }

            idleSeconds += Time.unscaledDeltaTime;
            SetPrompt(idleSeconds >= reminderAfter ? "Fill a row or column to clear it!" : PlayerTurn);
            bool hasSecond = StillInSlot(second, 1);
            bool hasThird = StillInSlot(third, 2);
            UpdateTrayMarker(secondMarker, hasSecond ? second : null);
            UpdateTrayMarker(thirdMarker, hasThird ? third : null);
            bool showTargets = SegmentMatches(DemoColumn, 3, true) &&
                SegmentMatches(SecondColumn, 2, !hasSecond) && SegmentMatches(ThirdColumn, 3, !hasThird);
            for (int index = 0; index < guideCells.Length; index++)
            {
                bool show = showTargets && (index < 2 ? hasSecond : hasThird);
                var guide = guideCells[index];
                guide.gameObject.SetActive(show);
                if (show)
                {
                    PositionGuide(guide, SecondColumn + index);
                }
            }

            var target = hasSecond ? second : hasThird ? third : null;
            bool showHand = target != null && idleSeconds >= showHandAfter;
            hand.gameObject.SetActive(showHand);
            if (showHand)
            {
                float pulse = .5f + .5f * Mathf.Sin(Time.unscaledTime * 6);
                hand.alpha = .55f + .35f * pulse;
                PlaceHand(target.ScreenCenter, new Vector2(18, -14 - 12 * pulse), .86f);
            }
        }

        private bool SegmentMatches(int firstColumn, int width, bool occupied)
        {
            for (int column = firstColumn; column < firstColumn + width; column++)
            {
                if (board.Model.Occupied(DemoRow, column) != occupied)
                {
                    return false;
                }
            }

            return true;
        }

        private bool StillInSlot(DraggableShape piece, int slot) =>
            piece != null && tray.Pieces.Count > slot && tray.Pieces[slot] == piece;

        private void OnHandChanged()
        {
            if (!practicing)
            {
                return;
            }

            idleSeconds = 0;
            if (pendingCelebration && TutorialProgress.Load() == TutorialStage.PlayerTurn)
            {
                TutorialProgress.Save(TutorialStage.GameplayTutorialCompleted);
            }

            if (!StillInSlot(second, 1) && !StillInSlot(third, 2))
            {
                StopPractice();
            }
        }

        private void OnCellsCleared(GridBoard source, System.Collections.Generic.IReadOnlyList<ClearedCellInfo> cells)
        {
            if (!pendingCelebration || source != board || cells.Count == 0)
            {
                return;
            }

            pendingCelebration = false;
            TutorialProgress.Save(TutorialStage.FirstLineClearCelebrated);
            StopPractice();
            celebrateUntil = Time.unscaledTime + celebrationSeconds;
            SetPrompt("Great job! You cleared a line!");
        }

        private void OnBoardReset(GridBoard source)
        {
            if (source == board)
            {
                StopPractice();
            }
        }

        private void StopPractice()
        {
            practicing = false;
            celebrateUntil = 0;
            if (uiCanvas != null)
            {
                HidePracticeVisuals();
            }
        }

        private void HidePracticeVisuals()
        {
            hand.gameObject.SetActive(false);
            prompt.transform.parent.gameObject.SetActive(false);
            secondMarker.gameObject.SetActive(false);
            thirdMarker.gameObject.SetActive(false);
            foreach (var cell in guideCells)
            {
                cell.gameObject.SetActive(false);
            }
        }

        private void HideVisuals()
        {
            HideBlocker();
            paper.gameObject.SetActive(false);
            HidePracticeVisuals();
        }

        private void SetBlocker(float alpha)
        {
            backdrop.gameObject.SetActive(true);
            skip.gameObject.SetActive(true);
            SetBackdropAlpha(alpha);
        }

        private void HideBlocker()
        {
            backdrop.gameObject.SetActive(false);
            skip.gameObject.SetActive(false);
        }

        private void SetBackdropAlpha(float alpha)
        {
            Color color = backdrop.color;
            color.a = Mathf.Max(alpha, .002f);
            backdrop.color = color;
        }

        private void SetPrompt(string message)
        {
            if (prompt.text != message)
            {
                prompt.text = message;
            }

            prompt.transform.parent.gameObject.SetActive(true);
            PositionPrompt();
        }

        private void PositionPrompt()
        {
            if (Camera.main == null)
            {
                return;
            }

            var rect = (RectTransform)prompt.transform.parent;
            Vector3 top = board.transform.position + Vector3.up * (GridBoard.GRID_SIZE * board.CellSize * .5f);
            rect.anchoredPosition = LocalPoint(rect, Camera.main.WorldToScreenPoint(top)) + Vector2.up * 38;
        }

        private void PositionGuide(Image guide, int column)
        {
            var camera = Camera.main;
            if (camera == null)
            {
                return;
            }

            var rect = guide.rectTransform;
            Vector3 center = board.CellPosition(DemoRow, column);
            Vector3 half = new Vector3(1, 1, 0) * (.41f * board.CellSize);
            rect.anchoredPosition = LocalPoint(rect, camera.WorldToScreenPoint(center));
            rect.sizeDelta = LocalPoint(rect, camera.WorldToScreenPoint(center + half)) -
                LocalPoint(rect, camera.WorldToScreenPoint(center - half));
        }

        private void UpdateTrayMarker(Image marker, DraggableShape piece)
        {
            marker.gameObject.SetActive(piece != null && piece.CanPlaceOnBoard);
            if (!marker.gameObject.activeSelf)
            {
                return;
            }

            var pieceRect = (RectTransform)piece.transform;
            var camera = uiCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : uiCanvas.worldCamera;
            Vector2 bottom = RectTransformUtility.WorldToScreenPoint(camera,
                pieceRect.TransformPoint(new Vector3(pieceRect.rect.center.x, pieceRect.rect.yMin, 0)));
            marker.rectTransform.anchoredPosition = LocalPoint(marker.rectTransform, bottom) + Vector2.down * 6;
            Color color = marker.color;
            color.a = .5f + .22f * Mathf.Sin(Time.unscaledTime * 5);
            marker.color = color;
        }

        private void PlaceHand(Vector2 screen, Vector2 offset, float scale)
        {
            var rect = (RectTransform)hand.transform;
            // The hand pivot is the fingertip's touch point.
            rect.anchoredPosition = LocalPoint(rect, screen) + offset;
            rect.localScale = Vector3.one * scale;
        }

        private Vector2 LocalPoint(RectTransform element, Vector2 screen)
        {
            var camera = uiCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : uiCanvas.worldCamera;
            RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)element.parent, screen, camera, out Vector2 result);
            return result;
        }
    }
}
