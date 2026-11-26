**FINAL STATUS: DONE trong phạm vi Editor đã kiểm chứng; native Android/ads NOT TESTED; các module không sửa được ghi SKIPPED trong báo cáo cuối.**

# TASK 06 — tiến độ và quyết định phạm vi

## Baseline / Phase 06.1

- Unity MCP: BlockBlast 6000.3.24f1; MainMenu Edit Mode, scene không dirty, Game View index 0; BEST 474.
- Git: codex/full-project-cleanup-audit, 481 deleted / 132 modified / 53 untracked entries từ trước.
- Snapshot SHA-256 của 1,546 file Assets/Packages/ProjectSettings và rollback C#/Scene/Prefab/assets tại Temp/Task06Baseline.
- Baseline NUnit: 17/17 PASS. Chủ động không chạy GameOverTests vì fixture ghi/xóa khóa PlayerPrefs thật. Không reset dữ liệu thật để test.
- Đã đọc BoardModel, GridBoard, GridCell, ShapeData/ShapeRuntimeData, TrayManager/DraggableShape, DDA, GameManager/GameStateManager, HUD/TrayController/UIManager, GameOver/RewardedGameplay/Settings/PlaySceneLoader; đọc các điểm đăng ký VFX/Audio/Environment.
- Runtime source không đổi từ nhiệm vụ Mobile Drag vừa hoàn tất. Toàn bộ asset/source hash khớp nhiệm vụ Mobile Drag trước đó. Lượt so sánh đầu đọc JSON UTF-8 bằng codepage Windows tạo báo cáo path sai; đã sửa thao tác đọc UTF-8, không có asset đổi tên/mất file và không thao tác tài nguyên.
- Lỗi có sẵn: Unity AI NoSubscription; MenuPresentation Animator state không tìm thấy. Không sửa asset/animation được bảo vệ.

## Quy trình thực hiện

1. 06.2: thêm characterization độc lập trên code cũ (model/cell/placement/clear/rotation/score/state), kiểm tra PlayerPrefs chỉ đọc; lấy baseline hành vi và benchmark availability.
2. 06.3: occupancy thuộc BoardModel khi Cell được bind. Giữ fallback cho Cell chưa bind; không copy lại model vào chính nó. CanPlaceShapeAnywhere đồng bộ một lần trước khi duyệt vị trí, giữ nguyên thứ tự duyệt và validation rule. Compile + regression trước bước tiếp.
3. 06.4: audit/characterization Shape; SKIPPED thay đổi kiến trúc nếu không có nhu cầu thực. Giữ assets/policy/selection/RNG.
4. 06.5: audit + Play QA Tray/Drag; SKIPPED thay đổi cảm giác hoặc input architecture mới. Không sửa DraggableShape hay UITheme.
5. 06.6: chuyển phép phát hiện row/column đầy về BoardModel, tái sử dụng cho simulation và actual clear; GridBoard giữ union/snapshot/render/score/events đúng thứ tự cũ. Compile + regression.
6. 06.7: tách phép tính combo/gain thành value result C# thuần; GameManager tiếp tục sở hữu score/state, persistence và thứ tự event. Không đổi UpdateRecord, Save, SDK, GameState transitions.
7. 06.8: integration Play tests, references, API/serialization/hash, Console, Git diff và báo cáo cuối.

## Ownership / dependency chính

- BoardModel: bool[,] occupancy và placement predicate. GridCell.IsOccupied đọc model khi bind, localOccupied chỉ hỗ trợ lifecycle/legacy chưa bind.
- GridBoard: adapter Scene/World coordinates, preview/view, commit, VFX snapshot và điều phối score/events; hiện còn scan line trùng với BoardModel.PlaceAndClear.
- ShapeData: asset gốc/rotation policy. ShapeRuntimeData: hướng đã chọn, normalized matrix, read-only Cells. DDA/Tray quyết định spawn; không reroll trong view.
- TrayManager.currentShapes: 3 slot; spawnedShapes: lifetime cleanup. Hai collection có mục đích khác nhau.
- DraggableShape: pointer ownership, threshold, screen offset/follow, rendered-center preview/drop; Board quyết định validation. Giữ nguyên toàn bộ.
- GameManager: current score/BEST/combo/coins, run sequence và input lock. GameStateManager: enum state/timeScale. RewardModalOpen: lock bổ sung do popup/reward; giữ hợp đồng hiện có.
- GameHUD/UIManager: hiển thị và tween, không là nguồn score. GameOverController: delay/popup/reset/revive, RewardedGameplay/provider và AdsManager sở hữu request/callback quảng cáo.
- Events -> Audio/ClearPresentation/BubblePop/Mascot/Environment. Giữ nguyên thứ tự dispatch và nội dung snapshot.

## Chưa làm

Runtime chưa refactor. Characterization sau sửa lỗi lấy mẫu trong fixture: 24/24 PASS; 27,648 model cases, 492 actual GridBoard edge/corner cases, 11,016 score cases. Baseline availability median 28.6168 ms / 500 full-board calls (Editor, 5 samples). Play baseline Mobile: PASS 41/41 tại viewport thực của Device Simulator 1284x2778. GameView preset 540 bị Simulator override, không báo nhầm là 540. Đang xác minh baseline Shape/GameOver/Replay bằng mode read-only BEST. Không thêm Manager/DI/interface hay di chuyển script. Report cuối: docs/refactor/TASK_06_CORE_GAMEPLAY_REPORT.md.

## Phase 06.3 DoD

DONE: GridCell binding predicate + SyncModel bound no-op + availability sync once. Compile/24 tests + full 41-orientation mobile Play suite PASS. BEST unchanged 474. Editor no-move median 28.6168 -> 1.4855 ms/500 calls. Module next: add 256-case actual-clear characterization before centralizing line detection. Shape/Block/Drag runtime remains unchanged.

## Phase 06.6

Trước đổi detection: thêm ClearParity, 25/25 PASS gồm 256 actual board cases. Sau đổi: 26/26 PASS gồm kiểm tra model detection không đổi occupancy và không giữ stale flags/lists. BoardModel.FindCompletedLines dùng chung MarkCompletedLines với simulation; GridBoard giữ mọi bước union/snapshot/score/events. Đang Play regression trước bước Score.

## Phase 06.6 DoD / Phase 06.7

DONE detection: 26/26 tests và 41 orientations Play/clear/GameOver/Replay PASS, saved BEST unchanged. Score phase: added internal readonly PlacementScore value, GameManager keeps all state/guards/save/event dispatch. 27/27 tests PASS including 72 pure score boundaries and 11,016 existing progression cases. Final Play integration running. No production changes to Shape/Tray/Draggable/State/Ads/Save schema.

## Phase 06.7 DoD / integration

DONE: 27/27 EditMode tests, final Block Interaction/Continue, final Mobile 41 orientations, final Shape/GameOver/Replay all PASS. BEST remains 474, no test reset/restore preference writes in read-only modes. MainMenu Play called twice -> single GamePlay, 64 cells, 3 pieces, score zero. No Android device in adb list; native Touch/build/ads not tested. Final preservation/report/cleanup in progress.

## Final delivery

Report: docs/refactor/TASK_06_CORE_GAMEPLAY_REPORT.md. API/schema 98/98 preserved, new PlacementScore only. 1,539/1,546 baseline files identical; 7 C# changes and 6 new task C#/meta; no missing baseline asset. External new MainMenu PNG/meta preserved and excluded from rollback. Old QA outputs restored. MainMenu Edit Mode clean; original GameView/custom-size/background settings restored; BEST 474. No commit/push/reset/stash/clean.
