# Core Gameplay audit — trước refactor

Graph tập trung vào dependency thực tế của Core, không phải lời khẳng định mọi type trong project đã không còn coupling vòng.

```mermaid
flowchart TD
  ShapeData --> ShapeRuntimeData
  ShapeRuntimeData --> ShapeData
  TrayManager --> ShapeData
  TrayManager --> HandSelector
  HandSelector --> HandViability
  HandViability --> BoardModel
  HandSelector --> BoardOpportunity
  BoardOpportunity --> BoardModel
  TrayManager --> DraggableShape
  DraggableShape --> TrayManager
  DraggableShape --> GridBoard
  DraggableShape --> PieceView
  DraggableShape --> UITheme
  DraggableShape --> AudioManager
  GridBoard --> GridCell
  GridCell --> BoardModel
  GridCell --> CellView
  GridBoard --> BoardModel
  GridBoard --> CompletedLinePreview
  GridBoard --> GameManager
  GridBoard --> GameEvents
  GameManager --> GameEvents
  GameManager --> PlayerPrefs
  GameManager --> GameStateManager
  GameStateManager --> GameEvents
  GameEvents --> GameHUD
  GameEvents --> ClearPresentation
  GameEvents --> BubblePopEffectPlayer
  GameEvents --> AudioManager
  GameEvents --> ComboEnvironment
  GameEvents --> DragonMascot
  GameOverController --> GridBoard
  GameOverController --> TrayManager
  GameOverController --> GameManager
  GameOverController --> RewardedGameplay
  GameOverController --> AdsManager
  RewardedGameplay --> RewardedProvider
  RewardedGameplay --> GameOverController
  SettingsPanel --> GameManager
  SettingsPanel --> DraggableShape
  PlaySceneLoader --> AdsManager
```

Các cạnh từ GameEvents tới presentation là luồng subscribe/dispatch. Về type, payload GameEvents còn tham chiếu GridBoard/ClearedCellInfo nên đã có vòng type, không đồng nghĩa callback chạy đệ quy. Source/Factory của Shape và vòng Tray/input có hợp đồng cụ thể; không ép xóa bằng interface mới.

| Dữ liệu | Chủ sở hữu chính | Bản sao/adapter hợp lệ |
| --- | --- | --- |
| Occupancy | BoardModel.occupied | GridCell.IsOccupied đọc model khi bind; localOccupied hỗ trợ cell chưa bind/legacy |
| Runtime board/view | GridBoard.grid, authoredCells | Row/Col, Sprite/Color, temporary preview và snapshot VFX |
| Shape gốc | ShapeData assets | 17 assets sinh 41 hướng, không phải 41 asset riêng |
| Hướng được chọn | ShapeRuntimeData | Matrix normalized, Cells read-only, Key; không reroll trong view |
| Spawn/DDA | TrayManager + HandSelector/DifficultyState | Clock/budget và RNG gốc được bảo vệ |
| Hand | TrayManager.currentShapes | spawnedShapes dùng để cleanup cả object đang chờ Destroy, không phải hand thứ hai |
| Drag | DraggableShape | Pointer ID, pending/lift/drag/return; rendered center là nguồn cho preview/drop |
| Score/BEST/combo | GameManager | GameHUD có số displayed để tween, không là score authority |
| Game state/timeScale | GameStateManager | GameManager.inputLocked/RewardModalOpen bảo vệ gameplay/modal; không hợp nhất trong task |
| GameOver/reset/revive | GameOverController | RewardedGameplay token/callback guards; AdsManager lifecycle giữ nguyên |

## Vấn đề xác minh được

1. GridBoard.CanPlaceShapeAnywhere gọi CanPlaceShape cho từng candidate; mỗi lần lại SyncModel toàn 64 ô. Trên board đầy, một shape có tối đa 64 lần scan x64 ô. Khi Cell đã bind, SyncModel đọc model qua getter rồi ghi lại cùng model.
2. GridBoard.ProcessCompletedLines và BoardModel.PlaceAndClear giữ hai phép phát hiện row/column đầy riêng. Preview còn có bộ lọc touched-line có chủ đích; không gộp bộ lọc này với actual clear.
3. GameManager.ScorePlacement vừa chứa quy tắc combo/gain vừa điều phối state, Save và events. Phép tính có thể tách thuần mà không thay persistence hoặc dispatch order.
4. GridBoard và GridCell đều có Model.Set trong placement/clear. Chưa xóa lệnh trước View vì ResetAnimation/CaptureVisual và event timing cần giữ nguyên; ưu tiên giảm quét lặp và tập trung detection trước.
5. TrayManager.OnShapePlaced dispatch HandChanged hai lần khi hand chưa trống. Đây là hành vi cũ có ảnh hưởng fade/availability; không bỏ event trong refactor này.
6. ShapeRuntimeData.GetMatrix là internal nhưng trả matrix mutable. Không tìm thấy mutation runtime từ caller trong source đã đọc; không đổi sang clone mọi lần gây allocation/hành vi API mới.
7. GameStateManager enum và GameManager locks có trách nhiệm khác nhau. RewardedGameplay/Settings/GameOver có nhiều nơi giải phóng modal lock theo token/lifecycle; giữ nguyên các đường SDK nhạy cảm.

## Scope đã chọn

- Board/Cell availability: làm rõ model authority và giảm đồng bộ dư, vẫn giữ compatibility của cell chưa bind.
- Actual line detection: dùng BoardModel làm nguồn rule; GridBoard tiếp tục giữ union, snapshot, view và event order.
- Score math: một immutable value C# thuần; GameManager giữ state/persistence/events và API hiện tại.
- Shape/rotation, Tray/drag architecture, GameState/Rewarded/Save: audit/test, giữ nguyên code production do đã có ranh giới phù hợp hoặc rủi ro cao.
- Không tìm thấy subsystem Level/Objective/Island Restoration gameplay riêng; Island/Dragon/Environment hiện phản ứng qua presentation/events.

## Bằng chứng baseline

Scene MainMenu và GamePlay: validator 0 issue; board 8x8, 64 authored cells, 3 slots, 17 nguồn/41 hướng. Tọa độ/spacing tác giả tại thời điểm đọc: 1.42144012 world units; không thay.

24/24 EditMode characterization đạt trên runtime cũ. Model 27,648 cases; actual adapter 492 edge/corner/rotation cases; score 11,016 cases. Benchmark no-move median 28.6168 ms /500 calls trong Editor. BEST 474 không bị reset/ghi phục hồi. Nhóm test persistence cũ có SetInt/DeleteKey thật được chủ động loại khỏi filter.
