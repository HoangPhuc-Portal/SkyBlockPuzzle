# TASK 05.2 — Professional Clean Code & Minor Refactoring

Ngày 20/11/2026 — Sky Block Puzzle, Unity 6000.3.24f1, Android target.

Đã hoàn thành các nhóm refactor nhỏ đã chọn và kiểm thử trong phạm vi bên dưới.
Chỉ sửa 9 script hiện có; không tạo manager, interface, base class hoặc kiến trúc
mới. Không thực hiện TASK 05.3. Các vấn đề rủi ro cao được giữ nguyên và ghi nhận.

## 1. Baseline và audit

- Branch hiện hành: `codex/full-project-cleanup-audit`. HEAD gần nhất `af13fbf`;
  chưa xác minh độc lập commit này là bản ổn định, không checkout để lấy lại code.
- Git trước tác vụ: 485 deleted, 119 modified, 39 untracked entries có sẵn.
  Không reset, clean, stash, commit hoặc push. Chỉnh sửa dựa trên byte hiện tại.
- Đã đọc AGENTS.md, task đầy đủ, báo cáo và coding convention của 05.1.
  93 script được kiểm chứng ở 05.1 vẫn khớp hash khi bắt đầu 05.2.
- Lưu SHA256 của 1.536 file Assets/Packages/ProjectSettings; sao lưu C#/scene tại
  `Temp/Task052Baseline`; lưu status/diff trước tác vụ trong thư mục bằng chứng.
- Audit 119 C# trong Assets: 93 file đủ điều kiện, 26 EXCLUDED gồm 13 script dưới
  thư mục được bảo vệ và 13 file SDK/tutorial. Không sửa Package Cache/third party.
- Baseline NUnit: **6/7 PASS**, test kỷ lục thất bại do dữ liệu fixture. Unity không
  có compiler error trong Console; có lỗi dịch vụ Unity AI NoSubscription.
- Snapshot 24 prefab có 3 contract issue trước sửa. Không sửa asset để che lỗi.

Phân loại audit là các flag có thể chồng nhau, không cộng thành tổng file:

| Flag trước refactor | Số file | Diễn giải |
|---|---:|---|
| CLEAN | 31 | Chưa thấy vấn đề ưu tiên trong lần rà soát; không chứng minh không có smell |
| MINOR_REFACTOR_REQUIRED | 9 | Nhóm được chọn và xử lý |
| DUPLICATE_CODE | 1 | Required-field loops trong validator |
| LONG_METHOD | 44 | Candidate để review trách nhiệm, không tự động tách theo số dòng |
| DEEP_NESTING | 21 | Candidate; phần lớn thuộc thuật toán/Editor tooling cần đánh giá riêng |
| UNUSED_CANDIDATE | 4 | Hai local đã xử lý, Ads local và ShapeController giữ lại |
| EVENT_LIFECYCLE_RISK | 0 lỗi mới được xác minh | Giữ các cặp đăng ký/hủy đang đúng; Ads callback chỉ audit |
| HIGH_RISK | 22 | Ads/Save, dữ liệu shape và thuật toán Gameplay: mặc định giữ nguyên |
| EXCLUDED | 26 | Chỉ đọc |

`code-audit.json` ghi class/method, vị trí, độ dài, nesting, event và local candidate.
`AUDIT_AND_PRIORITIES.md` ghi từng vấn đề, mức rủi ro, giải pháp và cách kiểm thử.

## 2. Những thay đổi đã thực hiện

| File trong Assets/_Project | Thay đổi và lý do |
|---|---|
| `Editor/GameplayUIInstaller.cs` | Bỏ local `bg` không dùng; giữ nguyên lời gọi Image tạo Track và mọi side effect/UI property |
| `Scripts/Gameplay/Grid/GridBoard.cs` | Chỉ bỏ `float old = cellSize` không dùng trong Reflow; không đổi phép tính, layout, placement hoặc luật board |
| `Editor/GameOverChecks.cs` | Seed PlayerPrefs=100 cho fixture vốn đã đặt model/round baseline=100; giữ nguyên assertions và finally phục hồi dữ liệu thật |
| `Tests/Editor/GameOverTests.cs` | Thêm bốn test case cho record 0/474/1000 và key chưa có; xác nhận fixture phục hồi key/value; không sửa kỳ vọng test cũ |
| `Editor/PrefabContractValidator.cs` | Extract InspectSerializedProperties; gom năm vòng kiểm tra field bắt buộc vào RequiredFields, tái sử dụng Required có sẵn |
| `Scripts/UI/CellView.cs` | Extract EnsurePlacementGlow; guard tương đương điều kiện cũ, làm phẳng bước dựng renderer. Không thêm null guard bỏ qua lỗi bắt buộc |
| `Scripts/UI/PieceView.cs` | Extract ConfigureDragOutlines; SetDragging thể hiện rõ cancel → trạng thái → cấu hình outline → tween |
| `Scripts/UI/ClearPresentation.cs` | Extract CreateLineSweeps: di chuyển nguyên khối dựng đường VFX. Không đổi logic xóa dòng, score, shake, combo hoặc haptic |
| `Scripts/Core/Managers/AudioManager.cs` | Extract ConfigureSources để tách thiết lập nguồn âm thanh khỏi singleton/persistence; không đổi volume, preferences hoặc playback |

Các helper mới chỉ private trong class đang có. Không tạo utility toàn cục hoặc
coupling giữa các hệ thống. Không xóa script, asset, public/protected API hay code
chưa chứng minh không dùng. Không đổi identifier/field/schema đang serialized.

Lỗi test GameOver được xử lý ở **fixture**, không ở Save/Score runtime. Key vẫn là
BlockBlast_HighScore; mọi test có finally phục hồi dữ liệu trước khi chạy. Lỗi cũ
không được che bằng đổi expected value. Kỷ lục thật xác minh sau toàn bộ QA: **474**.

Kết quả tách trách nhiệm (số dòng chỉ là chỉ báo phụ):

| Method | Trước | Sau |
|---|---:|---:|
| PrefabContractValidator.Inspect | 218 | 164 |
| CellView.AnimatePlacement | 46 | 32 |
| PieceView.SetDragging | 56 | 38 |
| ClearPresentation.Clear | 87 | 63 |
| AudioManager.Awake | 22 | 18 |

## 3. Diff review và tính tương đương

Thực hiện tuần tự: local không dùng → test isolation → validator → Cell glow →
drag outlines → clear presentation → AudioSource. Mỗi nhóm có patch/diff check
riêng, kiểm tra import/compile trước khi tiếp tục; không gom thành rewrite lớn.

- Roslyn C# 9 kiểm tra bốn cấu hình: Editor/Android, Android, iOS và không symbol.
- Kiểm tra public/private signature cũ, type/namespace, field/type/default/attribute,
  property, directive, event registration và coroutine operation.
- Mở rộng các private helper mới trở lại call site rồi đối chiếu đúng chuỗi
  statement/token với baseline. Xác minh riêng hai local bỏ đi, guard glow tương
  đương và một dòng seed thêm vào test fixture.
- Các lệnh Start/StopCoroutine, payload lambda, WaitForSeconds/Realtime và thao tác
  PlayerPrefs trong production giữ nguyên. Không đổi callback/timing/time scale.
- Không thêm cache, random call, cấu trúc dữ liệu hoặc allocation runtime vào các
  khối được di chuyển. Không tuyên bố tối ưu FPS/GC khi chưa đo trên thiết bị.
- BOM/newline được giữ. `git diff --check` trên chín file: PASS.
- Đối chiếu 1.536 file: chỉ chín script được phép thay đổi; không thiếu file, không
  có thay đổi ngoài whitelist. 308 file/folder meta được bảo vệ giữ nguyên byte.
- Scene, Prefab, GUID/meta, asmdef, Sprite/Animation/Material/Audio asset, Package,
  SDK và ProjectSettings không đổi. AdsManager, Rewarded flow và GameManager giữ
  nguyên byte. Không thay schema Save/Load hoặc public API của game.
- Các đầu ra QA cũ đã được sao lưu và phục hồi sau khi lấy kết quả mới vào thư mục
  tác vụ này; không ghi đè báo cáo của các đợt trước.

Đây là kiểm chứng tĩnh hỗ trợ diff review, không thay thế kiểm thử Unity.

## 4. Các test thực tế đã chạy

| Kiểm tra | Kết quả |
|---|---|
| C# compilation/import sau các nhóm | PASS, không compiler error mới |
| NUnit Editor sau sửa fixture | 11/11 PASS |
| NUnit Editor sau toàn bộ refactor | **11/11 PASS**, 0 skipped |
| ScoringChecks | PASS gain 4/14/45/124/314/14, combo grace/cap, invalid count, persistence và reset |
| Validator 24 prefab trước/sau | PASS: danh sách issue giữ đúng nội dung và thứ tự; 3 issue có sẵn vẫn hiện |
| Contract scan MainMenu/GamePlay | PASS, 0 issue mỗi scene |
| UI lifecycle trong Play Mode | PASS: disabled/right click, scale, 5 vòng Settings/Menu, listener đơn, GameOver bị ngắt mở, Loading/double Play, ba piece |
| Block interaction trong Play Mode | PASS: drag glow, valid/invalid/outside/cancel/repeated drag, placement một lần, bounce/flash, preview, clear/reset, GameOver/Continue cleanup |
| Line-clear trong Play Mode | PASS: row/column/cross/multi-line highlight và cleanup; clear nhiều trục, giao điểm một lần, 16-line perfect clear; score/combo, snapshot/wave order, pool cap/reuse, reset/Continue |
| Audio trong Play Mode | PASS: AudioSource thật, mute/volume/settings, click/drag/place/clear/GameOver, singleton và hai source qua Menu/GamePlay/Menu |
| LevelPlay request/config | PASS bảy kiểm tra duplicate/late/cancelled/failed recipient |
| LevelPlay Editor gameplay flow | PASS banner ở Menu, ẩn trong GamePlay; rewarded close-before-reward hồi sinh; interstitial đóng rồi Replay; về Menu banner phục hồi |
| Source equivalence và metadata guards | PASS chín file ở bốn cấu hình |

Project có assembly NUnit Editor `BlockBlast.Editor.Tests`, không có assembly
NUnit PlayMode riêng trong `_Project`. Các kết quả Play Mode bên trên là menu
harness chạy trực tiếp trên scene đang Play qua Unity MCP, không phải test giả.
SDK quảng cáo được kiểm tra bằng mô phỏng Editor; không dùng live ads.

**NOT TESTED:** Android APK/IL2CPP build, thiết bị vật lý, native ads/integration
network thực, iOS build, rung/touch/notch thực, stress dài hạn, profiling FPS/GC và
toàn bộ cấu hình offline/pause/resume của SDK. Không chạy lại ma trận responsive
bốn tỷ lệ trong tác vụ này; code layout/scene được giữ tương đương/giữ byte.
Các harness không nêu trong bảng cũng NOT TESTED.

## 5. Vấn đề còn tồn tại và lý do giữ nguyên

1. **Binding animation nhân vật MainMenu không khớp.** Khi Play/Restore,
   MenuPresentation gọi state `Depart`/`Idle`, nhưng ExplorerMenu.controller có
   `ExplorerDepart`/`ExplorerIdle`, không có sub-state machine. Đã đọc stack và
   controller thực tế; lưu `animator-warnings.json`, `menu-animator-audit.json`.
   Cả script/controller nằm trong SkyIslandMainMenu được bảo vệ, giữ nguyên byte
   so với baseline. Không sửa animation, scene hoặc controller ngoài scope.
2. **Ba prefab issue có sẵn:** GameplayPiece: Image.m_Material broken reference
   (protected); BlockCell2D và Square: SpriteRenderer.m_Sprite broken reference.
   Không sửa prefab/asset hoặc làm validator ngừng báo chúng.
3. **ClearPresentation.camera CS0108:** field trùng tên member kế thừa. Giữ tên
   trong đợt này; chưa rename field hoặc dùng modifier để che warning.
4. **AdsManager generation local:** biến không được đọc, nhưng initializer có
   `++initializationGeneration`; không xóa side effect hoặc refactor Ads.
5. **ShapeController:** chưa thấy serialized GUID reference tĩnh; chưa loại trừ
   runtime/reflection/Editor usage. Giữ script. **UIManager có reference** trong
   GamePlay, GameplayScreen và backup scene nên không coi là unused.
6. **Method dài/nesting trong Board/Shape/Spawn và Editor installers:** không tự
   chia chỉ theo số dòng; phần lớn cần một phạm vi kiểm thử chuyên biệt.
7. Console còn Unity AI NoSubscription; có gián đoạn MCP/WebSocket và một thông
   báo Package Manager Operation cancelled trong quá trình audit. Không cài/gỡ
   package và không thay config để xử lý thông báo dịch vụ/công cụ.

Không phát hiện duplicate listener hoặc lỗi coroutine mới có bằng chứng cần đổi
lifecycle. Giữ nguyên các cặp đăng ký/hủy đang đúng và callbacks Rewarded.

## 6. Đề xuất cho TASK 05.3 — chưa thực hiện

- Đánh giá ranh giới GridBoard giữa model, validation, preview và presentation;
  trước hết bổ sung regression theo luồng thực tế, giữ board/shape/score rules.
- Đánh giá coupling UI với singleton Gameplay/Audio/Save. Chỉ tạo interface hoặc
  dependency boundary khi có nhu cầu kiểm thử/tái sử dụng rõ, không DI hàng loạt.
- Tách trách nhiệm AdsManager chỉ trong nhiệm vụ Ads riêng có kiểm thử native:
  ownership/callback, consent/COPPA, retry và các loại ad phải được bảo vệ.
- Xem xét một ranh giới lưu preferences ổn định cho UI/Audio, giữ nguyên key/schema
  và tương thích dữ liệu. Không lấy fixture test làm lý do đổi Save production.
- Phân tách công cụ Editor read-only/validation với installer có ghi asset/scene;
  xử lý method lớn theo chức năng, không tạo utility/base class chỉ cho vài dòng.
- Audit naming/serialized compatibility, đặc biệt mapping field GameHUD lịch sử,
  sau khi kiểm tra reflection/UnityEvent/AnimationEvent và kế hoạch migration.

Trước kiến trúc lớn, nên có task riêng sửa binding animation MainMenu và xác minh
ba prefab issue với quyền chỉnh đúng asset. Đợt 05.2 không mở rộng scope để sửa.

## 7. File và cách kiểm tra/rollback

Danh sách đầy đủ chín file và hash: `task-05-2/changed-scripts.json`.
Các patch nhóm, `task-only.patch`, `final-diff-check.txt`, `code-audit.json`,
`method-metrics.json`, `source-verification.json`, `preservation-verification.json`,
các snapshot/test result và ảnh Play Mode đều nằm trong `task-05-2/`.

Mở `Assets/Scenes/MainMenu.unity` để thử Menu/Settings/Loading; hoặc
`Assets/Scenes/GamePlay.unity` để thử Gameplay. Không cần gán lại Inspector.
Editor kết thúc ở MainMenu, Edit Mode, scene không dirty. Không tạo bản build.

Nếu cần bỏ riêng tác vụ: review patch so với byte baseline tại Temp/Task052Baseline
và loại đúng thay đổi của nhóm. Không reset repo hoặc ghi đè các thay đổi khác.
Giữ toàn bộ kết quả 05.1 và công việc chưa commit của người dùng.
