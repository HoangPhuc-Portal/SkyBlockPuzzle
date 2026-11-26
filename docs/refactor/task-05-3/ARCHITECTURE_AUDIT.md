# TASK 05.3 — Audit, dependency và phạm vi triển khai

Baseline 20/11/2026: branch `codex/full-project-cleanup-audit`, HEAD `af13fbf`.
485 deleted, 119 modified, 41 untracked entries đã tồn tại. Không coi HEAD là bản
ổn định đã được chứng nhận. Rollback dựa trên byte hiện tại trong
`Temp/Task053Baseline`, không lấy code từ HEAD. Đã đọc AGENTS.md gốc, task đầy đủ,
báo cáo 05.1/05.2; không có AGENTS.md con. NUnit trước sửa: 11/11 PASS.

## Bản đồ trách nhiệm và dữ liệu

`architecture-before.json` ghi từng type, path/line, dependency theo semantic model
Roslyn dùng source/defines/references của assembly Unity, public API, field,
serialized reference, lifecycle, event/listener, singleton và side effect.
`contracts-before.json` là hợp đồng source trước sửa. Graph này không thay thế
kiểm tra serialized reference, UnityEvent, reflection hoặc tải asset bằng string.

| Module / class thực tế | Sở hữu, giao tiếp và side effect | Đánh giá / quyết định |
|---|---|---|
| Grid/BoardModel | Occupancy độc lập; CanPlace, CompletedBy, PlaceAndClear; Difficulty đọc/copy để mô phỏng. Không UI/event/score | GOOD. Giữ nguyên thuật toán, không gộp simulation với runtime clear |
| Grid/GridBoard | Khởi tạo/bind cell, đổi world-grid, preview cache, dự báo line, render highlight, placement, clear, gọi score và event. Model được sở hữu tại đây; GridCell đọc/ghi model | SRP_VIOLATION, TESTABILITY_ISSUE. Chọn **chỉ tách phép dự báo line**; giữ nguyên toàn bộ commit/clear/score |
| Grid/GridCell + UI/CellView | Cell sở hữu sprite/tint/renderer; occupancy đọc từ Model khi đã bind; CellView animation trực tiếp renderer. Hai chiều GridCell ↔ CellView | TIGHT_COUPLING. Cần migration presentation riêng, không đổi component/serialized reference trong task này |
| Data/ShapeData + ShapeRuntimeData | Asset hình gốc → runtime hướng đã chọn. Runtime giữ nguồn để đọc màu/policy. Factory hai chiều có chủ đích | GOOD / CIRCULAR_DEPENDENCY về type, không có event recursion. Giữ nguyên dữ liệu/rotation |
| Shape/TrayManager | 3 slot, valid catalogue, spawn/availability, difficulty state, no-move coroutine, HandChanged. Dùng GridBoard/GameManager singleton | SRP_VIOLATION, HIGH_RISK. Không đổi RNG, search budget, spawn hay GameOver timing |
| Shape/DraggableShape + UI/PieceView + BlockTileUI | Pointer/cancel, runtime shape, parent/scale/return animation, gọi board/tray/audio. PieceView phụ thuộc trạng thái drag | TIGHT_COUPLING, HIGH_RISK. Giữ callback/tween thứ tự hiện tại |
| ShapeController | Controller legacy; chưa đủ chứng cứ runtime để loại bỏ | MINOR. Không xóa hoặc đổi API |
| Difficulty/BoardOpportunity, HandSelector, HandViability, DifficultyState, DifficultyConfig | Đọc BoardModel và shape; System.Random, Stopwatch, budget; trả hand/path/metrics. Không trực tiếp UI/SDK | GOOD về ranh giới, HIGH_RISK về hành vi. Không đổi thuật toán/timing |
| Core/GameManager | Score/combo/record/run sequence/input lock, GameOver, PlayerPrefs, GameStateManager. UI đọc qua API/event | SRP_VIOLATION, HIGH_RISK. Score/Save chỉ audit; không tách score service trong task này |
| Core/GameEvents + GameStateManager | Action payload có GridBoard, enum state; đăng ký/hủy trong lifecycle. GameManager là nguồn score; state machine là state chuyển cảnh | TIGHT_COUPLING ở payload, không phải lý do tự thay EventBus. Giữ thứ tự event |
| UI/GameOverController | Snapshot final score, popup/crown/tween, ordered reset/revive, AdsManager interstitial, board/tray/VFX/rewards/settings references | SRP_VIOLATION, HIGH_RISK. Coordinator cố ý giữ trình tự reset. Không tự tách async flow |
| UI/RewardedGameplay + RewardedProvider/MockRewardedProvider + AdMobRewardedProvider | Request token/busy, provider contract, xác nhận earned; gọi revive. Provider abstraction có implementation thật/mock | GOOD về abstraction; HIGH_RISK callbacks. Không đổi SDK/Continue |
| UI/SettingsPanel + MenuSettings | Sở hữu visibility/feedback, listener slider/toggle/navigation; PlayerPrefs; dùng Audio/GameManager/Tray/round controller. MenuSettings được bảo vệ | SRP_VIOLATION/TIGHT_COUPLING, HIGH_RISK modal và Save. Giữ nguyên UI, key và callback |
| UI/GameHUD + UIManager | Đọc score/best, event, count-up tween; UIManager còn reference scene. Không phải nơi tính điểm | MINOR. Giữ legacy field binding và singleton fallback; không đổi tên serialized field |
| UI/PlaySceneLoader + MenuPresentation | AsyncOperation activation gate, loading view, menu animation; Leave/Resume banner. MenuPresentation được bảo vệ | GOOD coordinator nhỏ; HIGH_RISK timing. Không bọc async flow vào framework mới |
| UI/BoardView, TrayController, BackgroundView | Adapter layout/theme/cell/slot; board reflow; event refresh | GOOD / MINOR. Không đổi layout/Hierarchy |
| UI/ButtonFeedback, ButtonAudio, UITween, SafeArea, UITheme | Feedback/tween/safe-area/theme với trách nhiệm hẹp; lifecycle cancel rõ ràng | GOOD. Không tạo interface chỉ cho một implementation |
| UI/Haptics | Pulse phụ thuộc SettingsPanel.HapticEnabled, kéo service âm thanh tới popup qua dependency ngược | TIGHT_COUPLING. Có thể chuyển query setting về ranh giới audio trong task riêng; hiện giữ nguyên vì Save chỉ audit |
| Core/AudioManager | Nguồn BGM/SFX persistent, event playback, volume/preferences; gọi Haptics | MINOR/TIGHT_COUPLING. Không đổi timing/volume/Save hoặc tách manager mới |
| Effects/BubblePopEffectPlayer, BubblePopEffect, Config + Core/Pool | Event snapshot → bounded pool → hiệu ứng; config tham chiếu effect prefab và effect đọc config | GOOD về ownership, type cycle config/prefab có chủ đích. Không thay config/asset |
| UI/ClearPresentation | Consume clear snapshot, sweep/particle/shake/combo/haptic; theme/config, GameManager đọc combo | SRP_VIOLATION nhưng timing nhạy cảm. Có thể tách geometry sau khi có mục tiêu kiểm thử riêng; chưa cần thêm renderer framework |
| Environment/IslandEnvironment, ComboEnvironment + settings | Fixed pool/seed, frame animation; đọc lock/combo và event board. Không sửa occupancy | GOOD về ownership / HIGH_RISK về timing. Không thay hiệu ứng |
| Mascot/DragonMascot + SpriteFrameAnimator + MenuDragonAnimation | Visual state/frame/idle/blink/reaction; đọc gameplay event. Menu art/scripts được bảo vệ | GOOD / MINOR. Giữ nguyên sprite/timing/animation |
| AdsManager, AdsConfiguration, RewardedRequest, AdPrivacyButton | Một SDK owner; init/CMP/main-thread/retry/banner/interstitial/reward; scene lifecycle. Config inspector/Resources, UMP/LevelPlay dependencies | HIGH_RISK; AdsManager nhiều trách nhiệm nhưng chỉ audit. Không thay config/SDK/COPPA |
| Editor tools + Tests | Installer ghi asset; validator/checks đọc/test; một số file trộn hai loại trách nhiệm | MINOR, HIGH_RISK cho installer. Chỉ dùng validation; không chạy installer/migration |

Không tìm thấy subsystem Level, Objective hoặc Island Restoration riêng trong
source dự án đã kiểm kê; các tên island/environment hiện là presentation. Không
triển khai tính năng giả định. Save hiện phân bố qua PlayerPrefs (record/audio/UI/
privacy), không có Save service riêng để tự thay schema.

## Chu kỳ dependency đã tồn tại

Semantic type graph có 5 strongly connected groups, lưu đầy đủ trong JSON:

1. Editor `LevelPlayMigrationChecks ↔ LevelPlaySimulatorControls`.
2. AudioManager, DraggableShape, TrayManager, ClearPresentation, GameOverController,
   Haptics, PieceView, RewardedGameplay, SettingsPanel.
3. GameEvents, GameStateManager, GridBoard, GridCell, GameManager, CellView.
4. BubblePopConfig ↔ BubblePopEffect (prefab/config contract).
5. ShapeData ↔ ShapeRuntimeData (factory/source contract).

Đây là chu kỳ **tham chiếu type**, không tự chứng minh recursion runtime hoặc
initialization loop. Không phá cycle bằng thay payload/Scene/SDK trong một lượt.

## Ưu tiên và kế hoạch tuần tự

1. **Module duy nhất được chọn: dự báo completed lines của drag preview.**
   GridBoard.SimulateAndHighlightLines hiện lẫn phép quét bool matrix/touched axes
   với HashSet<GridCell>/renderer. Tách tính toán vào C# class nội bộ, không có
   MonoBehaviour, singleton, event, score, scene reference hoặc mutable board state.
   Dữ liệu đầu vào là snapshot hiện có và footprint value-type Vector2Int; chỉ dùng
   UnityEngine cho tọa độ giá trị, không truy cập Editor/Object/Transform.
2. Viết characterization tests trên GridBoard cũ trước sửa: row, column, cross,
   nhiều hàng/cột, full line không được chạm, footprint rỗng, occupancy không đổi,
   reset/highlight cleanup, các ma trận seed cố định. Chạy baseline mới phải PASS.
3. Tách **nguyên thuật toán**, giữ vòng quét, touched filter, thứ tự row → column,
   union/dedup và renderer/event/placement/clear phía GridBoard.
4. Bổ sung tests cho class tách: kết quả read-only, không giữ/đổi input; đối chiếu
   kết quả với characterization và actual board. Giữ API/field/lifecycle hiện có.
5. Compile, NUnit, regression + Play Mode harness, kiểm tra contract/assets/hash/
   graph. DoD: không cycle mới, API/schema giữ nguyên, tests đạt, diff gọn, snapshot
   cho rollback riêng. Chỉ cân nhắc module khác sau khi DoD đạt.

Không cố tách thêm module nếu thay đổi chỉ mang tính hình thức hoặc chạm vào
Save/SDK/Scene. UI/Audio/GameOver/Tray lớn cần task riêng với test/cấu hình migration.

## Rủi ro baseline và bảo vệ

- 24 prefab có 3 contract issue đã tồn tại; snapshot riêng, không sửa asset để che.
- Console: Unity AI `NoSubscription` và Animator state không tìm thấy. Mismatch
  explorer `Idle/Depart` với controller `ExplorerIdle/ExplorerDepart` đã xác minh ở
  05.2, thuộc thư mục được bảo vệ. Không sửa trong 05.3.
- Không đổi file .meta có sẵn, Scene/Prefab/material/sprite/audio/animation, package,
  asmdef, data asset, execution order hoặc public component type/serialized field.
- Các harness có output path cố định được backup trước, copy kết quả sang bằng
  chứng 05.3 rồi phục hồi đúng byte để không ghi đè báo cáo cũ.
- NOT TESTED trước triển khai: Android device/IL2CPP/native ads/touch/haptic thật.
