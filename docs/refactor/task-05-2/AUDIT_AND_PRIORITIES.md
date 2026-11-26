# TASK 05.2 — Baseline, audit và ưu tiên

Ngày 20/11/2026; branch hiện hành `codex/full-project-cleanup-audit`.
HEAD `af13fbf` là commit gần nhất, chưa được xác minh độc lập là bản ổn định.
Git trước tác vụ: 485 D, 119 M, 39 untracked entries. Không reset/stash/clean/commit.
Baseline mới ghi nhận 1.536 file Assets/Packages/ProjectSettings; 93 script đợt 05.1
vẫn khớp hash của báo cáo trước. Bản byte gốc và scene được sao lưu vào
`Temp/Task052Baseline`; không dùng Git HEAD để ghi đè công việc chưa commit.

Đã đọc task đầy đủ, AGENTS.md, coding convention và báo cáo 05.1. Không tìm thấy
AGENTS.md con. Danh sách method, vị trí, độ dài/nesting, event và local candidate
được ghi trong `code-audit.json`. Phân loại là công cụ hỗ trợ review, không phải
bằng chứng đầy đủ để xóa code. Không phát hiện không đồng nghĩa code không có smell.

Baseline Unity: 6000.3.24f1, Android, MainMenu Edit Mode; không compiling. Console có
Unity AI NoSubscription. MCP bị ngắt một lần rồi kết nối lại; sau đó đọc scene/test
được. NUnit Editor baseline 6/7 PASS, lỗi GameOver đã xác minh ở đợt trước. Snapshot
24 prefab có tổng 3 contract issue trước sửa; task này không sửa asset/prefab.

| ID | File / method | Bằng chứng và hướng xử lý | Ưu tiên / rủi ro | Kiểm tra |
|---|---|---|---|---|
| CC01 | Editor/GameOverChecks.cs: RunScoreAndLock; Tests/Editor/GameOverTests.cs | Model được seed 100, PlayerPrefs thật 474 vẫn được đọc; fixture không cô lập save. Seed 100 trong try, giữ nguyên assertions và finally phục hồi. Thêm test record 0/474/1000 và key chưa tồn tại. | P1 / thấp, chỉ test | Full NUnit; kiểm tra key/value thật được phục hồi |
| CC02 | Editor/PrefabContractValidator.cs: Inspect | Serialized property/UnityEvent traversal trộn với từng component contract; 5 vòng Required có cùng trách nhiệm. Tách private helper trong class và dùng lại Required có sẵn. | P2 / thấp, Editor read-only | So sánh chính xác danh sách lỗi 24 prefab và hai scene trước/sau |
| CC03 | Scripts/UI/CellView.cs: AnimatePlacement | Dựng renderer glow và điều khiển tween nằm chung. Extract EnsurePlacementGlow, guard tương đương với điều kiện cũ. Không đổi timing hoặc lambda. | P2 / thấp | Inline/token guard; block interaction + ghost/placement tests |
| CC04 | Scripts/UI/PieceView.cs: SetDragging | Phần tạo/cấu hình Outline che khuất thứ tự cancel → toggle → cấu hình → tween. Extract ConfigureDragOutlines, giữ mọi bước theo thứ tự. | P2 / thấp | Inline/token guard; drag glow/cancel/repeat/disable tests |
| CC05 | Scripts/UI/ClearPresentation.cs: Clear | Tính các đường hiển thị, shake và combo presentation ở cùng method. Extract CreateLineSweeps chỉ di chuyển nguyên khối VFX, không đổi thuật toán hoặc event gameplay. | P2 / thấp–trung bình | Inline/token guard; line-clear + score regression, Play clear VFX |
| CC06 | Scripts/Core/Managers/AudioManager.cs: Awake | Khởi tạo singleton/persistence và cấu hình AudioSource là hai bước riêng. Extract ConfigureSources; không đổi PlayerPrefs hoặc nhánh phát nhạc. | P2 / thấp | Inline/token guard; AudioSource/volume/settings/play checks |
| CC07 | Các local candidate trong code-audit.json | Chỉ xóa nếu chứng minh không có use hoặc side effect. Không xóa field/method chỉ theo Find References. | P3 / giữ nếu chưa chắc | Review initializer và mọi use |
| CC08 | GameOverController.Revive / ResetRound | Có các bước giống nhau nhưng thứ tự và nghĩa reset/revive khác; liên quan Rewarded. | HIGH_RISK / bỏ qua | Dành nhiệm vụ riêng; smoke test giữ nguyên |
| CC09 | Scripts/AdManager/*, RewardedGameplay, GameManager.UpdateRecord | Ownership callback, privacy và save nhạy cảm; không refactor trong task này. | HIGH_RISK / chỉ audit | Hash byte và smoke test hiện có |
| CC10 | HandSelector, HandViability, BoardModel, GridBoard, ShapeData/rotation, Tray/drag | Có method dài/nesting nhưng thuộc thuật toán và luật được bảo vệ. | HIGH_RISK / chỉ audit | Regression hiện có; không viết lại thuật toán |
| CC11 | ShapeController, UIManager và helper cũ | Nghi ngờ chồng vai trò; cần kiểm tra UnityEvent/AnimationEvent/reflection/asset/runtime trước khi kết luận. | UNUSED_CANDIDATE / giữ | Không xóa script/asset trong TASK 05.2 |
| CC12 | Controller trong sáu thư mục asset được bảo vệ | Chỉ đọc, dù có cơ hội cải thiện lifecycle hoặc code style. | EXCLUDED | Hash toàn bộ file và folder meta |

Không thêm Manager/interface/base class, không làm SOLID/DI hoặc TASK 05.3.
Không thay public API hiện có, field/attribute/namespace/asmdef, Scene, Prefab,
layout hoặc SDK. Các private helper phải được kiểm chứng bằng khôi phục chuỗi
statement tại call site; event/StartCoroutine/Wait/PlayerPrefs production giữ nguyên.
Không đổi exception behavior bằng null guard mới; chỉ dùng guard tương đương khi
logic cũ đã bỏ qua nhánh đó. Không sửa callback quảng cáo hoặc Save code.

Thực hiện theo nhóm: test isolation → Editor validator → UI visual helpers →
Audio configuration. Sau mỗi nhóm review diff, compile và test liên quan. Khi cần
rollback chỉ dùng patch/byte baseline của nhóm, không hoàn nguyên thay đổi khác.

Kết quả review local bổ sung: đã bỏ biến `bg` trong GameplayUIInstaller.Slider nhưng
giữ nguyên lời gọi Image tạo Track; bỏ `old = cellSize` không dùng trong GridBoard.Reflow.
Không đổi phép tính/vị trí của Reflow. `generation = ++initializationGeneration`
trong AdsManager được giữ vì initializer có side effect và Ads nằm ngoài scope.

UIManager có serialized reference trong GamePlay, GameplayScreen và backup scene:
không coi class này là unused. ShapeController chưa thấy serialized reference tĩnh;
vẫn giữ vì chưa loại trừ runtime/reflection/Editor usage và task cấm xóa script.

Trong Play QA có warning Animator.GotoState từ MenuPresentation.PlayReaction/Restore,
nằm trong thư mục được bảo vệ, cùng PlaySceneLoader không sửa trong tác vụ. Lưu stack
trong animator-warnings.json; không sửa controller/scene/animation để che warning.
