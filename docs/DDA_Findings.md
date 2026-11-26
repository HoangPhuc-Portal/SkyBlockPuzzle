# DDA v2 — khảo sát trước khi sửa

Baseline trên nhánh `codex/full-project-cleanup-audit` có nhiều tệp đã thay đổi, gồm mã Gameplay, scene và asset. Các phần dưới đây mô tả nội dung workspace trước khi triển khai v2.

1. **Sinh khối.** `Scripts/Gameplay/Shape/TrayManager.cs`: `Start` sinh lượt đầu, `OnShapePlaced` sinh lại khi đã tiêu thụ ba khối. `DraggableShape.FinishDrag` gọi `GridBoard.TryPlaceShape` trước khi báo Tray. `GridBoard.ProcessCompletedLines` sửa occupancy và tính điểm đồng bộ rồi phát event âm thanh/VFX. Vì vậy lượt mới nhìn thấy bàn đã xóa line, không chờ animation. FTUE gọi `SpawnTutorialHand` riêng với bộ 3–2–3 và bỏ ghi nhận thao tác demo.
2. **Xoay.** `Scripts/Data/ShapeData.cs`: `Variants` xoay tối đa bốn góc, `UniqueRotations` loại theo `ShapeRuntimeData.Key` chuẩn hóa. `CreateRuntime` chọn hướng khi spawn. `DraggableShape.SetupRuntime` dùng hướng đã chọn, không có thao tác xoay của người chơi trong Tray.
3. **Board và kiểm tra hợp lệ.** `GridBoard.GRID_SIZE = 8`. `BoardModel` lưu `bool[,]`, dùng `CanPlace`, `FindCompletedLines`, `MarkCompletedLines` và `PlaceAndClear`. Hàng/cột được đánh dấu trên cùng trạng thái trước khi xóa. `TrayManager.CheckGameOverCondition` gọi `GridBoard.CanPlaceShapeAnywhere`, dùng cùng luật `CanPlace`. Không còn hệ Hint thường. Gợi ý FTUE là lớp hiển thị riêng.
4. **Điểm.** `Scripts/Core/Managers/PlacementScore.cs`, `Calculate`: số ô đặt + `10 × lines² × combo` + 300 nếu perfect clear. Combo tăng khi clear, tối đa 8, reset sau ba lượt liên tiếp không clear. Không đổi công thức trong v2. Đo nhanh trước khi sửa bằng 250 ván mỗi bot với seed 61242, ba shape/hướng rút như nhánh random cũ; chỉ thống kê ván thực sự đạt mốc:

   | Bot | Lượt 10 | Lượt 30 | Lượt 60 |
   | --- | ---: | ---: | ---: |
   | RandomLegal | 41 (194 ván) | — (0) | — (0) |
   | Greedy | 73 (247 ván) | 454 (99 ván) | 1164 (12 ván) |

   Giá trị là trung vị, không phải số liệu người chơi thật. Chọn sàn tham chiếu khởi đầu **450** dựa trên mốc 30 lượt Greedy. Kết quả ván dài có thiên lệch vì chỉ tính các ván sống tới mốc.
5. **Kỷ lục và lưu tiến trình.** `GameManager.Awake` đọc PlayerPrefs `BlockBlast_HighScore`. `ScorePlacement → UpdateRecord` và Game Over cập nhật kỷ lục; `RoundStartHighScore` lấy lúc `Awake` và `ResetRound`. Không tìm thấy lưu Board, Tray hoặc ván đang chơi. FTUE chỉ lưu bước hướng dẫn.
6. **Replay, Continue và Undo.** `Scripts/UI/GameOverController.cs`: `ResetRound` dọn Tray, reset Board, tăng `RunSequence` và reset Score/Combo, sinh lại và mở khóa. Luồng revive dọn Tray/Board, giữ Score và `RunSequence`, reset Combo, sinh lại. Không có Undo. Vì F2 cấm dùng tín hiệu Continue, v2 chỉ nhận trạng thái bàn và kỹ năng: bàn trống giữa ván được áp cùng tiêu chí an toàn bất kể do perfect clear hay reset gameplay. Không truyền callback hay trạng thái xem quảng cáo vào DDA.
7. **Thư viện thật.** `Assets/Scenes/GamePlay.unity` gán 17 asset, 41 hướng khác biệt, có cả hai shape đường chéo. `ShapeData.difficulty` đã là trường tier duy nhất và có chỉnh qua `ShapeDataEditor`. Giữ GUID và tier hiện có để chủ dự án duyệt báo cáo analyzer.

   | Shape | Ô | Bbox ngang×dọc | Hướng | Tier hiện tại |
   | --- | ---: | --- | ---: | --- |
   | Single | 1 | 1×1 | 1 | Easy |
   | Line_2 | 2 | 1×2, 2×1 | 2 | Easy |
   | Line_3 | 3 | 1×3, 3×1 | 2 | Easy |
   | Line_4 | 4 | 1×4, 4×1 | 2 | Medium |
   | Line_5 | 5 | 1×5, 5×1 | 2 | Hard |
   | Square_2x2 | 4 | 2×2 | 1 | Easy |
   | Square_3x3 | 9 | 3×3 | 1 | Hard |
   | Rectangle_2x3 | 6 | 2×3, 3×2 | 2 | Medium |
   | SmallCorner_3 | 3 | 2×2 | 4 | Easy |
   | L_4 | 4 | 2×3, 3×2 | 4 | Medium |
   | J_4 | 4 | 2×3, 3×2 | 4 | Medium |
   | LargeCorner_5 | 5 | 3×3 | 4 | Hard |
   | T_4 | 4 | 2×3, 3×2 | 4 | Medium |
   | S_4 | 4 | 2×3, 3×2 | 2 | Medium |
   | Z_4 | 4 | 2×3, 3×2 | 2 | Medium |
   | Diagonal_2 | 2 | 2×2 | 2 | Medium |
   | Diagonal_3 | 3 | 3×3 | 2 | Hard |

8. **Chế độ.** `ProjectSettings/EditorBuildSettings.asset` bật MainMenu và GamePlay. `TestQC` không thuộc build. Gameplay phát triển theo lượt ba khối tới khi hết chỗ; chưa thấy mode theo level/mục tiêu. FTUE là cùng ván chơi và giữ bộ mẫu riêng.

## Kết luận tích hợp

`DifficultyConfig.asset` đã gắn trong GamePlay. V1 dùng `HandSelector`, `HandViability`, `BoardOpportunity`, `DifficultyState`; giữ chúng làm đường so sánh và dự phòng có kiểm tra. Kill switch hiện hữu `enabledDda` tắt DDA và giữ nhánh random gốc. V2 chỉ chạy tại lượt Tray trống, dùng snapshot BitBoard để cô lập trạng thái thật. Nếu dùng đường dự phòng, xác minh lại điều kiện còn ít nhất một khối đặt được trước khi spawn.
