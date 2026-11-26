# DDA v2 — thiết lập và kiểm thử

Khảo sát trước khi sửa ở [DDA_Findings.md](DDA_Findings.md). v2 thay khâu chọn hướng và bộ ba khi Tray trống trong GamePlay. Nhánh tạo khối, BoardModel, điểm, luật chơi, thao tác kéo thả, FTUE, hiệu ứng và SDK dùng đường đi hiện tại.

## Thay đổi

| Tệp | Nội dung |
| --- | --- |
| `Gameplay/Difficulty/V2/SkyBlock.Difficulty.asmdef` | Assembly C# thuần, `noEngineReferences`. |
| `V2/BitBoard.cs`, `ShapeCatalog.cs`, `BoardMetrics.cs` | Snapshot 64 bit, xóa đồng thời hai trục, mask cho mỗi hướng/vị trí, độ phủ ô trống và áp lực bàn. |
| `V2/PerformanceTracker.cs`, `DifficultyEvaluator.cs`, `DdaSettings.cs` | Hồ sơ kỹ năng, tham chiếu đầu ván, công thức DDI, nội suy và kiểm tra thông số. |
| `V2/TraySimulator.cs`, `TrayCandidateSelector.cs` | DFS có giới hạn, chọn ứng viên theo tier rồi hình gốc/hướng, softmax, dự phòng hợp lệ. |
| `Gameplay/Difficulty/DdaSpawnAdapter.cs`, `DifficultyDebugOverlay.cs` | Nối model/ShapeData hiện tại, lưu lịch sử cục bộ, telemetry mặc định no-op, log và overlay chỉ trong Editor/Development Build. |
| `Gameplay/Difficulty/DifficultyConfig.cs` | Thêm cấu hình v2 và AnimationCurve vào asset hiện hữu. Các trường v1 vẫn phục vụ hồi phục và kiểm tra cũ. |
| `Gameplay/Shape/TrayManager.cs` | `SpawnNewHand` chọn v2 cho khay trống trước khi gọi `SpawnPiece`. `PrepareDifficultyRun` nhận run sequence và BEST chụp lúc bắt đầu. `OnShapePlaced` ghi nhận sau khi điểm/line đã cập nhật. `OnDestroy` kết thúc lịch sử ván. `Update` chỉ xử lý tùy chọn thời gian/đồng hồ cũ khi bật. |
| `Editor/ShapeTierAnalyzer.cs` | Menu **Block Blast → DDA → Analyze Shape Tiers** báo bbox, độ lấp, độ lõm, số hướng/vị trí, tier đề xuất. Không ghi vào shape. |
| `Tools/DDA/DdaBench.csproj`, `Program.cs` | Đọc catalogue từ GUID trong scene, chạy kiểm thử và bot bằng chính core, BoardModel và công thức điểm thật. |

## Thông số đang dùng

- **R** = max(450, BEST đầu ván); khi có ít nhất năm ván lưu, dùng trung bình 50/50 với P75 của tối đa mười điểm gần đây rồi áp sàn. Dữ liệu lưu chỉ là bộ đếm ván và điểm cuối gần đây trong `DDA.V2.CompletedRuns`, `DDA.V2.RecentScores`. Ghi theo Replay hoặc rời scene được xử lý bình thường. Không có save Board/Tray, lịch sử chưa ghi của ván bị hệ điều hành kill có thể mất.
- **S** nội suy qua (0,0), (.45,.25), (.75,.50), (.93,.70), (1.10,.85), (1.40,1). Nhân gate `clamp(turn/12)`. Ba ván đầu hoặc BEST dưới 450 dùng `.5×clamp(turn/60)`, DDI tối đa .50.
- **P** lấy EMA 6 từ cửa sổ 8 lượt, khởi tạo .30. Xóa line 34%, multi-line 13%, combo 15%, mobility 22%, tránh tạo dead cell 16%. Timing tắt mặc định; khi bật dùng tối đa 10%, bỏ lượt bị gián đoạn và kẹp 30 giây.
- **DDI** = `.55×S_eff + .45×P`, mỗi lượt sinh tăng tối đa .06 và giảm tối đa .12. **B** tách khỏi DDI, lấy occupancy 20%, variant còn chỗ 35%, dead cell 25%, hình chữ nhật trống 20%. Relief dùng ngưỡng .35–.65 và hệ số .70. B cao liên tiếp hai lượt cộng .10 relief rồi giảm dần. Bàn trống sau khi đã có nước đi cũng áp relief .10 và yêu cầu All3, dù do perfect clear hay Board reset. Không có tín hiệu ads/Continue đi vào bộ chọn. Vì thư viện có Single, dead cell luôn bằng 0 trên thư viện hiện tại; metric đã kiểm tra thêm bằng catalogue nhỏ không có Single.
- **E/M/H** nội suy từ 80/20/0, 60/33/7, 40/42/18, 28/42/30, 18/42/40 ở các mốc 0/.25/.50/.75/1. Easy sàn 10% nếu tier tồn tại; tier thiếu chuyển sang tier kề. Không Hard dưới .20, tối đa một dưới .60, tối đa hai thông thường, ba chỉ trên .90 khi B thấp. Hạn chế chuỗi hai Tray có nhiều Hard, tối đa hai variant giống hệt, phạt .50 với nguồn thấy trong ba Tray gần nhất. Ưu tiên F1 nếu catalogue bất thường khiến giới hạn thành phần và nước đi hợp lệ xung đột.
- **Ứng viên:** 16 bộ ba, tối đa bốn thử với trọng số dễ hơn, 4.000 node/ứng viên, 40.000/tray, khoảng 6 ms và cap 64 nghiệm. Nghiệm được đếm theo đường đặt đã duyệt; khi chạm ngân sách đó là cận dưới. Tầng mới/thấp yêu cầu All3; tầng giữa ưu tiên All3 với xác suất ít nhất 70% ở bước chọn chính; tầng cao có thể chọn từ Two trở lên. B cao thử All3 có clear trước khi hạ điều kiện. Dự phòng luôn kiểm tra có nước đi ban đầu. Cùng seed và ngân sách node cho cùng kết quả; giới hạn thời gian thực có thể cắt ở node khác giữa hai máy.

## Đã chạy ngoài Unity

`dotnet run --project Tools/DDA/DdaBench.csproj -c Release -- --games=1000`

- Catalogue 17 nguồn / 41 hướng, loại hướng trùng kể cả mẫu lệch gốc. Kiểm tra sáu bàn mẫu, dead cell không có Single, biên, hàng/cột giao nhau, config sai, tier rỗng, BEST bằng 0/thấp/outlier, mốc .93 và 1.10, snapshot BEST, smoothing và chuẩn hóa trọng số.
- 10.000 đối chiếu với `BoardModel.PlaceAndClear` (2.360 lần đặt hợp lệ). Số line và trạng thái từng ô đều khớp. 240 cặp seed có cùng kết quả theo node budget và Board gốc không đổi. Fallback ngân sách một node vẫn có nước đi.
- 0 byte trên 2.000 lượt chọn sau warm-up và trong từng cohort DDA. Đo `GC.GetAllocatedBytesForCurrentThread` trên core .NET, không tính Instantiate GameObject, khung cảnh Unity, log hoặc overlay.

Mỗi dòng có 1.000 lượt chạy, cap 180 nước đi mỗi lượt. “Random gốc” là nhánh hiện có khi tắt `enabledDda`, chọn nguồn và hướng đều; không phải benchmark bộ chọn v1. Điểm và độ dài theo p10/p50/p90.

| Bot / nhánh | Điểm | Lượt đặt | Lượt chạm cap | None/One/Two/All3 | p50/p95 core (ms) |
| --- | --- | --- | ---: | --- | --- |
| RandomLegal / random gốc | 30/45/123 | 8/11/17 | 0 | 48/118/285/3974 | <.001/<.001 |
| RandomLegal / DDA | 39/80/240 | 14/20/32 | 0 | 0/0/0/7483 | .107/.245 |
| Greedy / random gốc | 35/82/286 | 8/14/23 | 0 | 37/130/434/4998 | <.001/<.001 |
| Greedy / DDA | 83/394/1192 | 17/41/89 | 0 | 0/0/1/16476 | .114/.212 |
| Lookahead / random gốc | 314/1247/3700 | 23/53/125 | 40 | 25/147/797/21284 | <.001/<.001 |
| Lookahead / DDA | 3145/3883/4711 | 180/180/180 | 985 | 0/0/1/59734 | .064/.141 |

| Bot | E/M/H mục tiêu (số slot theo xác suất) | E/M/H thực chọn | All3 ở tầng giữa |
| --- | --- | --- | --- |
| RandomLegal | 16102 / 6147 / 200 | 16326 / 5966 / 157 | 183/183 |
| Greedy | 33296 / 14687 / 1448 | 34188 / 14135 / 1108 | 1577/1578 |
| Lookahead | 99439 / 62820 / 16946 | 99410 / 64300 / 15495 | 30286/30287 |

Không Tray nào trong **83.695** lượt chọn v2 thiếu nước mở đầu khi thư viện còn nước. Không ghi nhận fallback hay timeout trong lượt benchmark trên. Nhánh random cũ có 110 Tray vô nghiệm dù thư viện vẫn có nước. RandomLegal tăng trung bình từ 11,95 lên 21,32 lượt. DDI tăng tối đa .060, giảm mạnh nhất .103 trong các mẫu. Lookahead thử mọi thứ tự với hai vị trí heuristic tốt nhất mỗi bước, không phải giải tối ưu không giới hạn. 985/1.000 lượt Lookahead v2 chạm cap, do đó chưa xác định phân phối độ dài thật. Ở Lookahead, số nghiệm chứng minh trung bình (thấp/cao) là 63,81/64,00 với 29.261/30 Tray All3, **chưa đạt** kỳ vọng ít nghiệm hơn ở DDI cao. Đây là ưu tiên cân bằng tiếp theo.

## Playtest thủ công

**Đã chạy Unity Edit Mode**: 32/32 test hiện có đạt, biên dịch C# thành công. Console sau kiểm thử ghi lỗi kết nối WebSocket của MCP và `NoSubscription` của Unity AI. Không có lỗi DDA.

**Đã chạy Unity Play Mode**: sinh chính xác bộ FTUE và bỏ đếm lượt auto drag; hai nước người chơi xóa hàng cho 315 điểm, DDA nhận Board trống và chứng minh All3. DDA chỉ chọn khi Tray trống, khay đang hiện giữ nguyên trong modal. Game Over xuất hiện trên fixture hết chỗ. Đã gọi handler revive hiện tại, xác nhận giữ Score/BEST/run và nhận All3 trên bàn trống; gọi handler Replay xác nhận reset tracker và chụp BEST mới. Tắt kill switch sinh đủ ba khối qua nhánh gốc. Lượt kiểm tra đầu chưa xác nhận All3 ngay sau clear. Sau khi thêm khởi động nóng bằng Board và seed riêng để tránh tính JIT lạnh vào ngân sách, kiểm thử lại đạt. Một lần chọn trên Board vừa clear trong Play Mode mất .321 ms. Các khóa PlayerPrefs dùng trong bài thử được trả về trạng thái ban đầu, BEST 474.

Mở `Assets/Scenes/MainMenu.unity` rồi Play. Để xem overlay, chọn `Assets/_Project/Resources/DifficultyConfig.asset`, bật **Show Debug Overlay** rồi vào lại Play Mode. Có thể đặt **Debug Seed** trong Editor/Development Build. Các tham số nên so sánh đầu tiên là **Tier Curve** và **Clear Preference** cho người chơi mạnh, **Pressure High** và **Relief Strength** cho người chơi mới. Chỉnh từng biến rồi chạy lại bot để dễ đối chiếu. Chưa thực hiện mười ván thủ công bằng chuột/ngón tay. Hãy thử ít nhất mười ván qua cả luồng người mới và người chơi cũ, gồm thao tác nút Replay, rewarded Continue, Game Over, thoát/mở lại và gợi ý FTUE. Bộ Hint riêng đã được gỡ khỏi dự án trước tác vụ.

**Chưa kiểm tra trên máy Android**: độ trễ Unity/IL2CPP và p95 8 ms trên điện thoại tầm trung; thao tác cảm ứng thật, nền/foreground, và SDK quảng cáo thật. Các số trong bảng là thời gian của bộ chọn .NET Release trên máy phát triển.
