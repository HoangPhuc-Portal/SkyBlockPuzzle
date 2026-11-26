# Refactor Prefab và Component — Sky Block Puzzle

## Kết quả triển khai

Đã rà soát 40 Prefab trong Assets (24 của game, 16 của Google Mobile Ads/UMP), 196 GameObject và 604 component trong các Prefab; đọc 5 Scene, bao gồm hai Scene chạy chính, TestQC và hai backup. Không sửa SDK bên thứ ba. Prefab mô phỏng thuộc package LevelPlay đã được sử dụng trong test, không chỉnh sửa package.

Chỉ sửa **ba reference trong ba Prefab** bằng SerializedObject và PrefabUtility.LoadPrefabContents/SaveAsPrefabAsset:

| Prefab | Thay đổi | Bằng chứng không đổi hành vi |
|---|---|---|
| Prefabs/UI/BlockTileUI.prefab | Xóa con trỏ m_Material tới GUID đã mất `a7013bf7fb3e5a94592bb5b61dd60191`, về null | Image vốn đang dùng material mặc định do reference lỗi; so sánh effective material trước/sau và sau reload vẫn là default UI material |
| Prefabs/UI/DraggableShape.prefab | Cùng xử lý con trỏ Material lỗi trên Image root | Giữ Sprite, alpha, Raycast Target, kích thước và mọi cấu hình drag; effective material không đổi |
| Prefabs/Shapes/GridCell.prefab | CellView.background gán rõ root SpriteRenderer có sẵn | Trùng chính xác với GetComponent<SpriteRenderer>() mà CellView.Configure đã dùng khi field null; không gọi Configure hoặc thay đổi Sprite/kích thước |

Không thay đổi tên SerializedField, component order, parent/pivot, raycast, collider, ShapeData, thuật toán, runtime C#, quảng cáo hoặc Scene. Không tạo prefab/variant mới, không unpack/apply/revert overrides, không xóa asset/component. Ba diff riêng trong thư mục này chỉ có ba dòng reference thay đổi.

Tạo công cụ Editor `Assets/_Project/Editor/PrefabContractValidator.cs`:

- **Block Blast > Prefabs > Validate project prefab contracts**: đọc 24 Prefab game và xuất contract-validation.json.
- **Validate open scene contracts**: kiểm tra component/reference của Scene đang mở, không lưu Scene.
- **Normalize audited references**: chỉ sửa danh sách ba Prefab cố định phía trên; không chạm thư mục được bảo vệ, không thay Material hợp lệ, không chạy tự động.

Validator phân biệt null tùy chọn với missing PPtr có instance ID không hợp lệ. Kiểm tra liên kết GridCell/fill, tile Image, RectTransform/CanvasGroup, ba slot Tray, Available Shapes, audio clips/sources, BubblePopEffect, Continue/provider/settings và các target/method UnityEvent. Không tự xóa duplicate component; chỉ ghi cảnh báo để xem xét. Không dùng ExecuteAlways/OnValidate hay hook tự sửa asset khi import.

## Kiểm kê, phân loại và dependency

`PREFAB_CATALOG.md` liệt kê đủ 24 Prefab của game theo năm nhóm yêu cầu (có thể thuộc nhiều nhóm). `usage-index.json` có GUID, loại prefab/base, reference trực tiếp, Scene dependency, code path và serialized prefab-reference field. `prefab-audit-before.json` có mọi node, component, serialized data, reference tới Sprite/Material/Audio/ScriptableObject và các field null. `scene-audit-before.json` lưu 71 prefab instance trong 5 Scene và từng property override.

Không tìm thấy nhóm component cùng loại bị lặp trên cùng một GameObject trong 40 Prefab. Không có Missing Script trên Prefab. Hai Scene chính không Missing Script và không có lỗi contract của validator. Null không mặc nhiên là thiếu cấu hình.

### Board, Cell, Empty/Occupied và Highlight

- GamePlay dùng **GameplayCell.prefab** trong thư mục được bảo vệ, với 64 prefab instance authored. Cell trống/đã đặt không phải hai prefab riêng: GridCell đổi trạng thái FillVisual; HighlightGlow là child renderer; Ghost và PlacementGlow có thể tạo ở runtime. Không chuyển thành prefab riêng vì sẽ thay đổi lifecycle và hierarchy.
- GridCell.prefab ở Prefabs/Shapes là bản template/legacy được test và backup Scene dùng. Giữ riêng GameplayCell vì theme/sizing có khác biệt và GameplayCell bị bảo vệ.
- BoardFrame/ReferenceStoneFrame và phần lớn Board/Tray đang là GameObject trong Scene, không có prefab độc lập tương ứng. Không dựng prefab mới chỉ theo tên trong danh sách tham khảo.
- GridBoard.cellPrefab, fillVisual/fillRenderer và highlightGlowVisual có liên kết hợp lệ trong các bản cell đang dùng. Không thay BoxCollider, SpriteRenderer size/sorting, cell position hoặc Model 8×8.

### Piece, Block và Tray

- TrayManager.shapePrefab của GamePlay trỏ GameplayPiece.prefab (được bảo vệ); template GameplayScreen dùng DraggableShape.prefab. Cả hai DraggableShape.blockTilePrefab trỏ **BlockTileUI.prefab**, nên sửa material fallback tại tile phục vụ luồng sinh động thực tế.
- TrayManager tạo ba piece, chọn ShapeRuntimeData qua cơ chế hiện có. DraggableShape tạo các tile từ hình runtime, lưu originalParent/sibling/scale để kéo và trả về. Không đổi Available Shapes, chính sách xoay, selection hoặc state khi không còn nước đi.
- Sáu prefab UI_game_nen_trong_suot_27..32 chỉ có Transform + SpriteRenderer, cấu trúc gần giống nhưng art khác. Không đủ lợi ích để ép thành variant. Chưa có bằng chứng sử dụng tĩnh trong các Scene/asset đã quét; không xóa.
- Block_1x1.prefab là **Prefab Variant của model FBX**, không phải UI piece thay thế. Giữ nguyên liên kết model, pivot và overrides.
- Square.prefab và BlockCell2D.prefab có cấu trúc SpriteRenderer + BoxCollider2D gần giống nhau; không dùng thay thế cho GridCell/DraggableShape vì cơ chế hiển thị/physics khác. Cả hai đang mất Sprite (xem mục tồn đọng).

### Clear line, pool và Environment

- BubblePopConfig.effectPrefab tham chiếu BubblePopEffect.prefab. BubblePopEffectPool prewarm/grow có giới hạn và Instantiate từ config; BubblePopEffectPlayer giữ pool qua các lần clear. Effect có đủ Block/Ring/12 bubble renderers.
- ClearPresentation tạo các line renderer runtime, không có ClearLine prefab riêng cần gộp.
- MainMenuEnvironment/GamePlayEnvironment có cùng component IslandEnvironment nhưng settings khác; background/camera trong prefab được để null có chủ đích để Scene override. Gán camera Scene vào asset prefab sẽ là liên kết không hợp lệ, vì vậy không sửa.
- ComboEnvironment.prefab chưa thấy static usage; GamePlay có ComboEnvironment scene-owned cùng chức năng. Giữ cả hai để chưa làm mất template.
- Ba prefab hoa chưa thấy static usage; Scene dùng những thành phần trang trí authored riêng. Không suy ra được phép xóa từ việc không có prefab instance.

### UI, Audio và quảng cáo

- GameplayScreen.prefab là template UI cũ, **GamePlay hiện không còn là instance của prefab này**. Không Apply All từ asset sang Scene vì cấu trúc/layout đã khác. Asset vẫn có code Editor tham chiếu nên không kết luận unused.
- Play/Settings/Home/Replay/Continue, Score/BEST, Loading trong hai Scene phần lớn là object authored trong Scene. Không tạo một base Button duy nhất vì geometry, art và callback khác nhau, không có lợi ích đủ rõ để thay reference và overrides.
- MenuSettingsPopup.prefab được bảo vệ và không dùng trực tiếp làm instance trong MainMenu hiện tại. Giữ nguyên, không dùng nó ghi đè popup authored.
- Prefab không có persistent UnityEvent call; audit Scene tìm thấy 8 call trong tổng 5 Scene, lưu tại scene-unityevents.json. Nhiều nút nối listener trong OnEnable, không có call trong Inspector không có nghĩa nút không hoạt động.
- Continue được nối bởi RewardedGameplay.OnEnable -> WatchRevive -> provider -> AdsManager. Provider serialized của Scene chính vẫn là AdMobRewardedProvider (class tương thích hiện có, điều phối LevelPlay). MockRewardedProvider trong template bị disable có chủ đích; không xóa hoặc đổi provider.
- HorizontalLayoutGroup của Tray và Image của ba slot trong template bị disable; giữ nguyên vì layout/slot art hiện đã được authored. Tổng 5 Behaviour disabled trong Prefab game, được ghi tại component-findings.json.
- AudioManager có hai AudioSource riêng, đủ năm clip SFX và prefab connection. Hai nguồn không phải component dư thừa cần gộp.

## Lỗi cũ, giới hạn và mục giữ lại

| Thành phần | Phát hiện | Xử lý |
|---|---|---|
| _Assets/SkyIslandGameplay/Prefabs/GameplayPiece.prefab | Image root còn con trỏ Material lỗi cùng GUID nêu trên; hiệu lực hiện dùng fallback | Giữ nguyên tuyệt đối do thư mục được bảo vệ |
| Prefabs/Shapes/BlockCell2D.prefab, Square.prefab | SpriteRenderer.m_Sprite bị mất | Không tự chọn Sprite thay thế vì sẽ thay hình ảnh; chưa thấy static usage; cần xác định vai trò/art trước |
| Environment/Backups/GamePlay_BeforeTask01.unity | Missing Script ở BackgroundDimWorld; missing prefab `163d46d5288bce44bbad2f68226dca7d` | Đây là Scene backup cũ; không sửa hoặc xóa tự động |
| Assets/Scenes/TestQC.unity | LevelPayAdsManager có Missing Script | Không đoán class/SDK thay thế và không xóa chức năng cũ |

Hai Scene chính không có các lỗi Scene cũ này. Sau chuẩn hóa, contract-validation.json còn **3 missing references** ở ba Prefab được liệt kê phía trên; không tuyên bố đã dọn sạch toàn bộ dự án.

13 Prefab game không thấy static usage trực tiếp/code path theo bộ quét được đánh dấu cần xác minh. Đây không phải danh sách được duyệt xóa. Resources.Load, Instantiate theo SerializedField, clone component, pool và các installer dùng đường dẫn/ghép tên đã được rà soát. Không có cơ sở khẳng định mọi đường dẫn có thể xây từ dữ liệu bên ngoài đều đã được bao phủ.

## Kiểm thử và bảo toàn

- So SHA-256 **1.337 file baseline**: chỉ ba prefab mục tiêu đổi; không có file mất, không .meta nào đổi. **308 file** thuộc sáu thư mục được bảo vệ nguyên trạng. Scene, ShapeData, runtime scripts, SDK và package files trong baseline không thay đổi.
- Các object fileID trong ba Prefab giữ nguyên và GUID giữ nguyên theo .meta. Không có object mới hoặc mất object. `preservation-verification.json`.
- Sau reload, hai Image vẫn dùng default UI material và custom-material field không còn missing. CellView.background đúng root SpriteRenderer. `material-verification.json`.
- Các prefab connection và overrides hiện có trong MainMenu/GamePlay giữ nguyên do Scene bytes không đổi; 68 instance trong hai Scene chính được kiểm kê lại. Không có nested prefab cần chuyển cấu trúc; variant duy nhất trong asset catalog là Block_1x1 từ FBX.
- Không prefab nào trong 40 prefab có Animator controller; animation nhân vật hiện nằm trong Scene. Đọc 5 Animator/clip associations ở MainMenu, mọi binding target path resolve được; clip/controller không sửa. `scene-animation-bindings.json`.
- C# import/compile hoàn tất, validator chạy được. Không thấy lỗi compiler mới; Unity AI NoSubscription là lỗi dịch vụ đã có trước. Lỗi missing ở backup/TestQC là phát hiện khi audit, không do tác vụ tạo.
- Unity Test Framework EditMode job `d96fca5a23ac4f52bcb85239d62060f4`: **5/5 PASS** (placement/preview/clear/score, sprite selection, effect pool, clear snapshot, ghost fallback).
- Play Mode, SDK simulation: banner MainMenu/ẩn Gameplay, Continue đóng-trước-thưởng hồi sinh, Replay interstitial đóng rồi reset, quay menu hiện banner: **PASS**, ads-play-flow.txt. Không thử live/network ads.
- Play Mode, BlockInteractionChecks: drag lift, outside/invalid return, cancel/repeated drag, commit once, bounce/flash restoration, preview during bounce, reset/GameOver/Continue cleanup: **PASS**, block-interaction-play.txt. Gọi handler input thật bằng PointerEventData, không phải thao tác chuột tay.
- Play Mode, LineClearChecks: row/column/cross/multi-line preview, cleanup khi invalid/drop/commit, clear giao điểm một lần, combo/score formula, pool 64 reuse và cleanup: **PASS**, line-clear-play.txt.
- Các bài Play test lưu và khôi phục high score trong finally/finish. Không thay luật điểm hoặc dữ liệu lưu bằng code sản phẩm.
- git diff --check PASS. Chưa build Android hoặc so pixel screenshot trong tác vụ này. Unity kết thúc ở MainMenu, Edit Mode.

## Hướng sử dụng và hoàn nguyên riêng

Không cần kéo lại reference Inspector. Dùng menu Validate để kiểm tra sau khi chỉnh prefab; xem các file JSON tương ứng thay vì tự xóa field null.

File đã sửa: ba Prefab ở bảng đầu. File tạo: PrefabContractValidator.cs + .meta và thư mục báo cáo này. Bản sao ba Prefab trước tác vụ ở Temp/PrefabRefactor; diff riêng ở BlockTileUI-task.diff, DraggableShape-task.diff, GridCell-task.diff. Nếu hoàn nguyên sau khi có sửa mới, chỉ hoàn nguyên ba field trong diff, không reset repository. Không phục hồi prefab bằng bản sao cũ nếu bạn đã chỉnh tiếp mà chưa đối chiếu.
