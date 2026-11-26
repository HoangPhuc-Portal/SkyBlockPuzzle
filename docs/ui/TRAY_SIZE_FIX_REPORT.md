# Đồng bộ kích thước block trong Tray

Ngày hoàn tất: 21/11/2026. Unity 6000.3.24f1, xác minh trực tiếp qua Unity MCP.

## Phạm vi và trạng thái tiếp tục

Tiếp tục đúng phần sửa kích thước Tray đã triển khai trước khi phiên làm việc gián đoạn. Hai script runtime đã được sửa và bộ 22 Editor tests đã đạt trước đó. Phiên tiếp tục giữ nguyên các thay đổi runtime, hoàn thiện kiểm thử Play Mode, kiểm tra resize/return, rà soát diff và lưu bằng chứng.

Branch hiện tại: `codex/full-project-cleanup-audit`. Trước nhiệm vụ, Git đã có 481 file deleted, 132 modified và 49 mục untracked. Các thay đổi có sẵn được giữ nguyên; không reset, stash, clean, commit hoặc push. So sánh với HEAD không đủ để tách nhiệm vụ này vì nhiều script đã được di chuyển hoặc chỉnh sửa từ trước. Đối chiếu riêng bằng snapshot và SHA-256 tại `docs/ui/tray-size-fix/baseline-hashes.json`.

## Nguyên nhân

`DraggableShape.BuildVisualShape()` trước đây tính kích thước ô riêng theo số hàng/cột của từng piece. Hình nhỏ được phóng lớn hơn, hình dài bị thu nhỏ hơn. Panel Tray đang có scale X/Y khác nhau (1.1/1.2), slot có scale 0.75, nên ô vuông còn bị kéo thành hình chữ nhật.

Đo trước sửa ở 540×1170: chiều rộng ô dao động 12.021–33.102 px, chiều cao 13.114–36.112 px. Kết quả không đồng đều và không vuông.

## Cách sửa

- `TrayManager` lấy giới hạn hàng/cột từ toàn bộ ShapeData hợp lệ và các hướng xoay thực sự được cấu hình; không cố định theo một hình hoặc kích thước board.
- Tính một kích thước ô chung, vừa cả ba slot và toàn bộ danh mục. `UITheme.trayCellPixels` tiếp tục là giới hạn trên.
- `DraggableShape` bù scale của các parent trên chính piece sinh ra để giữ ô vuông. Không sửa scale/vị trí của Tray hoặc slot trong Scene.
- Cập nhật các tile đã có khi kích thước slot/Canvas thay đổi; không tạo lại GameObject mỗi frame.
- Hit area trong suốt tối thiểu bằng diện tích slot để các hình nhỏ vẫn dễ chọn.
- Khi kéo lên Board, đổi scale theo cùng đơn vị Canvas; khi trả về Tray, nội suy scale sau khi đổi parent để không nhảy sai tỷ lệ.

Kích thước **từng ô** giống nhau; tổng chiều dài/rộng của piece vẫn phụ thuộc hình dạng. Với slot hiện tại, thanh dọc 5 ô là một trong các giới hạn khiến kích thước chung nhỏ hơn một số hình ngắn trước đây. Muốn tăng kích thước đồng loạt vượt giới hạn này sẽ cần thay đổi không gian slot; nhiệm vụ này giữ nguyên bố cục đã thiết kế.

Không thay đổi lựa chọn shape/hướng/màu, DDA, luật đặt/xóa, Score/BEST, callback gameplay hoặc timing animation. Việc duyệt `Variants()` không tiêu thụ số ngẫu nhiên của quá trình spawn.

## File thay đổi

| File | Mục đích |
| --- | --- |
| `Assets/_Project/Scripts/Gameplay/Shape/TrayManager.cs` | Tính kích thước ô chung cho danh mục và các slot. |
| `Assets/_Project/Scripts/Gameplay/Shape/DraggableShape.cs` | Áp dụng kích thước chung, bù parent scale, resize và đổi không gian scale khi kéo/trả. |
| `Assets/_Project/Editor/ShapeLibraryPlayChecks.cs` | Bổ sung kiểm tra kích thước khi kéo; chờ lift thực sự kết thúc và đóng interstitial mô phỏng của Editor khi kiểm tra Replay. |
| `Assets/_Project/Editor/TraySizingChecks.cs` + `.meta` | Bộ QA mới, chỉ chạy chủ động trong Editor; đo mọi shape/hướng/slot/màu và bảo toàn RNG, điểm, occupancy. |
| `docs/ui/TRAY_SIZE_FIX_REPORT.md` và `docs/ui/tray-size-fix/` | Báo cáo, snapshot, diff riêng và kết quả kiểm thử. |

Không sửa Scene, Prefab, ShapeData, Sprite, Texture, Material, Import Settings, package, SDK quảng cáo hoặc script tính điểm. Không cần gán lại Inspector references.

## Kiểm thử thực tế

| Kiểm tra | Kết quả / bằng chứng |
| --- | --- |
| C# compilation sau Unity import | Đạt; Editor sử dụng được các type mới, không còn đang compile khi kết thúc. |
| Editor tests đã chạy trong nhiệm vụ | 22/22 đạt; `tray-size-fix/editmode-results.json`. |
| Toàn bộ danh mục | 17 ShapeData, 41 hướng, mỗi hướng ở cả 3 slot và 8 palette indices. |
| 540×1170 | 123 geometry / 984 palette cases đạt; ô khoảng 13.114×13.114 px. |
| 720×1280 | 123 geometry / 984 palette cases đạt; ô khoảng 17.486×17.486 px. |
| 1080×2160 | 123 geometry / 984 palette cases đạt; ô khoảng 26.228×26.228 px. |
| Tính đồng đều / ô vuông / vừa slot | Tổng 369 geometry và 2,952 palette cases đạt; sai khác do số thực dưới 0.001 px. |
| Kéo/thả mọi hướng | Harness gọi thực `OnBeginDrag/OnDrag/OnEndDrag` cho cả 41 hướng: số tile, kích thước khi lift xong, preview, occupancy chính xác, điểm và từ chối overlap đều đạt. |
| Thanh ngang/dọc 5 ô | Vừa Tray; xóa hàng/cột, kết quả điểm kỳ vọng 315 đạt. |
| Game Over → Replay | Đạt sau khi đóng interstitial mô phỏng của SDK Editor; Board trống, input mở, sinh lại 3 piece. Không thử quảng cáo thật. |
| Cancel / ngoài Board / kéo lặp | Đạt; return đúng parent và scale; placement chỉ một lần; bounce/flash/reset/Continue vẫn hoạt động. |
| Đổi Game View trên cùng hand đang tồn tại | 720×1280 → 1080×2160 → 540×1170 đạt; 3 piece giữ parent/originalScale đồng bộ, Score giữ 0. Sau resize, kéo rồi cancel cũng phục hồi đúng. |
| Reference Scene GamePlay | `PrefabContractValidator.Inspect()` trên các root: 0 vấn đề; `final-editor-state.json`. |
| Rà soát diff / bảo toàn file | Chỉ 3 file có sẵn thay đổi và 2 file QA mới trong Assets/Packages/ProjectSettings so với snapshot trước nhiệm vụ; không mất file nào. `git diff --check` trong phạm vi sửa đạt. |

Hai lần chạy harness ban đầu phát hiện giới hạn của fixture: test cũ giả định Replay không có quảng cáo, và phép đo lift dựa vào thời gian chờ cố định có thể chạy giữa animation khi Editor chậm. Chỉ sửa fixture để đóng SDK Editor simulation và chờ coroutine lift kết thúc (có timeout 2 giây). Giữ nguyên kiểm tra kích thước/điểm/occupancy và logic runtime. Các lần thất bại được giữ trong `shape-library-first-attempt.txt` và `shape-library-resume-first-attempt.txt`; lần chạy đầy đủ cuối đạt trong `shape-library-play-results.txt`.

Ảnh test cũ trong Captures được trả về đúng bản trước nhiệm vụ. Hai output do harness tạo lại ở vị trí người dùng đã xóa được dọn sau khi chép bằng chứng sang thư mục nhiệm vụ, giữ nguyên trạng thái xóa có sẵn của người dùng.

## Cách xem trong Unity và giới hạn

Mở `Assets/Scenes/GamePlay.unity`, nhấn Play. Quan sát từng viên trong ba piece có cùng kích thước; kéo lên sẽ theo kích thước Board, thả ngoài Board sẽ về đúng slot. Có thể chỉnh slot/Canvas trong Inspector như trước; không có reference mới phải kéo thả thủ công.

Ảnh Play Mode cuối: `tray-size-fix/GamePlay-final.png`. Kết thúc ở GamePlay Edit Mode, Scene không dirty, Game View trả về 540×1170, `runInBackground=false`, kỷ lục PlayerPrefs giữ nguyên 474.

Console cuối còn lỗi dịch vụ Unity AI `NoSubscription` từ package `com.unity.ai.assistant`; không phải lỗi compilation hoặc lỗi từ phần sửa Tray. Ghi đầy đủ tại `tray-size-fix/final-console.json`. Không thay đổi package để xử lý ngoài phạm vi.

**NOT TESTED:** APK/thiết bị Android thật, cảm ứng vật lý và quảng cáo thật. Play tests dùng pointer event tổng hợp qua handler hiện có, không phải kéo chuột thủ công toàn bộ 41 hướng. Các ảnh GamePlay theo tỷ lệ màn hình là ảnh runtime trong Unity Editor.

## Hoàn nguyên riêng nhiệm vụ

`tray-size-fix/task-only.patch` chứa diff riêng từ snapshot trước nhiệm vụ, bao gồm file QA mới. `Temp/TraySizeBaseline/` có bản sao trước sửa của ba script đã có. Nếu cần hoàn nguyên, đối chiếu diff rồi chỉ hoàn nguyên các hunk của nhiệm vụ; không reset cả repository và không khôi phục từ HEAD vì sẽ mất thay đổi đã có từ các nhiệm vụ trước. Không áp dụng ngược patch nếu các file đó đã được chỉnh tiếp mà chưa review.
