# Gameplay — xử lý vệt kéo giãn và mép nối nền trời

Đã thực hiện ngày 20/11/2026 trong repository và Unity Editor qua MCP.

## Nguyên nhân

GameplaySkyExtension.shader trước đây lặp đúng hàng pixel y=.999/.001 ra ngoài
ảnh và chuyển sang màu cố định. Những vệt trắng ở mép ảnh bị kéo thành cột dọc;
màu cố định không khớp ảnh gốc trong Linear color space nên nhìn rõ vùng ghép.

## Thay đổi

Chỉ sửa ba file:

- `Assets/_Project/_Assets/SkyIslandGameplay/GameplaySkyExtension.shader`:
  lấy màu từ các vùng trời/sương trong chính IslandBackground; tạo gradient tĩnh
  và feather mềm vào mép ảnh gốc. Phần giữa trong suốt để nền đảo/nước hiện có
  hiển thị nguyên vẹn. Không lặp một hàng pixel lên vùng trên/dưới màn hình.
- `Assets/_Project/Scripts/UI/BackgroundView.cs`:
  đặt lớp sky feather ngay trên background theo sorting layer/order tương đối;
  HUD, Board và Tray giữ nguyên. Không đổi phép tính vị trí/kích thước layout.
- `Assets/_Project/_Assets/SkyIslandGameplay/Editor/GameplayReferenceLayout.cs`:
  cập nhật cùng thứ tự render khi dùng công cụ authoring để không tái tạo lớp nối
  ở phía sau background.

Không tạo artwork, sprite hoặc GameObject mới. Không sửa Scene/Prefab/Material,
texture, .meta, gameplay, Score/BEST, Save hoặc Ads. Không thêm lại mây bay.

## Kiểm tra đã chạy

- Unity C# compilation và shader import hoàn tất. ShaderHasError=false,
  shader.isSupported=true trên GPU Editor hiện tại.
- Play Mode thực tế ở **540×1170, 720×1280 và 1080×2160**; đã xem screenshot từng
  tỷ lệ: vệt dọc và đường ghép ở mép trời được thay bằng chuyển màu mềm.
- 64 cell, Tray 3 piece, Score 0 và BEST 474 trong các kiểm tra layout.
- Settings mở/đóng qua Button hiện có; modal lock được bật rồi giải phóng đúng.
- Không có Cloud_ object trong Gameplay. Nền trời mới là shader tĩnh.
- Reference validator scene Gameplay: 0 issue trong phạm vi kiểm tra.
- Đối chiếu SHA256 1.542 file: đúng ba source file trên thay đổi, không mất hoặc
  thêm asset. Ảnh gốc, Scene/Prefab/Material/.meta và các hệ thống khác khớp baseline.
- Game View đã trả về lựa chọn trước task (540×1170); kết thúc ở GamePlay Edit Mode,
  scene không dirty, không pause, High Score vẫn 474, runInBackground phục hồi false.

Các cảnh báo CS0108 ClearPresentation.camera và Unity AI NoSubscription đã có
sẵn, nằm ngoài phạm vi. **NOT TESTED:** APK/Android GPU, GLES/Vulkan, HDR hoặc mọi
tỷ lệ thiết bị; không chạy lại toàn bộ NUnit/gameplay/ads suite trong thay đổi render này.

## Inspector và bằng chứng

Mở scene `Assets/Scenes/GamePlay.unity`. Không cần gán reference thủ công.
Material `Assets/_Project/_Assets/SkyIslandGameplay/Configs/SkyExtension.mat` có:

- **Top sky feather start**: mặc định .955, chỉnh độ rộng vùng hòa mềm phía trên.
- **Bottom mist feather end**: mặc định .02, chỉnh vùng hòa mềm phía dưới.
- **Sky and mist tint**: màu nhân; mặc định trắng để lấy màu trực tiếp từ ảnh gốc.
- Hai vector sample UV để chọn lại vùng màu khi thay ảnh nền về sau.

Screenshot, JSON kiểm tra, hash và diff riêng: `sky-seam-fix/`.
Bản sao trước task: `Temp/SkySeamBaseline`; patch riêng
`sky-seam-fix/task-only.patch`. Giữ nguyên branch và mọi thay đổi có sẵn;
không reset/stash/clean, commit hoặc push.
