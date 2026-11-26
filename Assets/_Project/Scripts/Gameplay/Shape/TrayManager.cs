using System.Collections.Generic;
using UnityEngine;
using BlockBlast.Core;
using BlockBlast.Data;
using BlockBlast.Grid;
using BlockBlast.Difficulty;
using BlockBlast.Managers;

namespace BlockBlast.Shape
{
    /// <summary>
    /// Quản lý khay chứa 3 khối gạch bên dưới màn hình và kiểm tra điều kiện thua game
    /// </summary>
    public class TrayManager : MonoBehaviour
    {
        public static TrayManager Instance
        {
            get;
            private set;
        }

        [Header("References")]
        [SerializeField]
        private Transform[] slots = new Transform[3];
        [SerializeField]
        private DraggableShape shapePrefab;
        [SerializeField]
        private List<ShapeData> availableShapes;
        [SerializeField]
        private BlockSpriteSet spriteSet;
        [SerializeField]
        private DifficultyConfig difficultyConfig;
        private HandSelector selector;
        private DdaSpawnAdapter dda;
        private bool ddaFailed;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private string ddaDebugSummary;
#endif
        private readonly DifficultyState difficultyState = new DifficultyState();
        private int difficultyRun = -1;

        public DifficultyState DifficultyState => difficultyState;

        public HandSelection LastSelection
        {
            get;
            private set;
        }

        public System.Collections.Generic.IReadOnlyList<DraggableShape> Pieces => currentShapes;

        public event System.Action HandChanged;
        private DraggableShape[] currentShapes = new DraggableShape[3];
        private readonly HashSet<DraggableShape> spawnedShapes = new HashSet<DraggableShape>();
        private bool gameOverConfirmed;
        private int maximumTrayRows = 1, maximumTrayColumns = 1;
        private bool trayShapeBoundsReady;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            if (difficultyConfig == null)
            {
                difficultyConfig = Resources.Load<DifficultyConfig>("DifficultyConfig");
            }

            if (slots == null || slots.Length == 0 || shapePrefab == null || availableShapes == null || availableShapes.Count == 0)
            {
                Debug.LogError("TrayManager is missing slots, shape prefab, or available shapes.");
                enabled = false;
                return;
            }

            if (spriteSet == null || spriteSet.ValidCount == 0)
            {
                Debug.LogWarning("TrayManager has no valid sprite set; using the tile prefab fallback.", this);
            }

            currentShapes = new DraggableShape[slots.Length];
            if (GameManager.Instance == null || !GameManager.Instance.TutorialInputLocked)
            {
                SpawnNewHand();
            }
        }

        public void SpawnNewHand()
        {
            var manager = GameManager.Instance;
            if (manager != null && (manager.IsGameOver || manager.TutorialInputLocked))
            {
                return;
            }

            var validShapes = availableShapes.FindAll(shape => shape != null && shape.IsValid);
            if (validShapes.Count == 0)
            {
                Debug.LogError("No valid connected ShapeData available.", this);
                return;
            }

            RefreshTrayShapeBounds(validShapes);
            Canvas.ForceUpdateCanvases();
            ShapeRuntimeData[] selected = null;
            bool emptyHand = System.Array.TrueForAll(currentShapes, p => p == null);
            if (emptyHand && difficultyConfig != null && difficultyConfig.enabledDda && GridBoard.Instance != null && manager != null)
            {
                PrepareDifficultyRun(manager);
                GridBoard.Instance.SyncModel();
                selected = SelectHand(validShapes, GridBoard.Instance.Model, manager.CurrentScore);
                difficultyState.StartHand();
            }

            spawnedShapes.RemoveWhere(piece => piece == null);
            for (int i = 0; i < currentShapes.Length; i++)
            {
                // Không dùng slots[i].childCount: khối vừa đặt xong vẫn còn là con của slot
                // cho tới cuối frame (Destroy bị trì hoãn), nên slot đó bị coi nhầm là "còn khối".
                // currentShapes[i] đã được gán null ngay trong OnShapePlaced nên đáng tin cậy hơn.
                if (currentShapes[i] != null)
                {
                    continue;
                }

                if (slots[i] == null)
                {
                    Debug.LogError($"TrayManager slot {i} is not assigned.");
                    continue;
                }

                ShapeRuntimeData runtime = selected != null && i < selected.Length ? selected[i] : validShapes[Random.Range(0, validShapes.Count)].CreateRuntime();
                SpawnPiece(i, runtime);
            }

            HandChanged?.Invoke();
            CheckGameOverCondition();
        }

        internal bool SpawnTutorialHand(ShapeRuntimeData[] hand)
        {
            var manager = GameManager.Instance;
            if (!isActiveAndEnabled || manager == null || !manager.CanCommitTutorialDemo || shapePrefab == null ||
                hand == null || slots == null || hand.Length != 3 || slots.Length != hand.Length ||
                currentShapes.Length != hand.Length || !System.Array.TrueForAll(currentShapes, piece => piece == null) ||
                !System.Array.TrueForAll(slots, slot => slot != null) || !System.Array.TrueForAll(hand, shape => shape != null))
            {
                return false;
            }

            RefreshTrayShapeBounds(availableShapes);
            Canvas.ForceUpdateCanvases();
            PrepareDifficultyRun(manager);
            difficultyState.StartHand();
            for (int slot = 0; slot < hand.Length; slot++)
            {
                SpawnPiece(slot, hand[slot]);
            }

            HandChanged?.Invoke();
            return true;
        }

        internal bool IsTutorialDemoPiece(DraggableShape piece) =>
            GameManager.Instance != null && GameManager.Instance.CanCommitTutorialDemo &&
            piece != null && currentShapes.Length == 3 && currentShapes[0] == piece &&
            currentShapes[1] != null && currentShapes[2] != null;

        internal void ConsumeTutorialDemoPiece(DraggableShape piece)
        {
            if (IsTutorialDemoPiece(piece))
            {
                currentShapes[0] = null;
                HandChanged?.Invoke();
            }
        }

        private void SpawnPiece(int index, ShapeRuntimeData runtime)
        {
            DraggableShape piece = Instantiate(shapePrefab, slots[index]);
            Sprite sprite = spriteSet != null && spriteSet.ValidCount > 0
                ? spriteSet.SelectByIndex(Random.Range(0, spriteSet.ValidCount)) : null;
            piece.SetupRuntime(runtime, sprite);
            currentShapes[index] = piece;
            spawnedShapes.Add(piece);
        }

        private void PrepareDifficultyRun(GameManager manager)
        {
            if (difficultyRun != manager.RunSequence)
            {
                difficultyRun = manager.RunSequence;
                difficultyState.Reset(manager.RoundStartHighScore);
                ddaFailed = false;
            }
            if (ddaFailed || difficultyConfig == null || !difficultyConfig.enabledDda) return;
            try
            {
                if (dda == null) dda = new DdaSpawnAdapter(availableShapes, difficultyConfig);
                dda.BeginRun(manager.RunSequence, manager.RoundStartHighScore);
            }
            catch (System.Exception error)
            {
                HandleDdaFailure(error);
            }
        }

        private ShapeRuntimeData[] SelectHand(List<ShapeData> shapes, BoardModel board, int score)
        {
            if (!ddaFailed && dda != null)
            {
                try
                {
                    LastSelection = dda.PickTray(board, score);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                    if (difficultyConfig.logDecisions || difficultyConfig.showDebugOverlay)
                    {
                        ddaDebugSummary = dda.DebugSummary();
                        if (difficultyConfig.logDecisions) Debug.Log("[DDA v2] tray_spawned\n" + ddaDebugSummary, this);
                    }
#endif
                    return LastSelection.hand;
                }
                catch (System.Exception error)
                {
                    HandleDdaFailure(error);
                }
            }

            // Preserve the previous selector on error. Still enforce an opening move before spawning.
            try
            {
                if (selector == null) selector = new HandSelector(shapes, Random.Range(0, int.MaxValue));
                LastSelection = selector.Select(board, score, difficultyState, difficultyConfig);
                if (LastSelection?.hand != null &&
                    System.Array.Exists(LastSelection.hand, shape => shape != null && BoardOpportunity.CountLegal(board, shape) > 0))
                    return LastSelection.hand;
            }
            catch (System.Exception error)
            {
                Debug.LogWarning("Legacy DDA recovery failed. Using a safe library check: " + error.Message, this);
            }

            ShapeRuntimeData firstLegal = null, smallest = null;
            foreach (var source in shapes)
                foreach (var variant in source.Variants())
                {
                    if (smallest == null || variant.Cells.Count < smallest.Cells.Count) smallest = variant;
                    if (firstLegal == null && BoardOpportunity.CountLegal(board, variant) > 0) firstLegal = variant;
                }
            if (smallest == null) return null;
            var safe = new[] { firstLegal ?? smallest, shapes[Random.Range(0, shapes.Count)].CreateRuntime(),
                shapes[Random.Range(0, shapes.Count)].CreateRuntime() };
            return safe;
        }

        private void HandleDdaFailure(System.Exception error)
        {
            ddaFailed = true;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            ddaDebugSummary = "DDA v2: legacy recovery (" + error.GetType().Name + ")";
#endif
            Debug.LogWarning("DDA v2 switched to legacy recovery for this run: " + error.Message, this);
        }

        private void RefreshTrayShapeBounds(IEnumerable<ShapeData> shapes)
        {
            maximumTrayRows = maximumTrayColumns = 1;
            if (shapes != null)
            {
                foreach (var shape in shapes)
                {
                    if (shape == null || !shape.IsValid)
                    {
                        continue;
                    }

                    foreach (var variant in shape.Variants())
                    {
                        maximumTrayRows = Mathf.Max(maximumTrayRows, variant.rows);
                        maximumTrayColumns = Mathf.Max(maximumTrayColumns, variant.columns);
                    }
                }
            }

            trayShapeBoundsReady = true;
        }

        // One Canvas-space unit for the whole catalogue, not a separate fit for each piece.
        internal float GetTrayCellSize(float preferredSize, Canvas canvas)
        {
            if (!trayShapeBoundsReady)
            {
                RefreshTrayShapeBounds(availableShapes);
            }

            float size = Mathf.Max(1f, preferredSize);
            if (slots == null || canvas == null)
            {
                return size;
            }

            foreach (var slot in slots)
            {
                var rect = slot as RectTransform;
                if (rect == null || rect.rect.width <= 0 || rect.rect.height <= 0)
                {
                    continue;
                }

                float x = canvas.transform.InverseTransformVector(slot.TransformVector(Vector3.right)).magnitude;
                float y = canvas.transform.InverseTransformVector(slot.TransformVector(Vector3.up)).magnitude;
                if (x <= Mathf.Epsilon || y <= Mathf.Epsilon)
                {
                    continue;
                }

                size = Mathf.Min(size, Mathf.Max(1f, rect.rect.width - 12) * x / maximumTrayColumns,
                    Mathf.Max(1f, rect.rect.height - 12) * y / maximumTrayRows);
            }

            return size;
        }

        public void OnShapePlaced(DraggableShape shape)
        {
            if (BlockBlast.Managers.GameManager.Instance != null && BlockBlast.Managers.GameManager.Instance.IsInputLocked)
            {
                return;
            }

            bool tracked = false;
            for (int i = 0; i < currentShapes.Length; i++)
            {
                if (currentShapes[i] == shape)
                {
                    currentShapes[i] = null;
                    tracked = true;
                    break;
                }
            }

            if (!tracked)
            {
                return;
            }

            var manager = BlockBlast.Managers.GameManager.Instance;
            if (difficultyConfig != null && manager != null && GridBoard.Instance != null)
            {
                var model = GridBoard.Instance.Model;
                difficultyState.Record(manager.LastClearedLines, manager.CurrentCombo, BoardOpportunity.Occupancy(model), difficultyConfig);
                if (!ddaFailed && dda != null && difficultyConfig.enabledDda)
                {
                    try
                    {
                        dda.Record(model, manager.CurrentScore, manager.LastClearedLines, manager.CurrentCombo);
                    }
                    catch (System.Exception error)
                    {
                        HandleDdaFailure(error);
                    }
                }
            }

            HandChanged?.Invoke();
            bool isEmpty = true;
            foreach (var s in currentShapes)
            {
                if (s != null)
                {
                    isEmpty = false;
                    break;
                }
            }

            if (isEmpty)
            {
                difficultyState.CompleteHand();
                SpawnNewHand();
            }
            else
            {
                HandChanged?.Invoke();
                CheckGameOverCondition();
            }
        }

        public void ClearHand()
        {
            // Revive preserves this run's record snapshot, but discards stale pressure/timing.
            // Replay is recognized separately via GameManager.RunSequence at the next spawn.
            difficultyState.Continue();
            foreach (var piece in spawnedShapes)
            {
                if (piece != null)
                {
                    piece.Discard();
                }
            }

            spawnedShapes.Clear();
            currentShapes = new DraggableShape[slots.Length];
            gameOverConfirmed = false;
            HandChanged?.Invoke();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                try { dda?.FinishRun("scene_exit"); }
                catch (System.Exception error) { Debug.LogWarning("DDA run history could not be saved: " + error.Message, this); }
                Instance = null;
            }
        }

        private void Update()
        {
            if (difficultyConfig == null) return;
            bool trackTiming = difficultyConfig.enabledDda && difficultyConfig.v2 != null && difficultyConfig.v2.UseTimingSignal;
            if (!difficultyConfig.useSpeed && !trackTiming) return;
            var manager = BlockBlast.Managers.GameManager.Instance;
            bool activeTurn = manager != null && !manager.IsInputLocked && Application.isFocused && Time.timeScale > 0;
            if (difficultyConfig.useSpeed && activeTurn)
            {
                difficultyState.Tick(Time.unscaledDeltaTime);
            }
            if (trackTiming && !activeTurn)
                dda?.IgnoreTurnTime();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) dda?.IgnoreTurnTime();
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused) dda?.IgnoreTurnTime();
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private void OnGUI()
        {
            if (difficultyConfig != null && difficultyConfig.enabledDda && difficultyConfig.showDebugOverlay)
                DifficultyDebugOverlay.Draw(ddaDebugSummary);
        }
#endif

        public void CheckGameOverCondition()
        {
            if (gameOverConfirmed || GridBoard.Instance == null)
            {
                return;
            }

            var manager = BlockBlast.Managers.GameManager.Instance;
            if (manager != null && manager.IsInputLocked)
            {
                return;
            }

            bool hasPiece = false;
            bool canPlaceAny = false;
            for (int i = 0; i < currentShapes.Length; i++)
            {
                if (currentShapes[i] != null)
                {
                    hasPiece = true;
                    if (GridBoard.Instance.CanPlaceShapeAnywhere(currentShapes[i].ShapeData))
                    {
                        canPlaceAny = true;
                        break;
                    }
                }
            }

            if (hasPiece && !canPlaceAny)
            {
                gameOverConfirmed = true;
                difficultyState.NoMoves();
                if (manager != null)
                {
                    manager.ConfirmGameOver();
                }
                else
                {
                    GameEvents.TriggerGameOver();
                }
            }
        }
    }
}
