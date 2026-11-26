# Gỡ hiệu ứng mây bay — MainMenu và Gameplay

Đã thực hiện ngày 20/11/2026 qua repository và Unity MCP.

## Kết quả

- Gỡ pool SpriteRenderer mây, code sinh/di chuyển/ẩn mây và phần layout chỉ dùng
  cho mây khỏi IslandEnvironment. Pool lá, chuyển động lá và shader nước giữ nguyên.
- Gỡ Image[] clouds và vòng animation mây khỏi MenuPresentation.
- Xóa bốn GameObject Cloud_0…Cloud_3 cùng AmbientVFX rỗng trong MainMenu bằng
  Unity Editor API. Không xóa file asset. Scene Gameplay không cần chỉnh sửa.
- Xóa năm trường cloudSprite/cloudSpeed/cloudMovementRange/cloudOpacity/cloudWidth
  khỏi settings và ba config. Giá trị leaf/water/lifecycle còn lại khớp trước sửa.
- Gỡ code installer sinh lại mây và cấu hình mây trong layout authoring.
- Installer dùng atlas hiện có; không còn thao tác slice/reimport atlas mây/lá.
- Sprite Cloud vẫn được installer đọc để dùng chung cho **khói ống khói và sương
  thác nước**. Những hiệu ứng này giữ nguyên, không còn phụ thuộc Image mây đã xóa.
- Mây tĩnh vẽ sẵn trong background và toàn bộ tài nguyên mây được giữ nguyên.

## File đã sửa — 12 file, không tạo/xóa file trong Assets

| File | Thay đổi |
|---|---|
| Assets/Scenes/MainMenu.unity | Gỡ bốn Image mây, container rỗng và reference clouds |
| Assets/_Project/Scripts/Environment/IslandEnvironment.cs | Gỡ mây runtime và đường layout chỉ dành cho mây |
| Assets/_Project/Scripts/Environment/IslandEnvironmentSettings.cs | Gỡ tùy chọn mây |
| Assets/_Project/_Assets/SkyIslandMainMenu/Scripts/MenuPresentation.cs | Gỡ mây UI runtime |
| Assets/_Project/Editor/IslandEnvironmentInstaller.cs | Gỡ cấu hình/sinh lại mây, giữ atlas hiện có |
| Assets/_Project/_Assets/SkyIslandMainMenu/Editor/MenuInstaller.cs | Gỡ UI mây; khói/sương đọc trực tiếp sprite dùng chung |
| Assets/_Project/_Assets/SkyIslandGameplay/Editor/GameplayReferenceLayout.cs | Gỡ các assignment cấu hình mây |
| Assets/_Project/Editor/IslandEnvironmentChecks.cs | Bỏ yêu cầu mây phải di chuyển; kiểm tra pool lá và hỗ trợ MainMenu dùng UI |
| Assets/_Project/_Assets/SkyIslandMainMenu/Editor/MenuChecks.cs | Kiểm tra pool VFX còn 28 object và không có Cloud_ objects |
| Assets/_Project/Environment/Configs/MainMenuEnvironment.asset | Gỡ trường mây thừa |
| Assets/_Project/Environment/Configs/GamePlayEnvironment.asset | Gỡ trường mây thừa |
| Assets/_Project/_Assets/SkyIslandGameplay/Configs/ReferenceEnvironment.asset | Gỡ trường mây thừa |

## Kiểm thử thực tế

- Unity import/C# compilation: hoàn tất, không có compiler error mới.
- NUnit EditMode: **22/22 PASS**, không skip.
- MainMenu Play: 0 đối tượng mây bay; mote 18, smoke 3, mist 4, lá UI 3; reference
  validation PASS. World MainMenuEnvironment cũ vẫn inactive như trước tác vụ.
- Gameplay Play: 0 đối tượng mây; pool chỉ có Leaf_0…Leaf_5, board 8×8, Tray 3 piece.
  Hai snapshot cho thấy vị trí lá thay đổi, water/environment clock tăng từ
  20.3382912 lên 52.008606; pool vẫn 6. Shader nước được GPU Editor hỗ trợ.
- Harness môi trường sau cập nhật: **PASS** chuyển MainMenu → GamePlay → MainMenu,
  pool lá, leaf movement, modal pause, board/camera/input bounds.
- UI lifecycle Play: **ALL PASS** Settings hai scene qua 5 vòng, listener/raycast/
  scale, GameOver/replay lifecycle, Loading và double Play.
- Validator MainMenu/GamePlay: 0 issue trong phạm vi kiểm tra.
- Đã xem screenshot hai scene; bản chụp nằm trong thư mục bằng chứng.

Lượt chạy harness môi trường cũ đầu tiên timeout vì nó chờ world environment
active ở MainMenu, trong khi menu hiện dùng MenuPresentation và đã tắt world
environment từ trước. Đã sửa **Editor checks**, giữ trạng thái scene, chạy lại đạt.
Lần thử đầu được lưu riêng; không báo lần thử đó là PASS.

Các cảnh báo Animator state cũ, CS0108 ClearPresentation.camera và lỗi dịch vụ
Unity AI NoSubscription thuộc phạm vi khác, không được sửa trong tác vụ này.
**NOT TESTED:** APK/thiết bị Android, native GPU/FPS hoặc native ads.

## Bảo toàn dữ liệu và trạng thái bàn giao

- Đã kiểm tra Git status/diff trước sửa: branch codex/full-project-cleanup-audit,
  485 deleted / 119 modified / 47 untracked entries có sẵn. Không reset/stash/clean,
  commit/push hoặc chuyển nhánh.
- Baseline 1.542 file; chỉ 12 file trên thay đổi. Không mất file baseline hoặc
  tạo asset mới. **1.153 file art/.meta giữ nguyên hash**, gồm CloudLeafAtlas.png
  và .meta. Scene Gameplay, Prefab, Ads, Score/BEST, Save và file TASK 05.3 giữ nguyên.
- Diff scene: chỉ 18 YAML documents thuộc bốn Image mây/container bị gỡ; reference
  clouds và một child entry ở parent bị bỏ. Tự động drift MenuDesignScale khi
  Editor save được phục hồi đúng scale tác giả trước task; không đổi layout.
- Dynamic TMP fallback sinh khi QA đã phục hồi từ baseline; output QA cũ được
  phục hồi sau khi lưu kết quả riêng. Không ghi đè báo cáo các đợt trước.
- Kết thúc: MainMenu Edit Mode, không pause/dirty; High Score vẫn 474;
  runInBackground phục hồi false. Không cần gán lại Inspector.

Baseline/patch/hash/test results: `cloud-removal/`. Bản sao trước sửa ở
`Temp/CloudRemovalBaseline`; patch riêng `cloud-removal/task-only.patch`.
Rollback chỉ áp dụng 12 file này sau khi đối chiếu applied-hashes và các thay đổi
phát sinh về sau; không đảo toàn bộ working tree. Chưa thực hiện rollback.
