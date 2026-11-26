# Nâng cấp Drag & Drop trên Mobile

Hoàn tất trong Unity Editor qua MCP ngày 21/11/2026, Unity 6000.3.24f1.

## Khảo sát và nguyên nhân

Đã đọc task đính kèm, AGENTS.md gốc và skill Unity MCP; kiểm tra Git, prefab sinh piece, Canvas, UITheme, TrayManager, DraggableShape, GridBoard, PieceView và các bộ kiểm tra hiện có.

- Prefab đang sử dụng: `Assets/_Project/_Assets/SkyIslandGameplay/Prefabs/GameplayPiece.prefab`, với `DraggableShape` xử lý input.
- Canvas thực tế là **Screen Space - Camera**, dùng `Main Camera`. Board ở World Space, dùng mặt phẳng Z để chiếu vị trí lên board.
- Offset 100 px đã tồn tại nhưng được đo tới **tâm** block. Hình cao, đặc biệt thanh 5 ô, vẫn có phần nằm dưới ngón tay.
- Animation lift trước đây chỉ nội suy scale; vị trí nhảy ngay lên offset. Preview và thả cũng lấy lại vị trí từ pointer ở hai nơi riêng biệt.
- Chưa có ngưỡng kéo riêng trong UITheme hoặc tùy chọn làm mượt theo ngón tay.

Trước nhiệm vụ: branch `codex/full-project-cleanup-audit`, 481 deleted / 132 modified / 51 untracked entries. Giữ nguyên các thay đổi trước đó. Không reset, stash, clean, commit, push hoặc đổi branch.

## Hành vi sau sửa

1. `IInitializePotentialDragHandler` cho piece tự kiểm tra ngưỡng pixel, không sửa `EventSystem.pixelDragThreshold` toàn cục. Chạm hoặc rung tay dưới ngưỡng không nâng, không phát drag sound, không đặt block.
2. Khi vượt ngưỡng, dùng tween lift hiện có để nâng **vị trí và scale** từ vị trí thực ban đầu. Bắt đầu kéo không teleport, kể cả chạm lệch tâm trong hit area của slot.
3. Offset luôn theo **Vector2.up của Screen Space**. Cộng kích thước phần dưới của block ở scale kéo vào offset để toàn bộ hình nằm trên ngón tay, bao gồm các hình cao/dài.
4. Mặc định theo ngón tay trực tiếp, không có độ trễ đuổi theo. Có thể bật exponential follow bằng `Drag Follow Speed`; dùng unscaled delta time. Khi đã nâng xong, giới hạn cạnh dưới bảo đảm ngón tay kéo nhanh lên trên không vượt qua và che block đang follow mượt.
5. Preview lấy tâm block UI **đang hiển thị**, chuyển qua camera Canvas rồi raycast camera Board xuống mặt phẳng Board. Thả dùng cùng đường tính anchor này.
6. Nếu bật follow smoothing, thả tại footprint đang nhìn thấy, không nhảy tới target còn chưa được vẽ. Mẫu pointer lúc thả cũng đi qua cùng đường cập nhật, không cộng offset lần thứ hai.
7. Trả về Tray, tắt glow, xóa Preview/Highlight, Game Over cancellation và callback đặt block được tái sử dụng. Bổ sung hủy kéo khi ứng dụng pause; bỏ qua pointer khác trên cùng piece đang được kéo.

Giữ nguyên scale kéo 1.1, thời gian lift 0.1 giây, kích thước đồng đều trong Tray, thuật toán kiểm tra vị trí/xóa hàng-cột, công thức Score/BEST, DDA, Game Over, Continue và quảng cáo. Không thay đổi thiết kế UI, Camera, Sprite hoặc Hierarchy.

## Cấu hình Inspector

Chọn `Assets/_Project/_Assets/SkyIslandGameplay/Configs/GameplayTheme.asset` → nhóm **Drag**:

| Thuộc tính | Giá trị hiện tại | Ý nghĩa |
| --- | --- | --- |
| Drag Offset Y (screen pixels) | 100 | Khoảng trống từ pointer tới cạnh dưới của block sau khi nâng xong; không còn là khoảng cách tới tâm. |
| Drag Follow Speed | 0 | 0: theo ngay, tránh lag. Ví dụ 25: bật follow mượt theo thời gian, đơn vị mỗi giây. |
| Drag Start Threshold | 12 | Di chuyển tối thiểu theo screen pixels để bắt đầu kéo. |
| Drag Lift Time (Block interaction) | 0.1 | Thời gian nâng và phóng scale ban đầu; tái sử dụng cấu hình có sẵn. |

Offset và threshold là pixel thực của màn hình, không phải world units hoặc reference-resolution units. Tâm của hình cao được đẩy xa hơn tâm hình thấp để cùng giữ khoảng trống dưới block. Có thể chỉnh các giá trị này trực tiếp trên asset. Với piece không có UITheme, `dragOffsetYScreen` trên DraggableShape vẫn là giá trị fallback; prefab hiện tại dùng UITheme.

Không cần kéo thêm reference vào Inspector. Theme asset và prefab giữ nguyên nội dung file; hai trường mới lấy giá trị mặc định từ UITheme cho tới khi người dùng chỉnh/lưu asset trong Unity. Cuối nhiệm vụ đã chọn sẵn GameplayTheme trong Editor để dễ tìm các trường.

## File đã sửa/tạo

| File | Thay đổi |
| --- | --- |
| `Assets/_Project/Scripts/Gameplay/Shape/DraggableShape.cs` | Threshold/pointer ownership, lift position, screen clearance theo chiều cao, follow và anchor chung cho Preview/drop, pause cancellation. |
| `Assets/_Project/Scripts/UI/UITheme.cs` | Giữ tên serialized `dragOffset`, thêm nhãn/tooltip và hai trường `dragFollowSpeed`, `dragStartThreshold`. |
| `Assets/_Project/Editor/ShapeLibraryPlayChecks.cs` | Cập nhật fake input đúng camera Canvas/ngưỡng kéo và effective offset. |
| `Assets/_Project/Editor/BlockInteractionChecks.cs` | Cập nhật fake input, offset và chờ lift kết thúc trước khi đặt. |
| `Assets/_Project/Editor/DifficultyPlayChecks.cs` | Cập nhật fake input/offset; chờ lift và đóng interstitial mô phỏng trong fixture Replay. |
| `Assets/_Project/Editor/MobileDragPlayChecks.cs` + `.meta` | Bộ Play QA mới; chỉ chạy chủ động bằng menu, clone theme trong bộ nhớ, không sửa asset thiết kế. |
| `docs/ui/MOBILE_DRAG_REPORT.md`, `docs/ui/mobile-drag/` | Báo cáo, baseline, diff riêng, bằng chứng kiểm thử và kiểm tra bảo toàn. |

## Kết quả kiểm thử

| Trường hợp | Kết quả thực tế |
| --- | --- |
| C# compilation | Đạt sau import; các script runtime và QA sử dụng được trong Editor. Không có lỗi C# mới. |
| Chạm không kéo / dịch 5 px dưới ngưỡng 12 px | Đạt; parent, vị trí, scale và occupancy không đổi; không còn pending state sau thả. |
| 17 ShapeData / 41 hướng tại 540×1170 | Đạt đủ 41, di chuyển bốn hướng, clearance 100 px dưới hình sau lift, Preview/drop/Score đúng. |
| Cùng bộ kiểm tra tại 720×1280 | Đạt đủ 41. |
| Cùng bộ kiểm tra tại 1080×2160 | Đạt đủ 41. Tổng ba viewport: 123 lần kiểm tra hướng. |
| Kéo nhanh / thả ngay cùng frame khi lift chưa xong | Đạt; occupancy đúng footprint của tâm block hiển thị. |
| Follow Speed = 25 / timeScale = 0 | Đạt; follow dùng unscaled time, giữ clearance khi kéo nhanh lên trên, Preview theo block, thả không nhảy tới target chưa hiển thị. |
| Ra ngoài Board / thả sai / overlap | Đạt; Preview/Highlight bị xóa, không đổi occupancy, về đúng parent/vị trí/scale. Overlap được xác minh thêm trong regression đầy đủ. |
| Pointer khác trên cùng piece | Đạt; không di chuyển hoặc kết thúc drag của pointer đang sở hữu. |
| Hoàn thành đồng thời hàng và cột | Đạt; 15 ô highlight, ra khỏi vị trí thì tắt, quay lại thì hiện; đặt xóa cả hai, perfect-clear score vẫn 341. |
| Pause ứng dụng / hủy kéo | Đạt trong mô phỏng callback Editor, return hoàn tất, không còn drag/pending/returning. |
| Shape Library regression | Đạt 41 hướng với handlers thực, số tile, kích thước kéo, preview, occupancy, score và invalid overlap. Thanh dài clear đúng; Game Over/Replay đạt sau đóng SDK Editor simulation. |
| Block Interaction regression | Đạt lift, invalid/outside return, cancel, drag lặp, placement một lần, bounce/flash, preview, clear/reset, Game Over và Continue sinh 3 piece. |
| DDA regression | Đạt 12 hand / 36 lần đặt thực; hướng đã chọn không đổi, occupancy và clear khớp simulation; Continue/Replay và snapshot record giữ đúng. |
| Editor tests | Lần cuối sau ràng buộc clearance: MCP job `83a3159616b04c9bb48cc91dffb4eab7`, 22/22 Passed, 0 failed, 0 skipped; đủ kết quả từng test trong `editmode-final.json`. Payload lần đầu bị thiếu phần result sau reconnect vẫn giữ tại `editmode-results.json`. |
| Scene references | Validator trên mọi root GamePlay: 0 vấn đề. Scene không dirty khi kết thúc. |
| Diff / file bảo toàn | So với SHA-256 của 1,544 file trước nhiệm vụ: chỉ 5 script đã có được sửa, thêm script QA và meta; không mất file project nào. Scene/Prefab/art/config asset/SDK/packages/Score/Save không đổi. |

Kiểm tra mới chạy qua `Block Blast → Tests → Run Mobile Drag Play Checks` khi đang Play Mode. Đây là test có reset ván/scene chủ động; dùng khi không cần giữ ván đang chơi. Ba kết quả ở `play-540x1170.json`, `play-720x1280.json`, `play-1080x2160.json`. Các pointer events là dữ liệu tổng hợp gọi handlers thực, bao gồm ID mouse và touch; chưa phải thao tác cảm ứng phần cứng.

Các lần test đầu phát hiện fixture cần điều chỉnh: chờ return bằng thời gian cố định có thể chạy trước coroutine khi Editor chậm; fixture cũ dùng camera null cho Canvas Camera; fixture DDA giả định Replay miễn quảng cáo. Đã sửa **bộ test**, giữ nguyên assertion và code gameplay/Ads. Bằng chứng thất bại vẫn giữ tại `play-first-attempt.json`, `shape-library-first-attempt.txt`, `dda-first-attempt.txt`; các kết quả cuối đều đạt. Bộ test chỉ đóng mock interstitial của SDK trong Editor, không thử quảng cáo thật.

## Giới hạn và trạng thái cuối

- ADB chạy thành công và trả danh sách thiết bị trống. **Android Touch trên thiết bị thật: NOT TESTED.** Không tạo APK trong nhiệm vụ này.
- Console cuối còn Unity AI `NoSubscription` từ package `com.unity.ai.assistant`. Cảnh báo CS0108 của `ClearPresentation.camera` cũng đã tồn tại khi compile trước đó. Không sửa package hoặc script ngoài phạm vi để che các thông báo này. Chi tiết Console cuối lưu trong `console-final.json`.
- Kết thúc tại `Assets/Scenes/GamePlay.unity`, Edit Mode, không dirty/không compiling, Game View trả về 540×1170, runInBackground=false, PlayerPrefs high score giữ nguyên 474.
- Output test cũ trong Captures/docs được bảo toàn; những file do harness tạo lại tại vị trí đã bị người dùng xóa được chép sang thư mục nhiệm vụ rồi dọn, giữ trạng thái xóa trước đó.

Để thử: mở GamePlay, Play, chạm/kéo hoặc dùng chuột. Chỉnh cảm giác kéo tại GameplayTheme như bảng trên. Không cần thao tác gán prefab/reference thủ công. Xác minh tiếp trên điện thoại thật khi có thiết bị kết nối, đặc biệt mức clearance và threshold phù hợp mật độ điểm ảnh của thiết bị.

## Diff và hoàn nguyên riêng

`mobile-drag/task-only.patch` so với snapshot trước nhiệm vụ và `Temp/MobileDragBaseline/` chứa bản gốc của 5 script đã sửa. Chỉ hoàn nguyên các hunk của nhiệm vụ sau khi review, tránh áp ngược nếu file đã được chỉnh tiếp. Không khôi phục từ HEAD hoặc reset toàn repository vì có nhiều thay đổi từ trước. `preservation-check.json` và `final-hashes.json` ghi bằng chứng bảo toàn.
