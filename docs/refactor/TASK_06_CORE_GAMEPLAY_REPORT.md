# TASK 06 — Core Gameplay Architecture Refactoring

21/11/2026 — Sky Block Puzzle — Unity 6000.3.24f1, Android target.

**DONE trong phạm vi an toàn đã kiểm chứng:** làm rõ ownership/synchronization Board–Cell, dùng chung actual line detection và tách phép tính điểm thuần. Shape/rotation, DDA, Tray/Drag, GameState transitions, Save và SDK được audit/test hoặc giữ nguyên có chủ đích; không tuyên bố đã viết lại toàn bộ Core.

## 1. Baseline và Architecture Before Refactor

- Đọc AGENTS.md gốc, task đầy đủ, báo cáo 05.2/05.3, nguồn Core và các điểm tích hợp UI/Audio/VFX/Ads. Không có AGENTS.md con.
- Branch giữ nguyên `codex/full-project-cleanup-audit`. Git trước tác vụ: **481 deleted / 132 modified / 53 untracked entries** đã có sẵn. Không reset, stash, clean, commit, push hoặc đổi branch.
- Snapshot SHA-256 của **1.546 file** Assets/Packages/ProjectSettings; inventory **111 C#** do `_Project` sở hữu, gồm Editor/protected scripts. Không đồng nhất số file inventory với số module được sửa.
- Unity ban đầu: MainMenu Edit Mode, scene sạch, Game View index 0, runInBackground=false; khóa `BlockBlast_HighScore` tồn tại và có giá trị **474**.
- Scene thật: Board **8×8**, **64 authored cells**, **3 slot**, **17 ShapeData / 41 hướng**. Spacing tác giả đọc lúc audit là 1.42144012 world units; không đổi tọa độ/spacing.
- Baseline tests có sẵn an toàn: **17/17 PASS**. Chủ động loại 5 GameOverTests cũ có SetInt/DeleteKey thật, thay bằng characterization cô lập/đọc record; không reset BEST để chạy test.
- Trước sửa runtime: characterization **24/24 PASS**, Play baseline Mobile, Shape/GameOver/Replay và Interaction/Continue đều PASS. Bản thử đầu có lỗi chọn mẫu RNG trong test, đã sửa test trước khi refactor; expected behavior không đổi.

### Ownership và dependency thực tế

| Hệ thống | Trách nhiệm / phụ thuộc cần bảo vệ |
| --- | --- |
| BoardModel | bool[,] occupancy, CanPlace, CompletedBy, clone/copy và simulation PlaceAndClear; không cần GameObject/Scene. |
| GridCell | Adapter tọa độ, render, preview; IsOccupied đọc model khi bind. localOccupied là fallback tương thích cho cell chưa bind/legacy. |
| GridBoard | Scene/World coordinate adapter, preview/highlight, commit, clear snapshot, score/events. Trước task còn tự quét full line riêng. |
| ShapeData / ShapeRuntimeData | Asset gốc và policy → normalized orientation/matrix/read-only Cells/Key. Không reroll khi render. |
| TrayManager / HandSelector / HandViability | currentShapes sở hữu hand, spawnedShapes quản lý lifetime; DDA chọn hướng/hand và chứng minh đường đặt trên BoardModel clone. |
| DraggableShape / PieceView | Input/pointer, threshold, offset/follow, lift/return/glow. Rendered center là nguồn Preview/drop. |
| GameManager | CurrentScore, HighScore, combo/grace, coins, run sequence và input locks; PlayerPrefs/BEST và thứ tự event. |
| GameStateManager | Enum MainMenu/Gameplay/Paused/GameOver và timeScale; modal lock bổ sung thuộc GameManager/Settings/RewardedGameplay. |
| GameHUD / UIManager / BoardView / TrayController / CellView | View/tween/layout. displayed score chỉ là giá trị animation, không là score authority thứ hai. |
| GameOverController / RewardedGameplay / RewardedProvider | Popup/delay/reset/revive và request token; AdsManager giữ lifecycle quảng cáo. |
| GameEvents / Audio / ClearPresentation / BubblePop / Environment / Mascot | Dispatch presentation theo state/snapshot; không tự quyết định luật đặt hoặc tính điểm. |

Graph và bằng chứng chi tiết ở [task-06/DEPENDENCIES.md](task-06/DEPENDENCIES.md), scene/component/catalog inventory ở `scene-baseline.json`. Graph mô tả Core và event flow, không khẳng định toàn bộ codebase không có type cycle.

Các vấn đề được xác minh:

1. Availability gọi SyncModel 64 ô cho từng candidate, tối đa 64 candidate/shape. Với cell đã bind, nó đọc model qua getter rồi ghi lại chính model.
2. Actual clear trong GridBoard và simulation trong BoardModel giữ hai bản full-line detection.
3. GameManager trộn phép tính combo/gain thuần với state, Save và events.
4. Có compatibility fallback, duplicate HandChanged và các quan hệ vòng UI/Gameplay đã tồn tại; không bỏ chỉ để giảm số dòng hoặc số cạnh dependency.

Không tìm thấy subsystem gameplay Level/Objective/Build Progress/Island Restoration riêng trong source đã kiểm kê; Island/Dragon/Environment hiện thuộc presentation/event reactions.

## 2. Architecture After Refactor

```mermaid
flowchart LR
  Shape[ShapeRuntimeData] --> Drag[DraggableShape giữ nguyên]
  Drag --> Board[GridBoard adapter]
  Board --> Model[BoardModel: occupancy, validation, full-line detection]
  Cell[GridCell adapter] --> Model
  Board --> Cell
  Board --> Manager[GameManager: state, persistence, dispatch]
  Manager --> Math[PlacementScore: immutable pure calculation]
  Manager --> Save[PlayerPrefs giữ nguyên]
  Board --> Events[GameEvents giữ nguyên]
  Manager --> Events
  Events --> View[HUD, Audio, VFX, Mascot, Environment]
```

- **Board authority:** bound Cell đọc BoardModel; SyncModel chỉ copy đối với adapter chưa bind/khác binding hoặc tọa độ, giữ compatibility. Availability đồng bộ một lần rồi duyệt cùng predicate Model.CanPlace, cùng thứ tự r/c.
- **Line rules:** BoardModel.FindCompletedLines và simulation dùng chung MarkCompletedLines. Caller nhận danh sách riêng theo thứ tự tăng dần; detection không clear occupancy. GridBoard vẫn giữ union/snapshot/render/score/event coordination.
- **Score:** internal readonly struct PlacementScore nhận dữ liệu, trả Combo/NoClearTurns/PerfectClear/Gain; không singleton, Unity Object, event, Save hoặc score tổng thứ hai. GameManager giữ mọi state write và side effect.
- Không thêm Manager, interface, DI, EventBus hoặc State Pattern. Không di chuyển/đổi tên component/script. Dependency mới là GameManager → PlacementScore; các vòng có hợp đồng hiện có không bị viết lại tùy tiện.

## 3. Refactoring Details theo module

| Module / status | Vấn đề → thay đổi / quyết định | File / rủi ro / kiểm chứng |
| --- | --- | --- |
| Board — DONE | Sync lặp và authority không rõ trong code → bỏ copy model vào chính nó, availability sync một lần. | GridBoard.cs; GridCell.cs hỗ trợ predicate. Rủi ro vừa vì Core; 27.648 model cases, 492 actual validation cases, Play 41 hướng và benchmark trước/sau. |
| Cell — DONE trong scope binding | Bound và local fallback có vai trò khác nhau → thêm internal IsBoundTo(model,row,col), không đổi getter/SetOccupied/BindModel hoặc renderer. | GridCell.cs. Rủi ro thấp; cả bound/unbound, model write, fallback, preview/highlight và reset đều được pin bằng tests. |
| Block — SKIPPED architecture change | Runtime data/view/input đã có ranh giới; không tạo state machine/manager mới. | Production giữ nguyên; 41 hướng, unplaceable/invalid/return/glow/placement regression PASS. |
| Shape — DONE audit/test; SKIPPED mutation | 17 nguồn tạo 41 hướng chuẩn hóa, đối xứng loại trùng; không đổi data/policy/RNG/selection. | ShapeData.cs, ShapeRuntimeData.cs và assets giữ hash. Connectivity, bounds, số cell và 1.700 runtime samples PASS. |
| Tray — SKIPPED architecture change | currentShapes và spawnedShapes phục vụ hand/lifetime khác nhau; giữ điều kiện refill 3 slot. | TrayManager/TrayController không sửa; Play initial hand, remove/replay/continue đúng 3 piece. |
| Drag & Drop — DONE regression; SKIPPED refactor mới | Cảm giác vừa nâng cấp nhạy cảm → giữ nguyên mọi công thức/offset/threshold/follow/timing và coordinate conversion. | DraggableShape/UITheme không đổi byte; tap, quick drag, smoothing, cancel, overlap/outside, pause, popup và transition PASS trong Editor. |
| Placement — DONE | Dùng cùng Model.CanPlace; không tạo rule thứ hai. | GridBoard availability path; private coordinate/predicate và TryPlaceShape giữ body cũ. Invalid placement vẫn atomic. |
| Line Clear — DONE | Hai detector → một rule trong BoardModel; không gộp sai touched preview với actual global full lines. | BoardModel.cs/GridBoard.cs. Rủi ro vừa; thêm 256 actual seeded cases trước sửa; union, sorted snapshot, score-before-VFX và clear suffix giữ nguyên. |
| Score/BEST — DONE math; SKIPPED persistence change | Tách rule khỏi orchestration; giữ CurrentScore/HighScore ở GameManager. | GameManager.cs + PlacementScore.cs. 11.016 progression cases, 72 pure boundary cases; invalid/modal lock, event order, 341 cross và 2.861 full-board clear đúng baseline. UpdateRecord và persistence methods không đổi. |
| GameState/GameOver — DONE audit/regression; SKIPPED architecture change | State enum/timeScale và modal locks có hợp đồng/lifecycle khác nhau; không hợp nhất khi chưa có nhu cầu migration. | Source GameState/GameOver/Rewarded/Save/Ads giữ hash. Idempotent GameOver, lock/reset/Continue/Replay và scene startup PASS trong phạm vi test. |

### Công thức điểm được bảo toàn

- Có line: combo = min(8, combo cũ + 1), no-clear turns = 0.
- Không có line: no-clear turns = min(3, cũ + 1); tới 3 thì combo = 0.
- Perfect clear khi lineCount > 0 và Board rỗng.
- Gain = cellCount + 10 × lineCount² × combo mới + (perfect clear ? 300 : 0).
- Coins vẫn tăng 15 × lineCount. BEST vẫn max(BEST trong bộ nhớ, PlayerPrefs cũ, CurrentScore); chỉ ghi khi lớn hơn giá trị lưu.
- Guard input lock, cellCount <= 0 và lineCount < 0 giữ nguyên. Không đổi key `BlockBlast_HighScore`, schema hoặc thời điểm lưu.

### Files đã sửa/tạo

**Runtime sửa:**

- `Assets/_Project/Scripts/Gameplay/Grid/GridCell.cs`
- `Assets/_Project/Scripts/Gameplay/Grid/GridBoard.cs`
- `Assets/_Project/Scripts/Gameplay/Grid/BoardModel.cs`
- `Assets/_Project/Scripts/Core/Managers/GameManager.cs`

**Runtime mới:** `Assets/_Project/Scripts/Core/Managers/PlacementScore.cs` + Unity-generated `.meta`.

**QA mới:** `Assets/_Project/Editor/CoreGameplay06Checks.cs`, `Assets/_Project/Tests/Editor/CoreGameplay06Tests.cs` và hai `.meta`. Fixture tắt GameObject, cô lập singleton/delegates, score tổng thử nghiệm âm để kiểm tra gain mà không vượt record thật; đọc/xác minh PlayerPrefs, không SetInt/DeleteKey.

**QA sửa:** BlockInteractionChecks.cs, MobileDragPlayChecks.cs, ShapeLibraryPlayChecks.cs. Thêm RunReadOnlyRecord() và guard record đủ cao cho các kịch bản (9/341/315); giữ Run() cũ và toàn bộ gameplay assertions. Các lượt TASK 06 dùng mode đọc/xác minh BEST, không ghi phục hồi. Không chạy DDAPlayChecks cũ vì fixture đó reset record thật về 100.

**Public API / serialization:** 98/98 runtime type contracts đã có giữ nguyên public methods/constructors và serialized field name/type. Chỉ thêm một internal value type. Không sửa existing `.meta`, asmdef/asmref, Scene, Prefab, UnityEvent, AnimationEvent, import settings hoặc serialized references. Source-sensitive methods và clear suffix được đối chiếu riêng trong `preserved-methods.json/.txt`.

## 4. Testing Evidence và Definition of Done

| Giai đoạn / kiểm tra | Status / bằng chứng trong task-06 |
| --- | --- |
| 06.1 — Audit/baseline | DONE — inventory, dependency graph, scene/catalog, API contracts và snapshot/rollback. |
| 06.2 — Tests trước runtime change | DONE — baseline 17/17; characterization 24/24; ba Play harnesses baseline PASS. |
| 06.3 — Board/Cell | DONE — compile, 24/24 tests và Mobile Play 41 hướng PASS; `phase-06-3-editmode.json`, `phase-06-3/mobile-drag.json`. |
| 06.4 — Shape/Block | DONE audit/verification; SKIPPED production mutation do ranh giới hiện tại phù hợp và phải giữ RNG/data. |
| 06.5 — Tray/Drag | DONE regression; SKIPPED đổi architecture/feel mới. Giữ source/config nguyên vẹn. |
| Trước 06.6 | DONE — 25/25 với 256 actual-clear cases trên code detection cũ; `clear-characterization-before.json`. |
| 06.6 — Actual/simulation detection | DONE — 26/26, direct ownership/read-only/reuse tests, Shape Play 41 hướng/GameOver/Replay; `phase-06-6-editmode.json`, `phase-06-6/`. |
| 06.7 — Score result | DONE — 27/27, 0 failed/skipped; `phase-06-7-editmode.json`. |
| Final Mobile Play | DONE — 41 hướng, bốn hướng pointer movement, tap/deadzone, clearance, smooth/unscaled follow, quick release, foreign pointer, invalid return, cross highlight/clear, pause; `play-after/mobile-drag.json`. |
| Final Interaction Play | DONE — placement một lần, bounce/flash restore, preview khi bounce, reset/cancel, GameOver/Continue sinh 3 piece; `play-after/block-interaction.txt`. |
| Final Shape/Replay Play | DONE — 41 hướng, cell count/drag size/preview/occupancy/score/overlap; long-line clear 315; GameOver/Replay sau đóng interstitial mô phỏng; `play-after/shape-library.txt`. |
| Popup khi kéo | DONE — Settings mở khóa modal, hủy drag/return, xóa preview/highlight; đóng mở input lại; `play-after/popup-during-drag.json`. |
| Transition khi kéo | DONE — về MainMenu không còn runtime DraggableShape cũ, BEST 474; `play-after/scene-transition-during-drag.json`. |
| MainMenu Play double invocation | DONE — một GamePlay, 64 cell, 3 piece, score 0, một GameManager, input mở, record 474; `play-after/menu-loading-gameplay.json`. Không kiểm tra/chụp từng frame animation Loading overlay. |
| Scene references | DONE trong phạm vi validator — MainMenu/GamePlay 0 issue trước/sau; `scene-baseline.json`, `scene-contracts-after.json`. Không khẳng định mọi dynamic string reference/SDK asset đã được scan hết. |
| API / serialization | DONE — 98 existing contracts nguyên vẹn; `api-serialization-verification.json`. |
| Existing file preservation | DONE — 1.539/1.546 file baseline nguyên byte, chỉ 7 C# có sẵn đổi; thêm 3 C# + 3 meta của task; không mất file baseline. |
| 06.8 — Final integration | DONE trong scope Editor đã ghi rõ; không còn module code dang dở. |

### Hiệu suất có bằng chứng

No-move benchmark cô lập trong **Editor**, 5 mẫu × 500 calls trên Board đầy:

- Trước: median **28.6168 ms / 500 calls**.
- Sau 06.3: median **1.4855 ms / 500 calls**.

Giảm scan/sao chép dư được xác minh; không quy đổi số này thành FPS, mức tăng trên Android hoặc zero-GC. Không triển khai pooling mới. Files: `availability-before.json`, `availability-after-phase-06-3.json`.

### Giới hạn test

- **NOT TESTED:** native Android Touch, APK/AAB/IL2CPP/build, CPU/GC trên thiết bị, cold restart và native/live rewarded/banner/interstitial. `adb devices -l` trả danh sách trống.
- Play tests dùng handler/pointer events tổng hợp trong Unity Editor/Device Simulator, viewport thực **1284×2778**. Preset GameView 540×1170 bị Simulator override, nên không tính thành test 540. Không chạy lại ma trận nhiều resolution trong TASK 06; source drag/layout/config và tọa độ giữ byte/body cũ, không lấy kết quả task trước làm test mới.
- Continue test chạy completion method được phép của controller; không chứng minh earned/cancelled/late SDK callbacks bằng native ads. Replay có đóng SDK Editor mock; không dùng live ads.
- Các trường hợp thay record thật sang 0/100/1000/missing key: **SKIPPED** trong TASK 06 để bảo vệ dữ liệu. Persistence code không đổi, record 474 được đọc lại qua scene loads và giữ nguyên cuối task.
- Audio được bảo vệ qua event order/code/asset hashes và playback integration sẵn có trong scene; không đo chất lượng âm thanh/haptic vật lý hoặc tách một bộ test Audio preferences trong task này.

## 5. Remaining Issues và rủi ro

| Vấn đề còn lại | Quyết định / bước chuyên biệt nếu cần |
| --- | --- |
| GridBoard/Cell còn hai lệnh ghi cùng Model trong commit/clear | SKIPPED xóa write trước View vì ResetAnimation/CaptureVisual và callback timing cần bảo toàn. Không phải hai nguồn occupancy độc lập khi đã bind. |
| localOccupied fallback và BindModel(null) có semantics legacy | Giữ nguyên API và pin bằng test; bỏ fallback cần migration/contract riêng. |
| Tray HandChanged có dispatch lặp khi hand chưa trống | Giữ nguyên để không đổi fade/availability/event timing; xử lý riêng nếu được duyệt với subscriber-count regression. |
| ShapeRuntimeData.GetMatrix trả internal mutable matrix | Không tìm thấy caller runtime sửa matrix; không clone mỗi hot-path call hoặc đổi API trong scope này. |
| Modal/state responsibilities phân tán giữa Settings/Rewarded/GameOver | Đã audit/kiểm tra lock/reset; không thay SDK/state architecture hoặc tạo manager mới. |
| DDA có wall-clock search budget | Không sửa code/config/RNG. Không hứa cùng seed sẽ cho cùng hand khi wall-clock timeout khác nhau; đây là đặc tính có sẵn. |
| MenuPresentation Animator state không tìm thấy | Warning baseline từ protected folder; SKIPPED sửa animation/controller. |
| ClearPresentation.camera CS0108 / Unity AI NoSubscription | Lỗi/cảnh báo đã có; không đổi identifier/SDK/package ngoài scope. Console cuối còn NoSubscription. |

Trong quá trình xây QA có lỗi compile fixture CS1628/CS0019 và lỗi lấy mẫu RNG trong lambda; đều đã sửa trước khi refactor runtime. Một lượt audit đọc JSON UTF-8 theo codepage Windows tạo false path differences; đã đọc lại đúng UTF-8, xác nhận không có rename/missing baseline asset. Không thực hiện thao tác sửa asset từ kết quả sai đó. Không còn FAILED chưa xử lý do code task ở cuối phiên.

Trong khi làm task xuất hiện ngoài phạm vi hai file `Assets/_Project/_Assets/SkyIslandMainMenu/giao dien moi.png` và `.meta`. Đã giữ nguyên, ghi riêng `external-additions.json`; không đưa vào patch/rollback hoặc coi là tài nguyên do task tạo. Mọi file đã tồn tại ở sáu thư mục bảo vệ giữ hash gốc.

## 6. Trạng thái cuối, chạy lại và rollback

**DONE trong phạm vi Editor đã kiểm chứng.** Không tự bắt đầu task khác. Không cần gán thêm Inspector reference hoặc migrate Scene/Prefab.

- Unity trả về **MainMenu Edit Mode**, scene không dirty/không compiling, Game View index 0 và custom sizes về trạng thái ban đầu, runInBackground=false. BEST vẫn **474**.
- Mở `Assets/Scenes/MainMenu.unity` để thử Play flow, hoặc `Assets/Scenes/GamePlay.unity` để thử Board/Tray. Các giá trị drag cũ giữ nguyên trên GameplayTheme.
- NUnit: chọn CoreGameplay06Tests trong Test Runner; filter an toàn đã lưu tại `task-06/test-filter.json`. Không chọn Run All nếu không muốn chạy các fixture persistence cũ ghi/xóa khóa thật.
- Output QA cũ tại Captures/docs được sao lưu và khôi phục byte; bằng chứng TASK 06 nằm riêng trong `task-06/`.
- `task-06/task-only.patch` chứa riêng 7 file C# đã sửa và 6 file C#/meta do task thêm. `Temp/Task06Baseline/` giữ source trước sửa; `Temp/Task06Phase3/` giữ checkpoint sau module đầu. Unity có thể xóa Temp khi restart, nên patch/hash persistent trong docs là bằng chứng rollback lâu dài.
- Hoàn nguyên bằng review các hunk của task, chỉ loại bỏ file mới do task sở hữu nếu chủ dự án yêu cầu. Không reset/stash/clean toàn repo, không lấy HEAD ghi đè vì có nhiều thay đổi từ trước. Không đụng hai ảnh/meta thêm ngoài task. Nếu file đã được sửa tiếp, phải merge thủ công thay vì áp ngược patch mù.

Các bước còn cần chủ dự án thực hiện nếu muốn nghiệm thu native: kết nối thiết bị Android, build cấu hình test phù hợp, kiểm tra cảm ứng/rotation/pause/resume, VFX/audio và quảng cáo test trên thiết bị. Chưa tạo bản build và chưa tuyên bố sẵn sàng phát hành.
