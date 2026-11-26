# TASK 05.3 — SOLID & OOP Architecture Refactoring

20/11/2026 — Sky Block Puzzle — Unity 6000.3.24f1, Android target.

**Hoàn thành phạm vi an toàn:** audit mã dự án và refactor một module dự báo
completed lines của drag preview. Không tuyên bố toàn bộ kiến trúc đã đạt SOLID;
các module nhạy cảm được audit và giữ nguyên. Không tự bắt đầu task tiếp theo.

## 1. Baseline và quy trình

- Đã đọc AGENTS.md gốc, toàn bộ task, báo cáo 05.1/05.2. Không có AGENTS.md con.
- Branch giữ nguyên `codex/full-project-cleanup-audit`, HEAD `af13fbf`. Không dùng
  HEAD làm bản ổn định giả định hoặc làm nguồn ghi đè code hiện tại.
- Git trước tác vụ: 485 deleted, 119 modified, 41 untracked entries đã tồn tại.
  Các file chuyển thư mục từ đợt trước, gồm GridBoard, còn nằm trong vùng untracked;
  vì vậy Git diff đơn thuần không thể hiện đầy đủ delta của task này.
- Đã lưu status/diff, SHA256 của 1.536 file Assets/Packages/ProjectSettings và sao
  lưu byte hiện tại của C#/Scene/Prefab/asmdef ở `Temp/Task053Baseline`.
- Đã kiểm tra Unity MCP, Edit Mode, MainMenu không dirty; record ban đầu 474.
- Baseline NUnit 11/11 PASS. Thêm characterization trước khi sửa runtime,
  chạy 18/18 PASS rồi mới refactor. Sau refactor 22/22 PASS.
- Quy trình thực tế: baseline → audit/dependency → ưu tiên → test code cũ → tách
  một module → compile/tests/diff/contract → DoD → quyết định giữ các module còn lại.
  Không refactor đồng thời nhiều hệ thống.
- Không reset, clean, stash, commit, push, chuyển branch hoặc cài/gỡ package.

## 2. Architecture audit

Chi tiết từng hệ thống, bằng chứng class/method/path, ownership, dependency,
API, event, lifecycle và side effect ở
[`task-05-3/ARCHITECTURE_AUDIT.md`](task-05-3/ARCHITECTURE_AUDIT.md).

- Đọc/kiểm kê 119 C# trong Assets: 106 file do `_Project` sở hữu, gồm 13 file ở
  thư mục được bảo vệ; 13 file SDK/tutorial ngoài phạm vi sửa.
- Graph semantic gồm 119 class/struct/interface declarations trước, 122 sau:
  thêm một runtime class nội bộ và hai test class. Enum/value contracts và asset
  dữ liệu hiện có không bị sửa. Graph không mô hình hóa mọi reference runtime.
- Dùng source/defines/references do Unity CompilationPipeline cung cấp để phân
  giải type; không chỉ kết luận từ tên file. JSON chứa member/lifecycle/event/
  serialized field và các truy cập singleton để review thêm.
- 447 cạnh type của dự án trước, 448 sau. Cạnh mới duy nhất:
  `GridBoard → CompletedLinePreview`; class mới không phụ thuộc hệ thống khác của
  project. Nó dùng `Vector2Int` như dữ liệu tọa độ, không dùng Unity Object/Scene.
- Năm nhóm phụ thuộc vòng theo type đã tồn tại giữ nguyên. Không đồng nhất type
  cycle với lỗi recursion runtime. Hai nhóm ShapeData/runtime và effect/config
  có lý do factory/prefab; các nhóm UI/Gameplay/Audio cần đánh giá riêng.
- Không tìm thấy subsystem Level/Objective/Island Restoration riêng trong source
  đã kiểm kê; island hiện là phần presentation. Không triển khai cơ chế mới.

```mermaid
flowchart LR
  Drag[DraggableShape] --> Board[GridBoard facade hiện có]
  Board --> Preview[CompletedLinePreview mới]
  Board --> Cells[GridCell / CellView]
  Board --> Model[BoardModel occupancy]
  Board --> Score[GameManager score / record]
  Board --> Events[GameEvents]
  Events --> Effects[ClearPresentation / BubblePop / Audio]
```

Sơ đồ trên chỉ diễn tả luồng liên quan thay đổi; graph JSON và audit ghi cả các
cạnh ngược hiện có, không giả định toàn bộ codebase đã trở thành đồ thị một chiều.

## 3. Thay đổi thực tế

| File trong Assets/_Project | Thay đổi |
|---|---|
| `Scripts/Gameplay/Grid/GridBoard.cs` | Trong private SimulateAndHighlightLines, thay nguyên khối quét line bằng CompletedLinePreview; vẫn tự dựng snapshot, áp footprint, tạo union GridCell và gọi highlight theo trình tự cũ |
| `Scripts/Gameplay/Grid/CompletedLinePreview.cs` — mới | Internal sealed C# class: quét snapshot và lọc hàng/cột có footprint chạm tới; kết quả Rows/Columns read-only, không giữ input hoặc trạng thái board/view |
| `Tests/Editor/LinePreviewTests.cs` — mới | 7 characterization cases, trong đó một case chạy 160 board mẫu seed cố định; đã PASS trước khi sửa runtime |
| `Tests/Editor/CompletedLinePreviewTests.cs` — mới | 4 test kết quả read-only, không thay đổi/giữ input mutable, thứ tự line, trùng footprint, empty/incomplete input |
| Ba `.cs.meta` của file mới | Unity tự sinh khi import; không tạo lại hoặc đổi .meta có sẵn |

Không sửa file runtime nào khác; không sửa test cũ, public component, serialized
field, namespace, asmdef, asset data, Scene hoặc Prefab. Báo cáo/bằng chứng nằm ở
`docs/refactor/task-05-3`; tool phân tích và bản sao rollback nằm trong `Temp`.

## 4. Vì sao tách module này

Trước: GridBoard.SimulateAndHighlightLines vừa tính line trên bool matrix, vừa
chọn GridCell/điều khiển renderer. Muốn kiểm thử phép dự báo phải dựng component.

Sau: phần tính toán nhận hai input tường minh và trả kết quả chỉ đọc. GridBoard
tiếp tục làm adapter giữa gameplay và view, giữ method/public API cũ. Có thể test
phép tính mà không dựng GameObject/Prefab hoặc chạm singleton, event, score/Save.
Method tích hợp giảm từ 77 xuống 40 dòng; độ dài là chỉ báo phụ, lợi ích chính là
ranh giới trách nhiệm và khả năng kiểm thử độc lập.

- **SRP/cohesion:** tách đánh giá line khỏi hiển thị highlight.
- **Encapsulation/composition:** GridBoard sử dụng kết quả của class nội bộ;
  không thêm bản sao mutable state hoặc cho caller sửa danh sách kết quả.
- **Dependency:** input được truyền trực tiếp; không thêm global state, singleton,
  interface, manager, DI container, inheritance hoặc EventBus.
- OCP có một ranh giới tính toán nhỏ; không xây framework mở rộng giả định.
  Không ép áp dụng LSP/ISP khi không có vấn đề inheritance/interface được xác minh.
  RewardedProvider và các hợp đồng nhạy cảm hiện có được giữ nguyên.
- Không có giải pháp đơn giản hơn bằng chỉ extract private method: cách đó vẫn
  gắn test phép tính với MonoBehaviour/GridCell. Một class nội bộ nhỏ đủ để tách
  ranh giới này, không cần nhiều tầng abstraction.
- Chi phí: thêm đối tượng kết quả và hai read-only wrappers khi target preview
  thay đổi. Cache target hiện có giữ nguyên. Chưa đo GC/frame time trên Android;
  không tuyên bố cải thiện hiệu suất hoặc zero-allocation.

Thuật toán giữ nguyên: snapshot → footprint → quét hàng tăng dần → quét cột tăng
dần → chỉ chọn line được chạm → union/dedup cell → highlight. Không thay đổi RNG,
coroutine, timing, placement, actual clear, score/combo hoặc game-over detection.

## 5. Kiểm thử và xác minh đã thực hiện

| Kiểm tra thực tế | Kết quả / bằng chứng trong task-05-3 |
|---|---|
| Unity import và C# compilation | PASS, compile/reload kết thúc; không có compiler error mới; editor-state-after.json |
| NUnit baseline trước thêm test | 11/11 PASS; editmode-baseline.json |
| Characterization trên code runtime cũ | 18/18 PASS; characterization-before.json |
| NUnit sau refactor | 22/22 PASS, 0 skipped; editmode-after.json |
| Phép tính mới | 4 test độc lập PASS; kết quả immutable/read-only, input không đổi, ascending order, empty/incomplete và duplicate footprint |
| Tích hợp highlight | Row, column, cross intersection một lần, nhiều row/column, full line không được chạm, footprint rỗng, 160 seeded boards, cleanup và occupancy bất biến PASS |
| Regression có sẵn | 8 nhóm placement/invalid/outside/rotation orientation/preview cache/clear/score synchronization PASS trong NUnit |
| Sprite + BubblePop tests | Sprite selection/fallback, bounded pool, clear snapshot/event-order/occupancy PASS trong NUnit |
| Score/record checks | Gains 4/14/45/124/314/14, combo grace/cap, invalid count, record/reset PASS; scoring-checks.txt. Record fixtures 0/474/1000/missing key phục hồi dữ liệu |
| Block Interaction — Play Mode | Drag lift, invalid/outside return, cancel/repeat, đặt đúng một lần, bounce/flash, clear/reset/GameOver/Continue cleanup và 3 piece PASS; block-interaction-playmode.txt |
| Line Clear — Play Mode | Preview trên fill/ghost, multiple/cross, failed-drop/commit cleanup, 3-line và 16-line perfect clear, score/combo, snapshot/wave order, bounded pool/reset/Continue PASS; line-clear-playmode.txt |
| UI lifecycle — Play Mode | 5 vòng Settings mỗi scene, external hide/disable, một listener, raycast/scale; GameOver interruption/replay; double Play và Loading activation với 3 piece PASS; ui-lifecycle-playmode.txt |
| LevelPlay — Play Mode Editor simulation | Banner MainMenu, không lộ ở Gameplay, Continue close-before-reward, Replay interstitial/reset, về menu banner lại PASS; levelplay-playmode.txt |
| Reward request/config harness | 7 checks PASS; reward-request-checks.txt. Không gọi SDK thật trong bài này |
| Audio — Play Mode | Actual AudioSource, mute/volume/preferences ở Awake mới, một click/placement/clear/GameOver, singleton qua scene PASS; audio-playmode.txt |
| Reference validator | MainMenu và GamePlay 0 issue trong phạm vi validator; scene-contracts-after.json. 24 prefab giữ nguyên đúng 3 issue baseline |
| Source/API/schema | 119 hợp đồng type cũ nguyên vẹn; đối chiếu token toàn GridBoard sau inline helper, 4 cấu hình defines PASS; source-verification.json |
| Graph | 5 SCC groups trước/sau giống nhau; class mới không có cạnh tới module khác; architecture-before/after.json |
| Assets/config preservation | 1.535/1.536 file cũ khớp hash, duy nhất GridBoard.cs thay đổi; không mất file baseline, thêm đúng 3 C# + 3 .meta; preservation-verification.json |

Đã xem screenshot GamePlay và preview-cross của lần Play này: board/tray/HUD vẫn
hiển thị, highlight đúng union hàng/cột. Screenshots được lưu cùng bằng chứng.
Các harness Play là kiểm tra tự động trong Editor, không phải NUnit PlayMode
suite hoặc kiểm thử touch thủ công trên thiết bị.

Các output QA cũ dùng path cố định được sao lưu và phục hồi byte sau khi lưu kết
quả riêng cho 05.3. Captures chứa ảnh test sinh ra; không phải asset game. Không
save scene trong quá trình kiểm tra. Kết thúc ở MainMenu Edit Mode, scene không
dirty, runInBackground phục hồi false, High Score vẫn **474**.

### NOT TESTED

- Build APK/AAB, IL2CPP, native dependencies hoặc ads trên thiết bị Android.
- Native rewarded/interstitial/banner, mạng thật/offline/resume hoặc CMP/pháp lý.
  Chỉ chạy SDK Editor simulator và request lifecycle checks hiện có.
- Haptic vật lý, âm lượng cảm nhận trên loa thiết bị, notch/touch trên nhiều máy.
- Full catalogue mọi hướng xoay/DDA simulation riêng trong lần này; source/data
  được bảo toàn bằng hash, orientation/placement có trong regression đã chạy.
- Cold restart ứng dụng trên mobile, soak test dài, profiling CPU/GC/frame time.
- Không tuyên bố mọi reference runtime/string/asset ngoài validator đã được chứng minh.

## 6. Definition of Done và quyết định phạm vi

Module dự báo completed lines đạt DoD:

- Trách nhiệm tính toán và render rõ hơn; không thêm dependency vòng/global state.
- API/private entry point cũ, field schema, Scene/Prefab identity giữ nguyên.
- Không thay gameplay hoặc trình tự placement/clear/score; token equivalence và
  các bài Edit/Play bảo vệ kết quả.
- Đã review diff riêng, compile/tests đạt trong phạm vi ghi rõ; rollback riêng có
  baseline/patch/hash. Không còn code dang dở của module này.

Không chọn module tiếp theo: các ứng viên UI/Audio/GameOver/Tray còn lại liên quan
Save, modal lock, callback thứ tự, timing hoặc migration Scene/Prefab. Lợi ích của
việc tách thêm chưa vượt rủi ro trong phạm vi cấm hiện tại. Đây là quyết định giữ
nguyên có chủ đích, không báo các hệ thống đó đã được refactor hoặc đạt SOLID.

## 7. Lỗi cũ và backlog riêng

| Vấn đề / vị trí | Mức ưu tiên, hướng tiếp theo |
|---|---|
| MenuPresentation.PlayReaction/Restore gọi Depart/Idle; ExplorerMenu.controller dùng ExplorerDepart/ExplorerIdle | P1 bug riêng đã xác minh trước task; protected folder, không tự sửa animation/controller. Cần task sửa mapping và regression menu |
| Protected GameplayPiece.prefab: Image.m_Material; Prefabs/Shapes/BlockCell2D.prefab và Square.prefab: SpriteRenderer.m_Sprite | P1 reference repair riêng. 3 issue trước/sau giống nhau. Không đoán asset thay thế hoặc sửa prefab trong task này |
| ClearPresentation.camera CS0108 | Warning cũ. Giữ identifier vì task không yêu cầu rename/serialization migration |
| Unity AI NoSubscription | Lỗi dịch vụ Editor có sẵn, không phải C# compiler error của game; không sửa SDK/package |
| SettingsPanel/Haptics dependency ngược; AudioManager → Haptics → SettingsPanel | P2, ranh giới read setting nhỏ trong task audio/settings riêng; bảo vệ key/default/toggle/pulse timing |
| GameOverController ordered reset/revive có nhiều dependency; SettingsPanel kết hợp modal/navigation/settings | P2, bổ sung characterization về cancellation/scene unload trước khi cân nhắc tách coordinator; không thêm manager hình thức |
| GridBoard còn init/reflow/clear/score orchestration; GridCell ↔ CellView; GameEvents payload chứa GridBoard | P3, nhiệm vụ presentation/model boundary riêng, cần test event order, Animator/Prefab identity và migration tương thích |
| TrayManager/HandSelector/HandViability nhiều state và budget | P3, chỉ tách khi có proof RNG/search deadline/phân phối hand; giữ nguyên thuật toán |
| AdsManager và Save/PlayerPrefs phân bố nhiều nơi | HIGH_RISK, chỉ audit trong 05.3. Task riêng, không thay LevelPlay/UMP/COPPA hoặc schema để làm gọn code |

## 8. Diff và rollback riêng

- Delta chỉ của task: `task-05-3/task-only.patch`, snapshot/hash:
  `baseline-hashes.json`, `applied-hashes.json`, `preservation-verification.json`.
- Bản gốc GridBoard trước task:
  `Temp/Task053Baseline/Assets/_Project/Scripts/Gameplay/Grid/GridBoard.cs`.
  Không dùng HEAD vì path/code hiện tại có thay đổi chưa commit từ trước.
- Khi cần rollback, dừng Play, kiểm tra hash hiện tại khớp applied-hashes để không
  ghi đè chỉnh sửa phát sinh sau task; phục hồi **chỉ** GridBoard từ bản sao trước
  task. Gỡ đúng CompletedLinePreview và hai test mới cùng .meta do task tạo nếu
  vẫn khớp hash và không có reference mới. Không tự thực hiện rollback trong task.
- Giữ mọi file/deletion/refactor đợt trước; không đảo toàn bộ working tree hoặc
  áp patch Git diện rộng. Runtime script/meta cũ giữ nguyên GUID/FileID.

Không cần kéo thả reference trong Inspector. Chạy thử từ
`Assets/Scenes/MainMenu.unity` hoặc `Assets/Scenes/GamePlay.unity`; class mới là
C# nội bộ, không phải Component để gắn lên GameObject.
