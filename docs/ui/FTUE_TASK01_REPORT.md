# FTUE Task 01 — 22/11/2026

Triển khai trong MainMenu, không có tutorial Gameplay.

## File và scene
- Tạo Scripts/UI/FTUE/TutorialProgress.cs: FTUE.Version, FTUE.Stage, sáu trạng thái từ NotStarted tới AllComplete.
- Tạo Scripts/UI/FTUE/MainMenuTutorial.cs: thư, Spotlight, hand loop, Skip, khôi phục trạng thái UI.
- Tạo Editor/MainMenuTutorialInstaller.cs: công cụ dựng UI có reference Inspector, không tự chạy lúc import.
- Sửa Scripts/UI/PlaySceneLoader.cs: event PlayAccepted sau kiểm tra điều kiện Play, trước luồng cũ.
- Sửa Assets/Scenes/MainMenu.unity: FirstTimeExperience/TutorialOverlay, Dimmer, WelcomeLetter, Continue, SkipTutorial, PlayPrompt, TutorialHand. Canvas/raycaster trên nút Play thật phục vụ spotlight.
- Unity tạo các .meta tương ứng cho script/thư mục mới. Không sửa gameplay hoặc SDK.

Thư và hand là placeholder Unity UI bo góc, màu kem/vàng, TMP tiếng Anh. Không cần asset để chạy; có thể thay paper/hand bằng art chính thức sau này. UI chưa đạt mức artwork 3D hoàn thiện.

## Lưu và nhận diện
BEST > 0 là bằng chứng người chơi cũ: ghi MainMenuComplete, không phát thư. Không dùng audio preference làm bằng chứng đã chơi. Nếu chưa có tiến trình FTUE và BEST bằng 0 thì bắt đầu thư. Dự án không có dấu mốc cài đặt cũ đáng tin cậy cho người chưa từng ghi điểm; không thể phân biệt nhóm này với cài mới.
Welcome được lưu khi mở thư; PlaySpotlight sau đóng thư; MainMenuComplete khi Play được chấp nhận; Skipped khi chủ động bỏ qua. AllComplete dành cho task tương lai, không được ghi khi nhấn Play.

## Kiểm tra thực tế
- Unity C# compilation thành công, validator không tìm thấy missing reference.
- Play Mode: Welcome hiện, Play khóa, TMP không overflow tại kích thước hiện tại.
- Continue hai lần chỉ chuyển một bước; spotlight có raycast Play_btn trước Dimmer.
- Nhấn Play hai lần: sang GamePlay, 3 piece, Score 0, BEST 474 giữ nguyên.
- Resume từ PlaySpotlight hoạt động; Skip tại Spotlight và Welcome lưu Skipped, đóng overlay và trả Play.
- Reload khi Skipped không phát lại; kiểm tra migration BEST hiện có trả MainMenuComplete.
- Khôi phục FTUE preferences gốc sau test; không xóa BEST.
- Console còn lỗi Unity AI NoSubscription có sẵn.

## Chưa kiểm chứng / giới hạn
- Chưa chạy đầy đủ ma trận tỷ lệ màn hình, Android APK, thao tác touch thực và native banner phủ lên FTUE.
- Capture GameView trả ảnh đen trong phiên Simulator hiện tại; chưa nghiệm thu hình thức bằng ảnh. Không coi đây là kiểm thử hình ảnh thành công.
- Placeholder hand và thư cần review hình thức trực tiếp trong Editor. MainMenu cũ có BEST 474 nên bình thường không tự phát FTUE.

## Chạy thử
Mở Assets/Scenes/MainMenu.unity. Để thử trên dữ liệu phát triển, chỉ đặt FTUE.Version=1 và FTUE.Stage=0 rồi Play. Stage 1 thử tiếp thư, 2 thử Spotlight, 3/4 không phát lại. Không dùng PlayerPrefs.DeleteAll. Các reference đã gán; không cần kéo Inspector thủ công.
Backup scene/script trước tác vụ và preferences kiểm thử nằm tại Temp/FTUEBaseline. Không commit/reset/stash.
