# Tổ chức Hierarchy MainMenu và GamePlay

## Phạm vi

Scene thực tế: `Assets/Scenes/MainMenu.unity`, `Assets/Scenes/GamePlay.unity`. Giữ các sửa đổi đã có trước tác vụ; trạng thái Git ban đầu lưu tại `git-status-before.txt`. Không reset/stash/clean. Bản sao hai Scene trước tác vụ nằm tại `Temp/HierarchyRefactor/`. Đây là refactor root có kiểm chứng, không dựng lại UI hoặc chuyển mọi thành phần theo một mẫu mới.

## Đã thay đổi

Mỗi Scene thêm đúng hai GameObject rỗng, Transform identity:

```text
MainMenu
  SceneLighting
    Main Camera
    Directional Light
  Environment
    Background
    MainMenuEnvironment [giữ inactive và prefab connection]
  Canvas [toàn bộ nhánh UI giữ nguyên]
  EventSystem
  AdsManager
  AudioManager [prefab connection giữ nguyên]

GamePlay
  SceneLighting
    Main Camera
    Directional Light
    Global Volume
  EventSystem
  GameStateManager [đổi tên từ _Managers; vẫn root]
  Environment
    Background
    BackgroundDimWorld
    BackgroundSoftLayer
    GamePlayEnvironment [prefab connection giữ nguyên]
    ComboEnvironment
    GameplayExtendedSky
  GameplayScreen [toàn bộ nhánh giữ nguyên]
    Canvas
      BackgroundDim
      SafeArea
        HUD
        SkyGameplayComposition/DesignCoordinates/...
        ...
      GameOverPopup
    GridBoard
      BoardParent
      BoardPanelView
      StoneFrameView
      AuthoredCells [64 cell và các prefab instance]
    ClearPresentation
    BubblePopEffects
    GameplayManagers
  AudioManager [prefab connection giữ nguyên]
```

Camera/Light/Volume giữ nguyên layer, culling, sorting, cấu hình và Transform. Các root chuyển parent giữ chính xác local position/rotation/scale, world transform và active state. Thứ tự các môi trường trong nhóm giữ theo thứ tự ban đầu.

## Những nhánh cố ý không di chuyển

- AudioManager, AdsManager, GameStateManager gọi DontDestroyOnLoad: giữ ở root để không phá persistence.
- Canvas, MenuSafeArea/SafeArea, DesignCoordinates và nhánh UI giữ tên, parent, con và sibling order. CanvasScaler, render mode, anchor, pivot không đổi. Popup vẫn thuộc parent cũ để SetAsLastSibling, backdrop và input modal hoạt động như trước.
- Board/Cell/Tray, slot_*, parentCanvas và các object kéo thả giữ parent. DraggableShape phụ thuộc GetComponentInParent<Canvas>, originalParent và sibling index.
- Nhân vật, logo, VFX UI và nhánh rồng giữ đường dẫn. Hai Animator của MainMenu có đường dẫn không đổi; không sửa AnimationClip, AnimatorController. Không phát hiện PlayableDirector trong bản kiểm kê component hai Scene.
- Các nhánh generic Image/Panel, SFXSource/MusicSource được ghi nhận nhưng không xóa hoặc dựng lại: chỉ riêng tên/việc không có component chưa đủ để khẳng định dư thừa.
- Không unpack prefab, không thay đổi Prefab Asset, không thêm Canvas/Manager, không sửa hệ thống LevelPlay.
- Code runtime tạo pool mây/lá, ComboSparks, ClearGlow, Ghost, PlacementGlow, piece và reparent khi kéo thả đã được rà soát; không đưa object runtime thành đối tượng tĩnh.
- Một số công cụ Editor cũ có đường dẫn tuyệt đối theo Hierarchy; giữ nguyên Canvas và GameplayScreen cùng các nhánh bên trong. GameObject.Find theo tên Background vẫn tìm được sau khi gom nhóm. `_Managers` không có lookup theo tên trong code đã quét.

## Kiểm chứng dữ liệu

- 95 GameObject cũ trong MainMenu, 322 trong GamePlay được đối chiếu qua GlobalObjectId: không mất object.
- Snapshot so active, local/world transform, UI world corners, serialized component data (bao gồm Sprite, UnityEvent và SerializedField), thứ tự con và liên kết prefab. Chỉ chấp nhận thay đổi parent root đã chọn và tên _Managers.
- Kiểm tra YAML Scene sau lưu so với bản sao trước tác vụ: mọi block serialized cũ giữ nguyên ngoài m_Father/m_TransformParent, tên GameStateManager và danh sách SceneRoots. Các block mới là group và stripped Transform cần thiết để lưu parent prefab root. `serialized-scene-verification.json` không có unexpected changes.
- Unity làm tròn một anchoredPosition từ 126 thành 126.000015 khi lưu GamePlay. Đã trả đúng giá trị serialized 126 từ baseline và kiểm tra diff lại; không thay đổi thiết kế UI. Lần thử đầu cũng phát hiện float reparent thay đổi nhỏ, đã hoàn nguyên bản thử và sửa công cụ trước lần triển khai đạt.
- Hai đường dẫn Animator MainMenu giữ nguyên; không có Animator ở GamePlay trong kiểm kê. Animation bindings/asset không bị sửa và không di chuyển object nằm dưới Animator.
- Không có sửa C# runtime. Công cụ mới `Assets/_Project/Editor/SceneHierarchyOrganizer.cs` chỉ chạy qua menu rõ ràng; không ExecuteAlways/OnValidate. Công cụ từ chối khi Scene dirty, Play Mode hoặc đã tồn tại nhóm.

## Kiểm thử thực tế

- Unity biên dịch công cụ thành công. Console cuối có lỗi Unity AI NoSubscription đã có trước; không có lỗi gameplay mới trong các kiểm tra này.
- Play Mode mô phỏng SDK LevelPlay: MainMenu banner, chuyển Gameplay ẩn banner, Continue đóng-trước-thưởng hồi sinh, Replay interstitial đóng rồi reset, về MainMenu hiện banner: PASS. `ads-play-flow.txt`. Đây không phải test network Android.
- Play Mode: Settings MainMenu mở/đóng; Play đi qua Loading (đã quan sát panel active và progress trong 0..1), vào GamePlay; 64 cell, 3 piece; Settings Gameplay mở/đóng: PASS. `play-smoke.txt`.
- Unity Test Framework EditMode job `d6f29c3affb642e098439a14103d44fb`: 5/5 PASS, gồm placement/preview/clear/score, ba kiểm tra sprite/pool/clear snapshot và ghost khi thiếu sprite. Không chạy lại test GameOver giả định record thấp đã xác minh ở tác vụ trước.
- git diff --check: PASS. MainMenu được mở lại, không dirty; Play Mode đã dừng.

Chưa kiểm thử toàn bộ thao tác kéo chuột bằng tay, từng độ phân giải, so ảnh pixel trước/sau hoặc build Android trong tác vụ này. Các invariants serialized và UI corners đã được kiểm tra; không tuyên bố đã kiểm thử hình ảnh pixel-identical hoặc quảng cáo thật.

## File bàn giao và hoàn nguyên

- Hai Scene nêu trên: thay đổi tổ chức root.
- SceneHierarchyOrganizer.cs + .meta: công cụ Editor và kiểm chứng.
- Thư mục báo cáo này: Hierarchy đầy đủ trước/sau, snapshot dữ liệu, diff riêng tác vụ và kết quả test.

Để xem: mở MainMenu hoặc GamePlay, mở rộng SceneLighting/Environment và các nhánh Canvas/GameplayScreen đang có. Không cần kéo lại reference Inspector.

Nếu cần hoàn nguyên riêng: dùng `MainMenu-task.diff`/`GamePlay-task.diff` để đối chiếu và hoàn nguyên các thay đổi root; bản sao chính xác trước tác vụ nằm trong Temp/HierarchyRefactor. Chỉ phục hồi cả bản sao nếu chắc chắn chưa chỉnh Scene thêm sau tác vụ. Không reset toàn repository vì có nhiều thay đổi chưa commit từ trước.
