# Main Menu — rà soát và hoàn thiện

Ngày kiểm tra: 21/11/2026. Unity 6000.3.24f1, build target Android.

## Trạng thái và bảo toàn dữ liệu

- Branch hiện tại: `codex/full-project-cleanup-audit`. Trước tác vụ đã có 481 file D, 132 file M và 63 mục untracked. Không reset, stash, clean, commit hoặc push.
- MainMenu có thiết kế mới **chưa lưu**: đổi sang `giao dien moi.png`, tắt các lớp logo/nhân vật cũ và chỉnh Play/Settings. Đã giữ thiết kế này, sao lưu scene trên đĩa và bản live trước khi lưu/chỉnh sửa.
- So sánh SHA-256 với thời điểm bắt đầu: chỉ 7 file Assets được thay đổi bởi tác vụ; không thêm/xóa file asset, không sửa `.meta`, Package, GamePlay, prefab hay SDK quảng cáo.
- Unity tự chuyển serialization TimeManager và sinh glyph trong TMP fallback khi thử nghiệm; đã trả đúng hai file này về dữ liệu trước tác vụ. Bản phát sinh được giữ trong `Temp/MainMenuCleanupBaseline/TestGenerated`.

## Nguyên nhân và phần đã xử lý

1. **Settings có thể khóa Play vĩnh viễn** khi popup bị ẩn từ bên ngoài hoặc component bị disable. Đã tái hiện trước sửa. MenuSettings nay đồng bộ trạng thái hiển thị, khôi phục đúng trạng thái interactable trước khi mở, đóng popup khi disable và trả scale qua ButtonFeedback hiện có. Đọc slider preferences bằng SetValueWithoutNotify; không phát callback khi khởi tạo.
2. **Lớp UI cũ không còn dùng trong thiết kế mới:** gỡ khỏi scene `Environment` cùng Background/MainMenuEnvironment, `Logo_img`, `img_character`, `img_dragon` và DragonSheetArtwork: tổng cộng 7 GameObject. Xóa các reference tương ứng trên MenuPresentation trước khi gỡ. Không xóa hình, spritesheet, clip, controller hoặc prefab nguồn.
3. **Animation vẫn truy cập nhân vật đã tắt:** MenuPresentation nay hỗ trợ các reference nhân vật tùy chọn; không gọi Animator của object inactive/missing. Tên state Explorer được sửa theo controller thực tế: ExplorerIdle/ExplorerDepart. Khôi phục đầy đủ trạng thái presentation khi hủy chuyển cảnh; giữ thời gian reaction 1.6 giây và async loader hiện có.
4. **Nút Settings bị lặp/không khớp ảnh và vùng bấm Play quá rộng:** căn Settings theo biểu tượng trong artwork; thu rect Play về đúng tỷ lệ sprite để vùng bấm nằm trong màn hình. Giữ đối tượng Button riêng và handler Play hiện có.
5. **Shader nền cũ kéo lặp logo/Settings và waterfall:** MenuSky lấy vùng trời sạch/cloud corner, MenuIsland feather 1.2% mép trên phía trên logo. Không sửa texture nguồn hay Import Settings.
6. Căn điểm phát khói theo chimney trong artwork mới; `Smoke Origin` chỉnh được trong Inspector. Các VFX còn sử dụng được giữ lại; alpha khởi tạo bằng 0 để không chồng ở tâm trong Edit Mode.
7. Icon trang trí trong Settings không nhận raycast. Progress Bar chỉ hiển thị, không còn nhận tương tác như một slider âm lượng. Giữ Settings/Loading sprites, màu, preference keys, âm thanh và luồng chuyển scene.

Các vị trí được lưu trong RectTransform, không có script ghi đè vị trí Play/Settings mỗi frame. `MenuDesignScale` dùng chung với GamePlay được giữ nguyên. Các API/field nhân vật và script animation vẫn được giữ vì Editor installer/asset animation còn sử dụng; không kết luận chúng là asset rác. DragonSheetInstaller có guard rõ ràng cho menu không còn container rồng riêng.

## File thay đổi trong tác vụ

| File | Mục đích |
|---|---|
| `Assets/Scenes/MainMenu.unity` | Dọn 7 object cũ, references, căn nút và raycast/loading |
| `Assets/_Project/_Assets/SkyIslandMainMenu/Scripts/MenuSettings.cs` | Sửa lifecycle popup và khôi phục input/scale |
| `Assets/_Project/_Assets/SkyIslandMainMenu/Scripts/MenuPresentation.cs` | Nhân vật tùy chọn, Animator guard, reset presentation, điểm khói |
| `Assets/_Project/_Assets/SkyIslandMainMenu/Shaders/MenuSky.shader` | Bỏ lấy mẫu logo/Settings/waterfall ở phần nền kéo dài |
| `Assets/_Project/_Assets/SkyIslandMainMenu/Shaders/MenuIsland.shader` | Feather mép trời với phần nền kéo dài |
| `Assets/_Project/_Assets/SkyIslandMainMenu/Editor/MenuChecks.cs` | Cập nhật kiểm tra theo giao diện mới, thêm lifecycle/loading/navigation |
| `Assets/_Project/_Assets/SkyIslandMainMenu/Editor/DragonSheetInstaller.cs` | Ngăn cài sheet vào container đã được bỏ khỏi scene |

Tạo báo cáo này và bằng chứng trong `docs/ui/main-menu-cleanup/`. Công cụ định dạng dùng Roslyn có sẵn trong .NET SDK, đặt ngoài Assets tại Temp; xác minh token không đổi khi định dạng, không cài package vào Unity.

## Kết quả kiểm tra thực tế

**PASS — suite MainMenu trong Unity Play Mode, 119 assertions:**

- Không Missing Script hoặc serialized reference bị hỏng; Play chỉ có một persistent handler.
- Play/Settings hiển thị trong màn hình và raycast tới đúng Button ở 540×960, 540×1080, 540×1170, 540×1200. Close không bị UI nền chặn.
- Fill Loading nằm trong track ở 0%, 50%, 100% tại cả bốn kích thước; đã chụp và xem ảnh Settings/Loading/MainMenu.
- 4 lượt mở/đóng Settings; 4 lượt ẩn popup từ ngoài và disable/re-enable component: scale và Play được khôi phục, listener Open chỉ có một.
- Đóng Settings không mở khóa Play nếu Play vốn đã bị khóa trước đó.
- Navigation Submit mở/đóng Settings. Kiểm tra riêng bằng cách đưa Escape vào InputSystem: popup đóng, Play mở khóa, scale chính xác `(1,1,1)`.
- Music áp dụng ngay; SFX/haptic lưu preference. Khôi phục lại audio preferences sau bài kiểm tra. Không kiểm tra rung vật lý trên thiết bị.
- Hủy reaction trước native scene load trả lại input; nhấn Play liên tiếp chỉ khởi động một transition.
- 3 chu kỳ MainMenu → Loading → GamePlay → MainMenu: mỗi ván 64 cell, đúng 3 piece, Score 0, BEST lưu vẫn 474, một MenuPresentation.
- Unity biên dịch C# thành công, shader không báo lỗi; `git diff --check` không có lỗi whitespace.

Khi chạy QA đã phát hiện Error Pause của Editor có thể làm tween dừng khi dịch vụ Unity AI phát sinh NoSubscription. Bộ kiểm tra tạm tắt tùy chọn này rồi khôi phục. Đã sửa các lỗi trong chính harness (scope biến và chờ animation theo frame/trạng thái) và chạy lại suite cuối tới ALL CHECKS PASSED.

**Console còn tồn tại ngoài phạm vi:** exception NoSubscription từ `com.unity.ai.assistant/ModelSelectorSuperProxyActions.cs`, không phải script game. Trong lượt compile trước cũng thấy warning CS0108 của ClearPresentation.camera đã có sẵn; không sửa hệ gameplay để xử lý warning này.

**NOT TESTED:** APK/thiết bị Android thật, native ads, rung vật lý và soak 5 phút. EventSystem/UnityEvent/Submit và InputSystem được kiểm tra bằng công cụ trong Editor; không tuyên bố đã thao tác ngón tay trên điện thoại.

## Mở để xem kết quả

Mở `Assets/Scenes/MainMenu.unity`. Không cần kéo/gán reference thủ công. Play, SettingsButton, AdPrivacyOptions vẫn là đối tượng riêng trong `Canvas/MenuSafeArea/ReferenceComposition/AnimatedLayers/DesignCoordinates`; Settings Popup và LoadingPanel vẫn dưới Canvas, chỉnh được qua Inspector.

Trạng thái cuối: Edit Mode, MainMenu đã lưu, không lỗi compile/reference mới, runInBackground và Error Pause đã khôi phục. Ảnh và log: `docs/ui/main-menu-cleanup/play-checks-final.txt`, `manual-escape-check.json`, `editor-final.json`, `scope-changes.json` và các PNG. Bản sao trước sửa ở `Temp/MainMenuCleanupBaseline`; diff chỉ tác vụ ở `docs/ui/main-menu-cleanup/task-changes.patch`. Không dùng reset toàn repo để hoàn nguyên vì workspace có nhiều thay đổi có sẵn.
