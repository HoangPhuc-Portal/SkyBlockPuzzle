using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using BlockBlast.Data;
using BlockBlast.Grid;

namespace BlockBlast.Shape
{
    /// <summary>UI shape and input adapter. GridBoard owns validation and placement.</summary>
    [RequireComponent(typeof(RectTransform))]
    [RequireComponent(typeof(CanvasGroup))]
    public class DraggableShape : MonoBehaviour, IInitializePotentialDragHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, ICancelHandler
    {
        [Header("Drag Settings")]
        [SerializeField]
        private float dragOffsetYScreen = 100f;
        [Header("Tray Display")]
        [SerializeField]
        private float trayTileSize = 60f;
        [SerializeField, Range(0.8f, 1f)]
        private float tileFillRatio = 0.92f;
        [SerializeField]
        private float hitAreaPadding = 40f;
        [Header("Prefab for UI Tiles")]
        [SerializeField]
        private GameObject blockTilePrefab;

        public ShapeRuntimeData ShapeData
        {
            get;
            private set;
        }

        public Sprite BlockSprite
        {
            get;
            private set;
        }

        public bool CanPlaceOnBoard { get;
            private set; } = true;

        public void RefreshPlacementAvailability()
        {
            CanPlaceOnBoard = ShapeData != null && GridBoard.Instance != null && GridBoard.Instance.CanPlaceShapeAnywhere(ShapeData);
            if (!CanPlaceOnBoard)
            {
                CancelDrag();
            }

            if (canvasGroup != null)
            {
                canvasGroup.interactable = CanPlaceOnBoard;
                canvasGroup.blocksRaycasts = CanPlaceOnBoard && !isDragging && !returning;
            }

            var view = GetComponent<BlockBlast.UI.PieceView>();
            if (view != null)
            {
                view.Appearance(PaletteIndex, false, !CanPlaceOnBoard);
            }
        }

        private RectTransform rectTransform;
        private Canvas parentCanvas;
        private CanvasGroup canvasGroup;
        private Transform originalParent;
        private int originalSiblingIndex;
        private Vector2 originalAnchoredPosition;
        private Vector3 originalScale;
        private float currentTileSize;
        private readonly List<RectTransform> visualTiles = new List<RectTransform>();
        private bool pendingDrag;
        private int dragPointerId;
        private Vector2 dragPressPosition;
        private Vector2 dragPointerPosition;
        private Vector2 initialDragOffset;
        private float dragLiftProgress;
        private bool isDragging;
        private bool tutorialDrag;
        private bool returning;
        private Coroutine motion;
        private bool restoreOnEnable;

        public Color BlockTint { get;
            private set; } = Color.white;

        public int PaletteIndex
        {
            get;
            private set;
        }

        private BlockBlast.UI.UITheme Theme => GetComponent<BlockBlast.UI.PieceView>()?.Theme;

        private void Awake()
        {
            rectTransform = (RectTransform)transform;
            canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
        }

        public void Setup(ShapeData data, Sprite blockSprite = null)
        {
            SetupRuntime(data != null ? data.CreateRuntime() : null, blockSprite);
        }

        // The selector has already validated this orientation; never reroll it here.
        public void SetupRuntime(ShapeRuntimeData data, Sprite blockSprite = null)
        {
            ShapeData = data;
            parentCanvas = GetComponentInParent<Canvas>();
            if (ShapeData == null || parentCanvas == null || blockTilePrefab == null)
            {
                Debug.LogError($"DraggableShape '{name}' is missing ShapeData, Canvas, or tile prefab.");
                enabled = false;
                return;
            }

            var fallbackImage = blockTilePrefab.GetComponent<Image>();
            BlockSprite = blockSprite != null ? blockSprite : fallbackImage != null ? fallbackImage.sprite : null;
            var view = GetComponent<BlockBlast.UI.PieceView>();
            if (view != null && view.Theme != null)
            {
                PaletteIndex = Random.Range(0, 8);
                BlockSprite = view.Theme.blockSprites[PaletteIndex];
                BlockTint = view.Theme.TintFor(PaletteIndex);
                trayTileSize = view.Theme.trayCellPixels;
                dragOffsetYScreen = view.Theme.dragOffset;
            }

            BlockTint = ShapeData.blockColor;
            BuildVisualShape();
            RememberTrayTransform();
        }

        private void BuildVisualShape()
        {
            visualTiles.Clear();
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                Destroy(transform.GetChild(i).gameObject);
            }

            int rows = ShapeData.rows;
            int cols = ShapeData.columns;
            Image rootImage = GetComponent<Image>();
            if (rootImage != null)
            {
                rootImage.color = new Color(1f, 1f, 1f, 0f);
            }

            bool[,] matrix = ShapeData.GetMatrix();
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < cols; col++)
                {
                    if (!matrix[row, col])
                    {
                        continue;
                    }

                    GameObject tile = Instantiate(blockTilePrefab, transform);
                    RectTransform tileRect = tile.GetComponent<RectTransform>();
                    visualTiles.Add(tileRect);
                    Image image = tile.GetComponent<Image>();
                    if (image != null)
                    {
                        image.sprite = BlockSprite;
                        image.color = BlockSprite != null ? BlockTint : ShapeData.blockColor;
                        image.raycastTarget = false;
                    }
                }
            }

            RefreshTrayLayout(true);
        }

        private void RefreshTrayLayout(bool force = false)
        {
            if (ShapeData == null || parentCanvas == null || isDragging || returning ||
                (originalParent != null && transform.parent != originalParent))
            {
                return;
            }

            var slot = transform.parent as RectTransform;
            if (slot == null)
            {
                return;
            }

            float x = parentCanvas.transform.InverseTransformVector(slot.TransformVector(Vector3.right)).magnitude;
            float y = parentCanvas.transform.InverseTransformVector(slot.TransformVector(Vector3.up)).magnitude;
            if (x <= Mathf.Epsilon || y <= Mathf.Epsilon)
            {
                return;
            }

            float preferredSize = Theme != null ? Theme.trayCellPixels : trayTileSize;
            // Fit this orientation to its own slot. A long line must not shrink every
            // other piece in the catalogue; cap small shapes to keep them balanced.
            float size = Mathf.Min(preferredSize * 1.5f,
                Mathf.Max(1f, slot.rect.width - 12) * x / Mathf.Max(2, ShapeData.columns),
                Mathf.Max(1f, slot.rect.height - 12) * y / Mathf.Max(2, ShapeData.rows));
            var scale = new Vector3(1f / x, 1f / y, 1);
            if (!force && Mathf.Approximately(currentTileSize, size) && Vector3.Distance(transform.localScale, scale) < .00001f)
            {
                return;
            }

            // Compensate the authored Tray/slot scales on the generated piece only.
            // Tile spacing is now in Canvas units, so every shape uses square, equal cells.
            transform.localScale = scale;
            currentTileSize = size;
            rectTransform.sizeDelta = new Vector2(
                Mathf.Max(ShapeData.columns * size + hitAreaPadding, slot.rect.width * x),
                Mathf.Max(ShapeData.rows * size + hitAreaPadding, slot.rect.height * y));
            for (int i = 0; i < visualTiles.Count; i++)
            {
                var cell = ShapeData.Cells[i];
                visualTiles[i].sizeDelta = Vector2.one * size * tileFillRatio;
                visualTiles[i].anchoredPosition = new Vector2(
                    (cell.y - (ShapeData.columns - 1) * .5f) * size,
                    (cell.x - (ShapeData.rows - 1) * .5f) * size);
            }

            RememberTrayTransform();
        }

        public void OnInitializePotentialDrag(PointerEventData eventData)
        {
            // Let this piece apply its own pixel threshold without changing the EventSystem globally.
            eventData.useDragThreshold = false;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (eventData == null || pendingDrag || isDragging || returning)
            {
                return;
            }

            RefreshPlacementAvailability();
            if (isDragging || returning || !CanDrag())
            {
                return;
            }

            pendingDrag = true;
            dragPointerId = eventData.pointerId;
            dragPressPosition = eventData.pressPosition;
            TryBeginDrag(eventData.position);
        }

        private void TryBeginDrag(Vector2 pointerPosition)
        {
            float threshold = Theme != null ? Mathf.Max(0, Theme.dragStartThreshold) :
                EventSystem.current != null ? EventSystem.current.pixelDragThreshold : 10;
            if ((pointerPosition - dragPressPosition).sqrMagnitude < threshold * threshold)
            {
                return;
            }

            BeginDrag(pointerPosition);
        }

        private void BeginDrag(Vector2 pointerPosition)
        {
            pendingDrag = false;
            GridBoard.Instance.ClearPreviewAndHighlights();
            RememberTrayTransform();
            initialDragOffset = RectTransformUtility.WorldToScreenPoint(GetUICamera(), transform.position) - pointerPosition;
            dragPointerPosition = pointerPosition;
            dragLiftProgress = 0;
            isDragging = true;
            GetComponent<BlockBlast.UI.PieceView>()?.SetDragging(true);
            BlockBlast.Managers.AudioManager.Instance?.PlayDragSound();
            canvasGroup.blocksRaycasts = false;
            canvasGroup.alpha = Theme != null ? Theme.dragAlpha : .9f;
            transform.SetParent(parentCanvas.transform, true);
            transform.SetAsLastSibling();
            StopMotion();
            Vector3 liftFrom = transform.localScale;
            Vector3 liftTo = Vector3.one * GetBoardScaleFactor() * (Theme != null ? Theme.dragScale : 1.1f);
            motion = StartCoroutine(BlockBlast.UI.UITween.RunRealtime(
                Theme != null ? Theme.dragLiftTime : .1f,
                t =>
                {
                    dragLiftProgress = BlockBlast.UI.UITween.Quad(t);
                    transform.localScale = Vector3.Lerp(liftFrom, liftTo, dragLiftProgress);
                },
                () =>
                {
                    dragLiftProgress = 1;
                    transform.localScale = liftTo;
                    motion = null;
                }));
            UpdateDrag(pointerPosition);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (tutorialDrag || eventData == null || (!pendingDrag && !isDragging) || eventData.pointerId != dragPointerId)
            {
                return;
            }

            if (!CanDrag())
            {
                CancelDrag();
                return;
            }

            if (pendingDrag)
            {
                TryBeginDrag(eventData.position);
            }

            if (isDragging)
            {
                UpdateDrag(eventData.position);
            }
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (tutorialDrag || eventData == null || (!pendingDrag && !isDragging) || eventData.pointerId != dragPointerId)
            {
                return;
            }

            pendingDrag = false;
            if (!CanDrag())
            {
                CancelDrag();
                return;
            }

            if (!isDragging)
            {
                return;
            }

            // Consume the release sample using the same visible-position path as preview.
            // With follow smoothing, commit where the block is actually drawn, never its unseen target.
            UpdateDrag(eventData.position);
            FinishDrag(false);
        }

        internal bool IsPlayerDragging => isDragging && !tutorialDrag;
        internal Vector2 ScreenCenter => RectTransformUtility.WorldToScreenPoint(GetUICamera(), transform.position);

        internal bool BeginTutorialDrag(Vector2 pointerPosition)
        {
            if (!isActiveAndEnabled || isDragging || returning || ShapeData == null || parentCanvas == null ||
                GridBoard.Instance == null || Camera.main == null || TrayManager.Instance == null ||
                !TrayManager.Instance.IsTutorialDemoPiece(this))
            {
                return false;
            }

            tutorialDrag = true;
            BeginDrag(pointerPosition);
            return true;
        }

        internal Vector2 TutorialDropPointer(int row, int col)
        {
            var board = GridBoard.Instance;
            Vector3 center = board.CellPosition(row, col) +
                new Vector3(ShapeData.columns - 1, ShapeData.rows - 1, 0) * (board.CellSize * .5f);
            return (Vector2)Camera.main.WorldToScreenPoint(center) - GetDragScreenOffset();
        }

        internal void MoveTutorialDrag(Vector2 pointerPosition)
        {
            if (tutorialDrag)
            {
                dragPointerPosition = pointerPosition;
                MoveDraggedBlock(1f);
            }
        }

        internal bool EndTutorialDrag(int row, int col)
        {
            if (!tutorialDrag || !isDragging || TrayManager.Instance == null || !TrayManager.Instance.IsTutorialDemoPiece(this))
            {
                return false;
            }

            StopMotion();
            dragLiftProgress = 1;
            MoveTutorialDrag(TutorialDropPointer(row, col));
            var board = GridBoard.Instance;
            Vector3 anchor = GetDisplayedShapeAnchorWorldPosition();
            Vector3 target = board.CellPosition(row, col);
            if (Mathf.Abs(anchor.x - target.x) >= board.CellSize * .5f ||
                Mathf.Abs(anchor.y - target.y) >= board.CellSize * .5f)
            {
                CancelDrag();
                return false;
            }

            return FinishDrag(true);
        }

        internal void CancelTutorialDrag()
        {
            if (tutorialDrag && isActiveAndEnabled && originalParent != null && originalParent.gameObject.activeInHierarchy)
            {
                CancelDrag();
            }
        }

        private bool FinishDrag(bool demo)
        {
            Vector3 anchor = GetDisplayedShapeAnchorWorldPosition();
            isDragging = tutorialDrag = false;
            StopMotion();
            GetComponent<BlockBlast.UI.PieceView>()?.SetDragging(false);
            var board = GridBoard.Instance;
            bool placed = board != null && (demo
                ? board.TryPlaceTutorialDemo(ShapeData, anchor, BlockSprite, BlockTint)
                : board.TryPlaceShape(ShapeData, anchor, BlockSprite, BlockTint));
            if (placed)
            {
                // Board already owns the committed visuals and its bounce. Do not draw a second piece.
                canvasGroup.alpha = 0;
                canvasGroup.blocksRaycasts = false;
                if (demo)
                {
                    TrayManager.Instance?.ConsumeTutorialDemoPiece(this);
                }
                else
                {
                    TrayManager.Instance?.OnShapePlaced(this);
                }

                Discard();
                return true;
            }

            GridBoard.Instance?.ClearPreviewAndHighlights();
            ReturnToTray();
            return false;
        }

        private void OnEnable()
        {
            BlockBlast.Core.GameEvents.OnGameOver += CancelDrag;
        }

        private void LateUpdate()
        {
            if (restoreOnEnable)
            {
                RestoreTray();
                restoreOnEnable = false;
            }

            if (isDragging)
            {
                if (!tutorialDrag && !CanDrag())
                {
                    CancelDrag();
                    return;
                }

                float speed = Theme != null ? Mathf.Max(0, Theme.dragFollowSpeed) : 0;
                MoveDraggedBlock(speed > 0 ? 1f - Mathf.Exp(-speed * Time.unscaledDeltaTime) : 1f);
            }
            else
            {
                RefreshTrayLayout();
            }
        }

        private void OnDisable()
        {
            BlockBlast.Core.GameEvents.OnGameOver -= CancelDrag;
            pendingDrag = false;
            StopMotion();
            bool needsRestore = isDragging || returning;
            if (isDragging)
            {
                GridBoard.Instance?.ClearPreviewAndHighlights();
            }

            isDragging = returning = tutorialDrag = false;
            // Unity forbids reparenting/sibling changes during hierarchy deactivation/unload.
            if (needsRestore && originalParent != null)
            {
                if (gameObject.activeInHierarchy)
                {
                    RestoreTray();
                }
                else
                {
                    restoreOnEnable = true;
                }
            }
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused && !tutorialDrag)
            {
                CancelDrag();
            }
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused && !tutorialDrag)
            {
                CancelDrag();
            }
        }

        public void OnCancel(BaseEventData eventData) => CancelDrag();

        private void CancelDrag()
        {
            pendingDrag = false;
            if (!isDragging && !returning)
            {
                return;
            }

            isDragging = tutorialDrag = false;
            StopMotion();
            GridBoard.Instance?.ClearPreviewAndHighlights();
            if (originalParent != null)
            {
                ReturnToTray();
            }
        }

        public void Discard()
        {
            StopMotion();
            pendingDrag = isDragging = returning = tutorialDrag = false;
            if (canvasGroup != null)
            {
                canvasGroup.blocksRaycasts = false;
            }

            gameObject.SetActive(false);
            Destroy(gameObject);
        }

        private bool CanDrag() =>
            !restoreOnEnable && CanPlaceOnBoard && ShapeData != null && parentCanvas != null && GridBoard.Instance != null &&
            !GridBoard.Instance.IsInputLocked &&
            TrayManager.Instance != null;

        private void UpdateDrag(Vector2 pointerPosition)
        {
            dragPointerPosition = pointerPosition;
            if (Theme == null || Theme.dragFollowSpeed <= 0)
            {
                MoveDraggedBlock(1f);
            }
            else
            {
                RefreshDragPreview();
            }
        }

        private void MoveDraggedBlock(float follow)
        {
            Vector2 offset = Vector2.Lerp(initialDragOffset, GetDragScreenOffset(), dragLiftProgress);
            Vector2 current = RectTransformUtility.WorldToScreenPoint(GetUICamera(), transform.position);
            Vector2 screenPosition = Vector2.Lerp(current, dragPointerPosition + offset, follow);
            if (dragLiftProgress >= 1f)
            {
                // Upward pointer movement must not overtake a smoothed block and hide it.
                screenPosition.y = Mathf.Max(screenPosition.y, dragPointerPosition.y + offset.y);
            }

            if (RectTransformUtility.ScreenPointToWorldPointInRectangle(parentCanvas.transform as RectTransform, screenPosition, GetUICamera(), out Vector3 worldPosition))
            {
                transform.position = worldPosition;
            }

            RefreshDragPreview();
        }

        private Vector2 GetDragScreenOffset()
        {
            float clearance = Mathf.Max(0, Theme != null ? Theme.dragOffset : dragOffsetYScreen);
            float unit = currentTileSize * GetBoardScaleFactor() * (Theme != null ? Theme.dragScale : 1.1f);
            float halfWidth = (ShapeData.columns - 1 + tileFillRatio) * unit * .5f;
            float halfHeight = (ShapeData.rows - 1 + tileFillRatio) * unit * .5f;
            Camera camera = GetUICamera();
            float centerY = RectTransformUtility.WorldToScreenPoint(camera, transform.position).y;
            float bottomY = centerY;
            for (int x = -1; x <= 1; x += 2)
            {
                for (int y = -1; y <= 1; y += 2)
                {
                    var local = transform.localRotation * new Vector3(x * halfWidth, y * halfHeight, 0);
                    Vector3 world = transform.position + parentCanvas.transform.TransformVector(local);
                    bottomY = Mathf.Min(bottomY, RectTransformUtility.WorldToScreenPoint(camera, world).y);
                }
            }

            return Vector2.up * (clearance + centerY - bottomY);
        }

        private Vector3 GetDisplayedShapeAnchorWorldPosition() => GetShapeAnchorWorldPosition(
            RectTransformUtility.WorldToScreenPoint(GetUICamera(), transform.position));

        private void RefreshDragPreview()
        {
            var anchor = GetDisplayedShapeAnchorWorldPosition();
            GridBoard.Instance.UpdateDragPreview(ShapeData, anchor, BlockSprite);
            var view = GetComponent<BlockBlast.UI.PieceView>();
            if (view != null)
            {
                bool valid = GridBoard.Instance.IsValid(ShapeData, anchor);
                view.Appearance(PaletteIndex, valid, false);
            }
        }

        private void RememberTrayTransform()
        {
            originalParent = transform.parent;
            originalSiblingIndex = transform.GetSiblingIndex();
            originalAnchoredPosition = rectTransform.anchoredPosition;
            originalScale = transform.localScale;
        }

        private void ReturnToTray()
        {
            GetComponent<BlockBlast.UI.PieceView>()?.SetDragging(false);
            StopMotion();
            GetComponent<BlockBlast.UI.PieceView>()?.Appearance(PaletteIndex, false, false);
            canvasGroup.alpha = 1;
            returning = true;
            Vector3 from = transform.position;
            transform.SetParent(originalParent, true);
            transform.SetSiblingIndex(originalSiblingIndex);
            Vector3 scale = transform.localScale;
            rectTransform.anchoredPosition = originalAnchoredPosition;
            Vector3 target = transform.position;
            transform.position = from;
            if (!isActiveAndEnabled || (GridBoard.Instance != null && GridBoard.Instance.IsInputLocked))
            {
                RestoreTray();
                return;
            }

            motion = StartCoroutine(BlockBlast.UI.UITween.RunRealtime(Theme != null ? Theme.returnTime : .25f, t =>
            {
                float eased = Theme != null && Theme.returnWithOvershoot ? BlockBlast.UI.UITween.Back(t) : BlockBlast.UI.UITween.Quad(t);
                transform.position = Vector3.LerpUnclamped(from, target, eased);
                transform.localScale = Vector3.LerpUnclamped(scale, originalScale, eased);
            }, () =>
            {
                motion = null;
                RestoreTray();
            }));
        }

        private void StopMotion()
        {
            if (motion != null)
            {
                StopCoroutine(motion);
            }

            motion = null;
        }

        private void RestoreTray()
        {
            if (originalParent != null)
            {
                transform.SetParent(originalParent, false);
                transform.SetSiblingIndex(originalSiblingIndex);
                rectTransform.anchoredPosition = originalAnchoredPosition;
                transform.localScale = originalScale;
            }

            returning = false;
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1;
                canvasGroup.blocksRaycasts = CanPlaceOnBoard;
            }
        }

        private float GetBoardScaleFactor()
        {
            Camera camera = Camera.main;
            GridBoard board = GridBoard.Instance;
            if (camera == null || board == null || currentTileSize <= 0f)
            {
                return 1f;
            }

            float halfCell = board.CellSize * .5f;
            float boardCellPixels = Vector2.Distance(
                camera.WorldToScreenPoint(board.transform.position - Vector3.right * halfCell),
                camera.WorldToScreenPoint(board.transform.position + Vector3.right * halfCell));
            return boardCellPixels > 0f ? boardCellPixels / (currentTileSize * parentCanvas.scaleFactor) : 1f;
        }

        private Camera GetUICamera() => parentCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : parentCanvas.worldCamera;

        private Vector3 GetShapeAnchorWorldPosition(Vector2 screenPosition)
        {
            Camera camera = Camera.main;
            GridBoard board = GridBoard.Instance;
            if (camera == null || board == null)
            {
                return new Vector3(float.MaxValue, float.MaxValue, 0f);
            }

            Plane boardPlane = new Plane(Vector3.forward, new Vector3(0f, 0f, board.BoardZ));
            Ray ray = camera.ScreenPointToRay(screenPosition);
            if (!boardPlane.Raycast(ray, out float distance))
            {
                return new Vector3(float.MaxValue, float.MaxValue, 0f);
            }

            Vector3 center = ray.GetPoint(distance);
            center.x -= (ShapeData.columns - 1) * .5f * board.CellSize;
            center.y -= (ShapeData.rows - 1) * .5f * board.CellSize;
            return center;
        }
    }
}
