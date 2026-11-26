# Kết quả tổ chức Assets/_Project

## Phạm vi và trạng thái trước khi làm

Thực hiện trên branch `codex/full-project-cleanup-audit`. Workspace có sẵn 297 file xóa, 50 file sửa và 17 mục untracked theo nhóm trạng thái Git; không phải các thay đổi do tác vụ này tạo ra. Chi tiết lưu trong `git-status-before.txt`. Bản diff binary trước tác vụ được lưu ngoài Assets tại `Temp/ProjectReorganization/git-diff-before.patch` (khoảng 249 MB, dùng để đối chiếu, không tự áp dụng lên toàn workspace).

Đã đọc AGENTS.md gốc, không tìm thấy AGENTS.md con trong Assets/_Project. Dùng Unity MCP và AssetDatabase.MoveAsset; không đổi namespace, tên class, thuật toán, AdsManager, cấu hình SDK hay assembly boundary. Không có script/prefab/scene hiện hữu nào bị sửa nội dung trong tác vụ này.

## Kiểm kê thực tế

543 file asset, không tính .meta: 103 C# script, 24 prefab, 326 PNG, 1 JPEG, 11 material, 8 animation clip, 6 animator controller, 5 MP3, 48 file .asset, 6 shader, 1 sprite atlas, 1 FBX, 1 asmdef và 2 scene backup. File .asset bao gồm 17 ShapeData cùng các theme/config và VolumeProfile. PNG có thể là sprite sheet hoặc texture; không suy ra mục đích chỉ từ extension. Xem `unity-inventory.json` để biết loại Unity thực tế, `inventory-after.json` để xem đường dẫn/GUID từng asset.

Scene thực tế nằm trong Assets/Scenes: MainMenu, GamePlay và TestQC; không chuyển scene vì có build settings và đường dẫn cố định. Assets/_Project/Scenes hiện rỗng, giữ nguyên.

## Cấu trúc sau khi tổ chức

```text
Assets/_Project/
  Scripts/
    Gameplay/
      Grid/          BoardModel, GridBoard, GridCell
      Shape/         Tray, drag/drop và block tile
      Difficulty/    lựa chọn hand và dữ liệu độ khó
    Core/            Managers, Pool, StateMachine giữ nguyên
    Data/, UI/, Effects/, Environment/, Mascot/, Animation/
    AdManager/       giữ nguyên để không đụng phạm vi quảng cáo
  Art/
    AppIcon/
    Textures/        chuyển từ Materials/Textures
    Sprites/
      Blocks/        art block/màu và các trạng thái
      UI/            background, frame, tray, icon
      MenuLegacy/    chuyển từ _Assets/_Menu; chỉ phân loại, không kết luận dư thừa
  Prefabs/
    Environment/Flowers/   chuyển từ Prefabs/Flower
    Audio/, Blocks/, Board/, Effects/, Shapes/, UI/
  _Assets/
    SkyIslandSetting/, SkyIslandMainMenu/, SkyIslandLoading/
    SkyIslandGameplay/, SkyIslandGameover/, SkyIsland/  [BẢO VỆ]
    UI/, sprite/ và các asset có đường dẫn cố định giữ nguyên
  Animations/, Audio/, Editor/, Environment/, Materials/
  Resources/, Scenes/, ScriptableObjects/, Tests/
```

53 thao tác MoveAsset di chuyển tổng cộng **94 file asset**, cộng .meta của chúng và folder thành **194 file**. Không xóa asset hoặc tạo lại .meta. Danh sách nguồn/đích và GUID đầy đủ trong `moves-executed.json`.

## Những phần chủ động giữ nguyên

- Sáu thư mục SkyIsland và .meta thư mục: bảo vệ 308 file theo SHA-256, kể cả script, importer và tài nguyên bên trong.
- `_Assets/sprite`, `Pink.png`, `UI_game_nen_trong_suot.png`: phát hiện tên/đường dẫn trong script Editor. Xem `plan.json` phần skipped.
- `_Assets/UI`: tập hợp generated/reference art liên quan công cụ tạo giao diện và sprite atlas. Không gom tiếp khi các công cụ cũ còn dựng đường dẫn bằng chuỗi.
- Environment: đã là một nhóm chức năng gồm art/config/material/prefab; công cụ trong thư mục SkyIslandMainMenu được bảo vệ tham chiếu trực tiếp CloudLeafAtlas. Giữ nhóm này nguyên để tránh sửa script được bảo vệ.
- Audio: chỉ 5 SFX và có installer ghép tên file thành đường dẫn; không tạo thêm BGM rỗng hoặc di chuyển để rồi phải sửa installer.
- Prefabs/Shapes/GridCell.prefab, cấu hình ScriptableObjects: các test/installer dùng đường dẫn trực tiếp. Giữ nguyên.
- Resources, Editor, Tests/Editor và asmdef được giữ nguyên. Các script chuyển trong Scripts/Gameplay vẫn thuộc Assembly-CSharp.
- Không thêm Addressables, AssetBundle hay package mới. Quét code tìm Resources.Load, AssetDatabase.LoadAssetAtPath, Addressables, AssetBundle và literal path/name trước khi chọn nguồn di chuyển. Tên và relative key Resources không đổi. Quét tĩnh không chứng minh được mọi đường dẫn có thể được xây từ dữ liệu bên ngoài; những nhóm chưa chắc chắn được giữ nguyên.

## Kiểm chứng

- Sau di chuyển và sau kiểm thử: so SHA-256 của **1.172 file baseline**, ánh xạ đường dẫn mới. Không có file asset hay .meta nào đổi nội dung, không mất file. Bao gồm scene đang dùng trong Assets/Scenes. `hash-verification.json`.
- Toàn bộ 308 file được bảo vệ nguyên trạng. `protected-hashes.json`.
- AssetDatabase.GetDependencies đối chiếu GUID trực tiếp của 543 asset: không khác biệt. GUID/local fileID của 1.762 Unity object/sub-asset: không khác biệt. `dependency-verification.json`.
- C# import/compile hoàn tất (isCompiling=false); không có lỗi compiler mới. Cảnh báo ClearPresentation.camera và Unity AI NoSubscription đã có trước. Một thông báo ReadObjectThreaded xuất hiện khi đọc asset scene bằng API trong quá trình kiểm kê; không sửa scene để xử lý log này.
- Quét 24 prefab: không Missing Script. Mở MainMenu và GamePlay trong Edit Mode: không Missing Script; scene không dirty. Khôi phục MainMenu sau kiểm tra. Không Save Scene. `scene-verification.json`.
- Bộ EditMode `BlockBlast.Editor.Tests`: 7 test, 6 đạt, 1 lỗi `High score not persisted`. Harness GameOver giả định record 200 nhưng PlayerPrefs của máy là 474, trong khi GameManager lấy max(record lưu, score). Chạy lại riêng harness với record tạm 0 đạt, rồi khôi phục record 474 trong finally. Không sửa code test/score. `test-verification.json`.
- git diff --check cho các vị trí mới đạt. Chưa build lại Android hoặc kiểm thử kéo thả bằng chuột trong Play Mode ở tác vụ tổ chức thư mục này; bản build trước không được dùng làm bằng chứng cho tác vụ hiện tại.

## Cách xem và hoàn nguyên riêng

Mở MainMenu hoặc GamePlay từ Assets/Scenes. Trong Project, tìm code board/tray tại Scripts/Gameplay, texture tại Art/Textures, block/UI art tại Art/Sprites và hoa tại Prefabs/Environment/Flowers. Không cần kéo lại reference trong Inspector.

Muốn hoàn nguyên cấu trúc riêng tác vụ: đọc `moves-executed.json` theo thứ tự ngược, kiểm tra nguồn mới có GUID đúng và đích cũ chưa tồn tại, tạo lại folder cha bằng AssetDatabase.CreateFolder nếu cần, rồi dùng AssetDatabase.MoveAsset(destination, source). Giữ nguyên .meta. Không dùng reset/stash/clean hay áp dụng toàn bộ patch baseline vì workspace có nhiều thay đổi khác. Các folder cha mới rỗng có thể để lại, không cần xóa.
