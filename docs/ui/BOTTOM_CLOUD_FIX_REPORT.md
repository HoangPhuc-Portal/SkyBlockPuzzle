# Gameplay — sửa phần đáy bị phẳng màu

Đã thực hiện ngày 20/11/2026 qua Unity MCP và repository.

Nguyên nhân: lần chỉnh trước lấy màu trung bình của mây để lấp vùng dưới ảnh.
Cách đó làm mất chi tiết, tạo mảng xanh xám phẳng và giảm chiều sâu.

Đã sửa:

- `Assets/_Project/_Assets/SkyIslandGameplay/GameplaySkyExtension.shader`:
  thay màu trung bình bằng lấy mẫu vùng mây thực trong IslandBackground.png;
  dùng cùng tỷ lệ UV trên hai trục để giữ hình khối và feather vào ảnh gốc.
- `Assets/_Project/_Assets/SkyIslandGameplay/Configs/SkyExtension.mat`:
  lưu rõ vùng mây `(0,0,.30,.05)` để Unity dùng đúng sau reload/restart;
  gỡ tham số `_MistSampleUVs` cũ không còn được shader sử dụng.

Vùng lấy mẫu đã được thu hẹp để không lấy nhầm mép đá/đảo. Đây là mây **tĩnh**
trong nền; không thêm lại hệ thống mây bay hoặc tạo GameObject/asset mới.

Kiểm tra thực tế:

- Shader import thành công, ShaderHasError=false và isSupported=true trên Editor.
- Đã xem screenshot Play Mode ở 540×1170, 1080×2160 và 720×1280.
- Board có 64 cell, Tray 3 piece, Score 0, BEST 474 trong kiểm tra.
- Nhánh render trời phía trên giữ nguyên; so sánh 100 hàng pixel trên cùng ở
  540×1170 với ảnh trước task: **giống nhau hoàn toàn**, sai khác tối đa 0.
- Đối chiếu 1.542 file baseline: chỉ shader và material trên thay đổi;
  ảnh gốc, .meta, Scene/Prefab, C#, gameplay, Score/Save/Ads giữ nguyên.
- Game View đã trở về lựa chọn trước task; kết thúc ở GamePlay Edit Mode,
  không dirty/pause, High Score vẫn 474, runInBackground phục hồi false.

Không cần gán Inspector thủ công. Nếu thay ảnh nền sau này, có thể chọn lại
**Bottom cloud patch** trong material SkyExtension cho vùng mây của ảnh mới.

**NOT TESTED:** APK/thiết bị Android và các tỷ lệ ngoài ba kích thước trên;
không chạy lại NUnit hoặc toàn bộ gameplay suite cho thay đổi shader/material này.

Bằng chứng, screenshot, hash và diff riêng ở `bottom-cloud-fix/`.
Bản sao trước sửa ở `Temp/BottomCloudBaseline`; patch ở
`bottom-cloud-fix/task-only.patch`. Không commit/push hoặc chạy Git phá hủy.
