# TASK 05.1 — Formatting & Comment Cleanup

Ngày 20/11/2026 — Sky Block Puzzle, Unity 6000.3.24f1, Android target.

Đã hoàn thành phần formatting/comment trong phạm vi được phép, với giới hạn kiểm thử
ghi rõ dưới đây. Không thực hiện TASK 05.2 hoặc 05.3. Bộ test Editor còn một test
thất bại đã tái hiện trước khi định dạng GameManager; không sửa nghiệp vụ hoặc test
fixture để làm xanh kết quả.

## 1. Git và phạm vi

- Branch hiện hành: `codex/full-project-cleanup-audit`.
- HEAD gần nhất: `af13fbf`, ngày 14/11/2026. Không có đủ bằng chứng để gọi commit đó
  là bản ổn định; không checkout hoặc dùng commit này để khôi phục project.
- Trước tác vụ: 486 entries deleted, 58 modified, 35 untracked. Đây là trạng thái
  có sẵn. Không reset, clean, stash, commit, push hoặc xóa file.
- Lưu trạng thái/diff trước sửa và SHA256 của 1.536 file thuộc Assets, Packages,
  ProjectSettings. Định dạng bắt đầu từ nội dung hiện tại, không lấy lại code từ HEAD.
- Đã đọc AGENTS.md gốc; không tìm thấy hướng dẫn AGENTS.md con áp dụng.

| Phân loại | Số file | Xử lý |
|---|---:|---|
| FORMAT_REQUIRED | 89 | Đã định dạng và kiểm tra |
| ALREADY_CLEAN | 4 | Giữ nguyên byte |
| COMMENT_CLEANUP_REQUIRED | 5 | Nhóm chéo trong 89 file; 12 chỉnh sửa comment đã review |
| HIGH_RISK | 0 | Không có file parse lỗi phải bỏ qua; các thay đổi runtime nhạy cảm vẫn bị cấm |
| EXCLUDED | 26 | 13 file trong thư mục được bảo vệ; 13 file SDK/tutorial ngoài `_Project` |

Tổng số file C# trong Assets: 119. Phạm vi mã dự án có thể xử lý: 93 file.
Không tìm thấy mã riêng ngoài `_Project` cần đưa thêm vào phạm vi. Không chỉnh code
trong Package Cache, SDK hoặc code sinh tự động.

## 2. Audit và quy tắc đã áp dụng

Những trường hợp đã xác minh gồm ClearPresentation nén cả method/statement vào một
dòng, UIArtVariants có dòng 1.020 ký tự, GameplayUIInstaller có dòng 847 ký tự;
BoardModel, UITween, SafeArea và nhiều Editor helper dùng braces/spacing không thống nhất.

- 4 spaces, Allman braces, một statement độc lập mỗi dòng.
- Tách method/lambda block nén; khoảng trắng toán tử, using, initializer và lời gọi
  dài được trình bày rõ hơn. Giữ thứ tự using/member/statement.
- Thêm braces cho embedded statement được xác minh an toàn. Không đổi điều kiện,
  toán tử, return/break/continue, literal, identifier hoặc callback.
- Giữ expression-bodied member ngắn; không chuyển đổi hàng loạt public API.
- Rà soát thêm XML-doc indentation, auto-property và fluent chain.
- Giữ nguyên UTF-8/BOM và CRLF/LF của từng file. Không thay line ending toàn repo.
- Một số literal thông báo/interpolated string dài vẫn được giữ nguyên; không
  chia literal hoặc nối chuỗi mới chỉ để đạt giới hạn cột.

Công cụ: Roslyn/Formatter có sẵn trong .NET SDK cục bộ, chạy ngoài Assets tại
`Temp/Task051Formatter`; không thêm NuGet/Unity package hoặc SDK vào game.
Áp dụng theo 12 nhóm tối đa 10 file: helper → Editor/tests → UI → Audio/Animation/
Environment → Gameplay → Core/Managers → Ads. Sau đó review ba nhóm layout nhỏ.
Có kiểm tra diff và biên dịch sau các nhóm; các checkpoint có bằng chứng trong thư
mục `task-05-1`. Các nhóm đầu được xác minh qua Console/state và lệnh thực thi Editor.

Tạo `.editorconfig` chỉ áp dụng cho Scripts/Editor/Tests do dự án sở hữu; không có
rule rename, organize-imports hoặc analyzer kiến trúc. Tạo `CODING_STANDARDS.md`.

## 3. Comment cleanup

Danh sách đầy đủ trước/sau và đường dẫn nằm trong `task-05-1/comment-cleanup.json`.

- ShapeController: bỏ các bước hướng dẫn sửa code và comment chỉ đọc lại câu lệnh;
  giữ lý do dùng tọa độ pointer của EventSystem cho chuột/touch.
- BlockTileUI: rút gọn class summary; bỏ XML-doc chỉ lặp lại property/method và
  comment GetComponent hiển nhiên. Giữ lý do không tint thêm màu lên artwork.
- GridBoard: thay ba dòng banner trang trí bằng một chú thích ngắn về preview.
- GameHUD: sửa câu chữ chú thích về binding field cũ, tránh phụ thuộc nhãn BEST của
  layout trước. Không đổi field, reference hoặc nội dung UI runtime.
- GameEvents: bỏ header chỉ nhắc lại tên các hàm Trigger.

Giữ comment thuật toán, lifecycle, serialization, prefab/animation dependency,
workaround, balancing, privacy/COPPA và Rewarded callback. Không xóa thông tin pháp
lý/attribution; SDK chỉ đọc. Không xóa code nghi ngờ chết, method, field, class hay using.

## 4. Diff review và bảo toàn

- 89 script thay đổi; tổng số dòng từ 8.706 thành 17.342 do tách code nén. Đây không
  phải số dòng logic mới. Không thêm script gameplay, manager, interface hoặc class.
- AST/token trước–sau được đối chiếu trên C# 9 ở bốn cấu hình: Editor/Android,
  Android, iOS và không symbol. Cây sau sửa chỉ khác các block điều khiển được phép;
  token/literal/identifier và thứ tự vẫn khớp cây kỳ vọng từ nguồn gốc.
- Sau khi loại các block mới bằng annotation, cây/token phải tái tạo nguồn trước
  định dạng. Kiểm tra comment/directive riêng; 93/93 file đạt. Không còn các
  statement độc lập bị nén cùng dòng trong các block đã kiểm tra.
- Không đổi namespace, access modifier, signature, public API, serialized field,
  attribute value/default, UnityEvent target hoặc execution order.
- `git diff --check` trên 89 script: PASS. Diff tổng repo còn whitespace có sẵn ở
  AdsConfiguration.asset; không chỉnh asset ngoài phạm vi để làm sạch kết quả.
- Đối chiếu cuối: không mất file baseline; chỉ 89 C# trong whitelist thay đổi.
  Không đổi Scene, Prefab, meta/GUID, Package, SDK, ProjectSettings hoặc asset data.
  308 file/folder meta trong sáu thư mục bảo vệ giữ nguyên byte.
- Inspector/UnityEvent contract scan MainMenu và GamePlay: 0 issue mỗi scene.
- Kỷ lục PlayerPrefs xác minh cuối vẫn 474; test scoring/audio có phục hồi dữ liệu.
- Các báo cáo của tác vụ UI/Ads cũ bị harness dùng làm đầu ra đã được sao lưu, lấy
  kết quả mới vào thư mục tác vụ này và phục hồi bản cũ, không để ghi đè báo cáo trước.

## 5. Validation thực tế

| Kiểm tra | Kết quả trong tác vụ này |
|---|---|
| Unity import/C# compile | PASS, không compiler error mới |
| Roslyn token/AST/directive/comment, BOM/newline | PASS 93 file, bốn cấu hình |
| Editor NUnit `BlockBlast.Editor.Tests` | 6/7 PASS; một lỗi test có sẵn ghi bên dưới |
| ScoringChecks | PASS: gains 4/14/45/124/314/14, combo grace/cap, persistence, reset |
| UI lifecycle trong Play Mode | PASS sáu nhóm: Button, Menu/Settings 5 vòng, GameOver gián đoạn, loading/double Play, ba piece |
| Block interaction trong Play Mode | PASS drag, valid/invalid/outside/cancel, bounce/flash, preview, clear/reset, GameOver/Continue |
| Audio trong Play Mode | PASS AudioSource, volume/mute/settings lưu, click/drag/place/clear/GameOver, singleton qua scene |
| LevelPlay request/config | PASS bảy kiểm tra duplicate/late/cancelled/failed request |
| LevelPlay phiên Play mới | PASS banner Menu, ẩn ở Gameplay, Continue close-before-reward, Replay interstitial, về Menu |
| Missing reference/UnityEvent contract | PASS MainMenu và GamePlay, 0 issue |
| Android APK/IL2CPP/native ads | NOT TESTED |
| iOS build/device | NOT TESTED; chỉ kiểm tra syntax/preprocessor |
| Touch, rung, notch trên máy vật lý | NOT TESTED |
| Ma trận responsive bốn tỷ lệ | NOT TESTED lại trong tác vụ formatting; Scene/layout giữ nguyên byte |
| Các menu test Editor khác không nêu trên | NOT TESTED |

Project-owned test assembly hiện có là `BlockBlast.Editor.Tests`, giới hạn Editor.
Không có assembly NUnit PlayMode riêng trong `_Project`; các kiểm tra Play Mode
nêu trên là menu harness chạy trực tiếp trên các scene đang Play trong Unity.

Test `GameOverTests.RecordIsStrictAndResetPreservesHighScore` thất bại với
`High score not persisted`. Đã tái hiện trước khi định dạng GameManager/GameOverTests:
fixture đặt HighScore model=100 nhưng không cô lập PlayerPrefs đang lưu 474, rồi
đòi record persisted=200. Nguồn scoring hiện tại bảo vệ record lớn hơn đã lưu.
Không sửa test hoặc gameplay trong đợt 1. Bằng chứng: `gameover-test-baseline.txt`
và `editmode-tests.json` trong thư mục tác vụ.

Lần thử LevelPlay đầu sau nhiều lượt scene/hot reload không đạt; phiên Editor có
nhiều mock và helper đóng object đầu tiên theo type. Một lần kiểm tra đóng mock
riêng cũng không hồi sinh. Không sửa harness/SDK/callback để che lỗi. Đã lưu cả
hai kết quả (`ads-harness-first-attempt.txt`, `ads-continue-manual.txt`). Sau khi
hoàn tất import và khởi động phiên Play mới, SDK sẵn sàng, chỉ có một rewarded mock
ban đầu, toàn bộ luồng hiện có PASS (`levelplay-fresh-playmode.txt`). Đây là kết quả
mô phỏng Editor, không chứng nhận quảng cáo native hoặc mọi trường hợp hot reload.

Console cuối còn warning CS0108 cho field `ClearPresentation.camera` (field đã có
trước tác vụ) và lỗi Unity AI `NoSubscription`. Trong quá trình import còn có lỗi
dịch vụ Account/Event Bus; các lần truy vấn MCP khi singleton không khả dụng cũng
có NullReference trong code kiểm tra in-memory. Không đổi code game để xử lý các
thông báo này. Không phát hiện compiler error hoặc exception gameplay mới do formatting.

## 6. Những hạng mục dành cho đợt 2 — chưa thực hiện

1. Cô lập PlayerPrefs trong GameOver test fixture và rà soát test AdMob/Offline cũ
   theo hành vi LevelPlay hiện tại. Chọn đúng mock đang hiển thị, quản lý trạng thái
   hot reload và thời điểm player frame; chưa xóa hoặc viết lại harness.
2. Audit tên ngắn trong Editor/FX, field GameHUD có ý nghĩa lịch sử đảo chiều, và
   field camera gây CS0108. Chỉ rename sau khi kiểm tra serialization/reflection.
3. Xác minh nơi gắn ShapeController/UIManager/adapter cũ trước khi xem xét code
   nghi ngờ chồng trách nhiệm; không kết luận không dùng chỉ dựa trên tên.
4. Rà soát Tooltip `levelPlayInterstitialAdUnitId` còn nói chưa có placement trong
   khi GameOver dùng interstitial. Giữ nguyên ở đợt 1 vì đây là attribute value.
5. Nếu muốn mở rộng formatting vào 13 script dưới asset được bảo vệ, cần một phạm
   vi cho phép riêng. Đợt này giữ nguyên toàn bộ những file đó.
6. Các bước tách method/class, SOLID/OOP/DI hoặc thay kiến trúc chỉ thuộc đợt sau;
   chưa áp dụng bất kỳ bước nào trong tác vụ này.

## 7. Bằng chứng và cách kiểm tra lại

- `task-05-1/AUDIT.md`: audit trước áp dụng.
- `source-inventory.json`, `format-audit.json`: phân loại và encoding từng file.
- `changed-scripts.json`, `task-only-source.patch`: danh sách và diff so với đầu
  tác vụ, tách khỏi thay đổi có sẵn so với Git HEAD.
- `source-verification.json`, `preservation-verification.json`: guard code/asset.
- `final-diff-check.txt`, `editorconfig-check.json`, các `*-validation.json`.
- `editmode-tests.json`, `scoring-checks.txt`, `lifecycle-playmode.txt`,
  `block-interaction-playmode.txt`, `audio-playmode.txt`, `reward-request-checks.txt`,
  `levelplay-fresh-playmode.txt`, `scene-contracts.json` và ba ảnh Play Mode.

Mở `Assets/Scenes/MainMenu.unity` để thử Menu/Settings/Loading hoặc
`Assets/Scenes/GamePlay.unity` để thử gameplay. Không cần gán lại Inspector.
Editor kết thúc ở MainMenu, Edit Mode. Không tạo build và không tự commit.
Nguồn gốc byte của 93 script còn ở `Temp/Task051Baseline`; nếu cần hoàn nguyên riêng,
hãy review task-only-source.patch và loại đúng thay đổi tác vụ, không reset repo.

## 8. Danh sách file

Danh sách dưới đây được sinh từ đối chiếu SHA256 với đầu tác vụ.

### 8.1. Script đã sửa (89)

| File | Dòng trước | Dòng sau |
|---|---:|---:|
| `Assets/_Project/Editor/AdMobChecks.cs` | 40 | 88 |
| `Assets/_Project/Editor/AdMobLifecycleChecks.cs` | 67 | 126 |
| `Assets/_Project/Editor/AudioIntegrationChecks.cs` | 107 | 289 |
| `Assets/_Project/Editor/AudioIntegrationInstaller.cs` | 86 | 197 |
| `Assets/_Project/Editor/BlockBlastRegressionChecks.cs` | 170 | 225 |
| `Assets/_Project/Editor/BlockInteractionChecks.cs` | 142 | 244 |
| `Assets/_Project/Editor/BubblePopRegressionChecks.cs` | 153 | 176 |
| `Assets/_Project/Editor/ComboEnvironmentChecks.cs` | 78 | 198 |
| `Assets/_Project/Editor/DifficultyChecks.cs` | 131 | 328 |
| `Assets/_Project/Editor/DifficultyInstaller.cs` | 42 | 119 |
| `Assets/_Project/Editor/DifficultyPlayChecks.cs` | 86 | 211 |
| `Assets/_Project/Editor/DragonMascotChecks.cs` | 45 | 231 |
| `Assets/_Project/Editor/GameOverChecks.cs` | 248 | 471 |
| `Assets/_Project/Editor/GameOverInstaller.cs` | 123 | 173 |
| `Assets/_Project/Editor/GameplayUIInstaller.cs` | 73 | 421 |
| `Assets/_Project/Editor/IslandEnvironmentChecks.cs` | 114 | 259 |
| `Assets/_Project/Editor/IslandEnvironmentInstaller.cs` | 77 | 173 |
| `Assets/_Project/Editor/LevelPlayMigrationChecks.cs` | 143 | 280 |
| `Assets/_Project/Editor/LineClearChecks.cs` | 205 | 378 |
| `Assets/_Project/Editor/OfflineAdsChecks.cs` | 185 | 396 |
| `Assets/_Project/Editor/PrefabContractValidator.cs` | 176 | 382 |
| `Assets/_Project/Editor/ReferenceGameplayArt.cs` | 102 | 227 |
| `Assets/_Project/Editor/ReferenceGameplayInstaller.cs` | 106 | 274 |
| `Assets/_Project/Editor/RewardedGameplayInstaller.cs` | 24 | 95 |
| `Assets/_Project/Editor/SceneHierarchyOrganizer.cs` | 119 | 232 |
| `Assets/_Project/Editor/ScoringChecks.cs` | 34 | 125 |
| `Assets/_Project/Editor/ShapeDataEditor.cs` | 33 | 69 |
| `Assets/_Project/Editor/ShapeLibraryPlayChecks.cs` | 122 | 273 |
| `Assets/_Project/Editor/ShapeLibraryRebuild.cs` | 114 | 353 |
| `Assets/_Project/Editor/UIArtVariants.cs` | 9 | 142 |
| `Assets/_Project/Editor/UIRefactorChecks.cs` | 327 | 503 |
| `Assets/_Project/Editor/UIRegressionChecks.cs` | 87 | 117 |
| `Assets/_Project/Scripts/AdManager/AdMobRewardedProvider.cs` | 26 | 38 |
| `Assets/_Project/Scripts/AdManager/AdPrivacyButton.cs` | 18 | 24 |
| `Assets/_Project/Scripts/AdManager/AdsConfiguration.cs` | 40 | 51 |
| `Assets/_Project/Scripts/AdManager/AdsManager.cs` | 423 | 959 |
| `Assets/_Project/Scripts/AdManager/RewardedRequest.cs` | 33 | 69 |
| `Assets/_Project/Scripts/Animation/SpriteFrameAnimator.cs` | 130 | 177 |
| `Assets/_Project/Scripts/Core/Managers/AudioManager.cs` | 121 | 260 |
| `Assets/_Project/Scripts/Core/Managers/ClearedCellInfo.cs` | 25 | 40 |
| `Assets/_Project/Scripts/Core/Managers/GameEvents.cs` | 54 | 58 |
| `Assets/_Project/Scripts/Core/Managers/GameManager.cs` | 149 | 263 |
| `Assets/_Project/Scripts/Core/Pool/BubblePopEffectPool.cs` | 67 | 85 |
| `Assets/_Project/Scripts/Core/StateMachine/GameStateManager.cs` | 55 | 62 |
| `Assets/_Project/Scripts/Data/BlockSpriteSet.cs` | 45 | 82 |
| `Assets/_Project/Scripts/Data/ShapeData.cs` | 64 | 166 |
| `Assets/_Project/Scripts/Data/ShapeRuntimeData.cs` | 46 | 166 |
| `Assets/_Project/Scripts/Effects/BubblePopConfig.cs` | 62 | 83 |
| `Assets/_Project/Scripts/Effects/BubblePopEffect.cs` | 185 | 223 |
| `Assets/_Project/Scripts/Effects/BubblePopEffectPlayer.cs` | 121 | 204 |
| `Assets/_Project/Scripts/Environment/ComboEnvironment.cs` | 94 | 297 |
| `Assets/_Project/Scripts/Environment/ComboEnvironmentSettings.cs` | 20 | 71 |
| `Assets/_Project/Scripts/Environment/IslandEnvironment.cs` | 132 | 319 |
| `Assets/_Project/Scripts/Environment/IslandEnvironmentSettings.cs` | 29 | 41 |
| `Assets/_Project/Scripts/Gameplay/Difficulty/BoardOpportunity.cs` | 102 | 267 |
| `Assets/_Project/Scripts/Gameplay/Difficulty/DifficultyConfig.cs` | 71 | 129 |
| `Assets/_Project/Scripts/Gameplay/Difficulty/DifficultyState.cs` | 60 | 212 |
| `Assets/_Project/Scripts/Gameplay/Difficulty/HandSelector.cs` | 152 | 418 |
| `Assets/_Project/Scripts/Gameplay/Difficulty/HandViability.cs` | 54 | 125 |
| `Assets/_Project/Scripts/Gameplay/Grid/BoardModel.cs` | 26 | 177 |
| `Assets/_Project/Scripts/Gameplay/Grid/GridBoard.cs` | 364 | 554 |
| `Assets/_Project/Scripts/Gameplay/Grid/GridCell.cs` | 179 | 294 |
| `Assets/_Project/Scripts/Gameplay/Shape/BlockTileUI.cs` | 77 | 58 |
| `Assets/_Project/Scripts/Gameplay/Shape/DraggableShape.cs` | 321 | 478 |
| `Assets/_Project/Scripts/Gameplay/Shape/ShapeController.cs` | 62 | 61 |
| `Assets/_Project/Scripts/Gameplay/Shape/TrayManager.cs` | 200 | 289 |
| `Assets/_Project/Scripts/Mascot/DragonMascot.cs` | 103 | 291 |
| `Assets/_Project/Scripts/UI/BackgroundView.cs` | 95 | 134 |
| `Assets/_Project/Scripts/UI/BoardView.cs` | 112 | 153 |
| `Assets/_Project/Scripts/UI/ButtonAudio.cs` | 17 | 22 |
| `Assets/_Project/Scripts/UI/ButtonFeedback.cs` | 44 | 104 |
| `Assets/_Project/Scripts/UI/CellView.cs` | 84 | 115 |
| `Assets/_Project/Scripts/UI/ClearPresentation.cs` | 42 | 229 |
| `Assets/_Project/Scripts/UI/GameHUD.cs` | 43 | 109 |
| `Assets/_Project/Scripts/UI/GameOverController.cs` | 193 | 302 |
| `Assets/_Project/Scripts/UI/Haptics.cs` | 15 | 18 |
| `Assets/_Project/Scripts/UI/MockRewardedProvider.cs` | 41 | 80 |
| `Assets/_Project/Scripts/UI/PieceView.cs` | 61 | 109 |
| `Assets/_Project/Scripts/UI/PlaySceneLoader.cs` | 98 | 174 |
| `Assets/_Project/Scripts/UI/RewardedGameplay.cs` | 105 | 156 |
| `Assets/_Project/Scripts/UI/RewardedProvider.cs` | 19 | 38 |
| `Assets/_Project/Scripts/UI/SafeArea.cs` | 11 | 54 |
| `Assets/_Project/Scripts/UI/SettingsPanel.cs` | 189 | 309 |
| `Assets/_Project/Scripts/UI/TrayController.cs` | 49 | 61 |
| `Assets/_Project/Scripts/UI/UIManager.cs` | 84 | 112 |
| `Assets/_Project/Scripts/UI/UITheme.cs` | 71 | 91 |
| `Assets/_Project/Scripts/UI/UITween.cs` | 16 | 46 |
| `Assets/_Project/Tests/Editor/GameOverTests.cs` | 8 | 22 |
| `Assets/_Project/Tests/Editor/GameplayUITests.cs` | 31 | 38 |

### 8.2. ALREADY_CLEAN — giữ nguyên (4)

- `Assets/_Project/Editor/RewardedReplayChecks.cs`
- `Assets/_Project/Editor/SettingsNavigationChecks.cs`
- `Assets/_Project/Tests/Editor/BlockBlastRegressionTests.cs`
- `Assets/_Project/Tests/Editor/BubblePopTests.cs`

### 8.3. EXCLUDED — chỉ đọc (26)

- `Assets/_Project/_Assets/SkyIslandGameplay/Editor/GameplayArtInstaller.cs` — Protected asset folder (read-only)
- `Assets/_Project/_Assets/SkyIslandGameplay/Editor/GameplayEditModeChecks.cs` — Protected asset folder (read-only)
- `Assets/_Project/_Assets/SkyIslandGameplay/Editor/GameplayLayoutAuthoring.cs` — Protected asset folder (read-only)
- `Assets/_Project/_Assets/SkyIslandGameplay/Editor/GameplayReferenceChecks.cs` — Protected asset folder (read-only)
- `Assets/_Project/_Assets/SkyIslandGameplay/Editor/GameplayReferenceLayout.cs` — Protected asset folder (read-only)
- `Assets/_Project/_Assets/SkyIslandGameplay/Editor/TrayFeedbackChecks.cs` — Protected asset folder (read-only)
- `Assets/_Project/_Assets/SkyIslandMainMenu/Editor/DragonSheetInstaller.cs` — Protected asset folder (read-only)
- `Assets/_Project/_Assets/SkyIslandMainMenu/Editor/MenuChecks.cs` — Protected asset folder (read-only)
- `Assets/_Project/_Assets/SkyIslandMainMenu/Editor/MenuInstaller.cs` — Protected asset folder (read-only)
- `Assets/_Project/_Assets/SkyIslandMainMenu/Scripts/MenuDesignScale.cs` — Protected asset folder (read-only)
- `Assets/_Project/_Assets/SkyIslandMainMenu/Scripts/MenuDragonAnimation.cs` — Protected asset folder (read-only)
- `Assets/_Project/_Assets/SkyIslandMainMenu/Scripts/MenuPresentation.cs` — Protected asset folder (read-only)
- `Assets/_Project/_Assets/SkyIslandMainMenu/Scripts/MenuSettings.cs` — Protected asset folder (read-only)
- `Assets/GoogleMobileAds/Editor/AndroidBuildPreProcessor.cs` — Third-party/tutorial source outside project-owned _Project
- `Assets/GoogleMobileAds/Editor/BuildPreProcessor.cs` — Third-party/tutorial source outside project-owned _Project
- `Assets/GoogleMobileAds/Editor/EditorLocalization.cs` — Third-party/tutorial source outside project-owned _Project
- `Assets/GoogleMobileAds/Editor/EditorLocalizationData.cs` — Third-party/tutorial source outside project-owned _Project
- `Assets/GoogleMobileAds/Editor/EditorPathUtils.cs` — Third-party/tutorial source outside project-owned _Project
- `Assets/GoogleMobileAds/Editor/GoogleMobileAdsSettings.cs` — Third-party/tutorial source outside project-owned _Project
- `Assets/GoogleMobileAds/Editor/GoogleMobileAdsSettingsEditor.cs` — Third-party/tutorial source outside project-owned _Project
- `Assets/GoogleMobileAds/Editor/GradleProcessor.cs` — Third-party/tutorial source outside project-owned _Project
- `Assets/GoogleMobileAds/Editor/ManifestProcessor.cs` — Third-party/tutorial source outside project-owned _Project
- `Assets/GoogleMobileAds/Editor/PListProcessor.cs` — Third-party/tutorial source outside project-owned _Project
- `Assets/GoogleMobileAds/Editor/Utils.cs` — Third-party/tutorial source outside project-owned _Project
- `Assets/TutorialInfo/Scripts/Editor/ReadmeEditor.cs` — Third-party/tutorial source outside project-owned _Project
- `Assets/TutorialInfo/Scripts/Readme.cs` — Third-party/tutorial source outside project-owned _Project

### 8.4. Tài liệu/cấu hình mới

- `.editorconfig` (phạm vi project-owned Scripts/Editor/Tests).
- `docs/refactor/CODING_STANDARDS.md`.
- `docs/refactor/TASK_05_1_REPORT.md`.
- `docs/refactor/task-05-1/`: audit, diff, kết quả test, kiểm chứng và ảnh.
- Công cụ/backup tạm ở `Temp/Task051Formatter`, `Temp/Task051Baseline`,
  `Temp/Task051Formatted`, `Temp/Task051Final`; không được đưa vào Assets/game.
