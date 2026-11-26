# SPRITE CLEANUP RESULT — 14/11/2026

## Kết quả
- 747 Sprite trước và sau. Di chuyển 6 file chứa 127 Sprite bằng AssetDatabase.MoveAsset, theo hai nhóm 3 file.
- Xóa: **0 file / 0 Sprite / 0 byte**. Các ứng viên không có reference vẫn chưa chứng minh được không cần làm art nguồn; giữ nguyên theo quy tắc task.
- Không sửa gameplay, UI/Hierarchy, importer, script hay quảng cáo. Không commit/reset/stash.
- Git sạch lúc bắt đầu; scene GamePlay dirty trong Editor từ trước. Không lưu hoặc ghi đè các thay đổi chưa lưu đó; sau Play Mode vẫn dirty như ban đầu.

## Đường dẫn đã di chuyển

| Cũ | Mới | Sprite |
|---|---|---:|
| `Assets/_Project/_Assets/_Menu/Menu.png` | `Assets/_Project/_Assets/SkyIsland/_Menu/Menu.png` | 26 |
| `Assets/_Project/_Assets/cell.png` | `Assets/_Project/_Assets/SkyIsland/cell.png` | 1 |
| `Assets/_Project/_Assets/sprite/blockblast_assets/board_frame.png` | `Assets/_Project/_Assets/SkyIsland/sprite/blockblast_assets/board_frame.png` | 1 |
| `Assets/_Project/_Assets/sprite/setting.png` | `Assets/_Project/_Assets/SkyIsland/sprite/setting.png` | 1 |
| `Assets/_Project/_Assets/sprite/sky_block_sheet_transparent.png` | `Assets/_Project/_Assets/SkyIsland/sprite/sky_block_sheet_transparent.png` | 84 |
| `Assets/_Project/Animations/waterfall_sheet_transparent.png` | `Assets/_Project/_Assets/SkyIsland/Animations/waterfall_sheet_transparent.png` | 14 |

## Tài nguyên giữ nguyên / chưa xác minh

Các đường dẫn có token/filename/prefix trong code được giữ bảo thủ, ngay cả khi có thể là generator cũ. Các thư mục atlas packable giữ nguyên để không thay đổi phạm vi đóng gói. Không dedupe hoặc remap vì ngoài phạm vi thay đổi an toàn đã xác minh.

- `Assets/_Project/_Assets/_Menu/background.jpeg`: code/token Assets/_Project/Editor/IslandEnvironmentChecks.cs; code/token Assets/_Project/Editor/IslandEnvironmentInstaller.cs; code/token Assets/_Project/Editor/ReferenceGameplayInstaller.cs; code/token Assets/_Project/_Assets/SkyIslandGameplay/Editor/GameplayLayoutAuthoring.cs
- `Assets/_Project/_Assets/_Menu/Menu chính Sky Block Puzzle bay bổng.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/Background.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa; code/token Assets/_Project/Editor/GameplayUIInstaller.cs; code/token Assets/_Project/Editor/IslandEnvironmentInstaller.cs; code/token Assets/_Project/Editor/ReferenceGameplayInstaller.cs; code/token Assets/_Project/Editor/UIArtVariants.cs; code/token Assets/_Project/Scripts/UI/SettingsPanel.cs; code/token Assets/_Project/_Assets/SkyIslandGameplay/Editor/GameplayArtInstaller.cs; code/token Assets/_Project/_Assets/SkyIslandGameplay/Editor/GameplayEditModeChecks.cs; code/token Assets/_Project/_Assets/SkyIslandGameplay/Editor/GameplayReferenceLayout.cs; code/token Assets/_Project/_Assets/SkyIslandMainMenu/Editor/MenuInstaller.cs
- `Assets/_Project/_Assets/BackgroundSoft.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa; code/token Assets/_Project/Editor/UIArtVariants.cs
- `Assets/_Project/_Assets/Black.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/Black_Disabled.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/Black_Highlighted.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/Black_Normal.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/BlockBlast_Art_SpriteSheet.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/Blue.png`: code/token Assets/_Project/Editor/ReferenceGameplayArt.cs; code/token Assets/_Project/Editor/ReferenceGameplayInstaller.cs
- `Assets/_Project/_Assets/Blue_Disabled.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/Blue_Highlighted.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/Blue_Normal.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/Button_Settings_Blue.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/cell_empty.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/cell_invalid.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/CrownIcon.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/Cyan.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa; code/token Assets/_Project/Editor/ReferenceGameplayArt.cs; code/token Assets/_Project/Editor/ReferenceGameplayInstaller.cs
- `Assets/_Project/_Assets/Cyan_Disabled.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/Cyan_Highlighted.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/Cyan_Normal.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/GemCrest.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/Green.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa; code/token Assets/_Project/Editor/ReferenceGameplayArt.cs; code/token Assets/_Project/Editor/ReferenceGameplayInstaller.cs
- `Assets/_Project/_Assets/Green_Disabled.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/Green_Highlighted.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/Green_Normal.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/HUD_Banner.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/Orange.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa; code/token Assets/_Project/Editor/ReferenceGameplayArt.cs; code/token Assets/_Project/Editor/ReferenceGameplayInstaller.cs
- `Assets/_Project/_Assets/Orange_Disabled.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/Orange_Highlighted.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/Orange_Normal.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/Pink.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa; code/token Assets/_Project/Editor/ReferenceGameplayArt.cs; code/token Assets/_Project/Editor/ReferenceGameplayInstaller.cs
- `Assets/_Project/_Assets/Pink_Disabled.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/Pink_Highlighted.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/Pink_Normal.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/Prop_Daisy.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/Prop_Lantern.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/Purple.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa; code/token Assets/_Project/Editor/ReferenceGameplayArt.cs; code/token Assets/_Project/Editor/ReferenceGameplayInstaller.cs
- `Assets/_Project/_Assets/Purple_Disabled.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/Purple_Highlighted.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/Purple_Normal.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/Red.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa; code/token Assets/_Project/Editor/ReferenceGameplayArt.cs; code/token Assets/_Project/Editor/ReferenceGameplayInstaller.cs
- `Assets/_Project/_Assets/Red_Disabled.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/Red_Highlighted.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/Red_Normal.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/ScorePlate.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa; code/token Assets/_Project/_Assets/SkyIslandGameplay/Editor/GameplayArtInstaller.cs; code/token Assets/_Project/_Assets/SkyIslandGameplay/Editor/GameplayEditModeChecks.cs; code/token Assets/_Project/_Assets/SkyIslandGameplay/Editor/GameplayReferenceLayout.cs
- `Assets/_Project/_Assets/SettingsIcon.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/sprite/blockblast_assets/background_sky_fantasy.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/sprite/blockblast_assets/board_base.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/sprite/blockblast_assets/fantasy_lamp_left.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/sprite/blockblast_assets/fantasy_lamp_right.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/sprite/blockblast_assets/piece_slot_empty.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/sprite/blockblast_assets/piece_tray_background.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/sprite/spriteBlocks/board-removebg-preview.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/sprite/spriteBlocks/gpt-image-2-724bd9f2a28d0819f15fdd865a7a05c7 1.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/SquareParticle.png`: code/token Assets/_Project/Editor/GameplayUIInstaller.cs
- `Assets/_Project/_Assets/StoneFrame.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa; code/token Assets/_Project/Editor/GameplayUIInstaller.cs
- `Assets/_Project/_Assets/TrayFrame.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/TraySlot.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa; code/token Assets/_Project/Editor/GameplayUIInstaller.cs
- `Assets/_Project/_Assets/TrophyIcon.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/BackgroundSoft.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa; code/token Assets/_Project/Editor/UIArtVariants.cs
- `Assets/_Project/_Assets/UI/AntigravityGen/Block0Disabled.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/Block0Highlighted.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/Block0Normal.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/Block1Disabled.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/Block1Highlighted.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/Block1Normal.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/Block2Disabled.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/Block2Highlighted.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/Block2Normal.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/Block3Disabled.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/Block3Highlighted.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/Block3Normal.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/Block4Disabled.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/Block4Highlighted.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/Block4Normal.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/Block5Disabled.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/Block5Highlighted.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/Block5Normal.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/Block6Disabled.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/Block6Highlighted.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/Block6Normal.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/Block7Disabled.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/Block7Highlighted.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/Block7Normal.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/BlockBlast_Art_SpriteSheet.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/BlockWhite.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa; code/token Assets/_Project/Editor/GameplayUIInstaller.cs; code/token Assets/_Project/Editor/ReferenceGameplayArt.cs; code/token Assets/_Project/Editor/ReferenceGameplayInstaller.cs
- `Assets/_Project/_Assets/UI/AntigravityGen/CellBeveled.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa; code/token Assets/_Project/Editor/GameplayUIInstaller.cs
- `Assets/_Project/_Assets/UI/AntigravityGen/CrownIcon.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/Panel.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa; code/token Assets/_Project/Editor/GameOverInstaller.cs; code/token Assets/_Project/Editor/GameplayUIInstaller.cs
- `Assets/_Project/_Assets/UI/AntigravityGen/SettingsIcon.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/SquareParticle.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa; code/token Assets/_Project/Editor/GameplayUIInstaller.cs
- `Assets/_Project/_Assets/UI/AntigravityGen/StoneFrame.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa; code/token Assets/_Project/Editor/GameplayUIInstaller.cs
- `Assets/_Project/_Assets/UI/AntigravityGen/TraySlot.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa; code/token Assets/_Project/Editor/GameplayUIInstaller.cs
- `Assets/_Project/_Assets/UI/AntigravityGen/TrophyIcon.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/UI_game_nen_trong_suot_27_Disabled.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/UI_game_nen_trong_suot_27_Highlighted.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/UI_game_nen_trong_suot_27_Normal.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/UI_game_nen_trong_suot_28_Disabled.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/UI_game_nen_trong_suot_28_Highlighted.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/UI_game_nen_trong_suot_28_Normal.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/UI_game_nen_trong_suot_29_Disabled.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/UI_game_nen_trong_suot_29_Highlighted.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/UI_game_nen_trong_suot_29_Normal.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/UI_game_nen_trong_suot_30_Disabled.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/UI_game_nen_trong_suot_30_Highlighted.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/UI_game_nen_trong_suot_30_Normal.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/UI_game_nen_trong_suot_31_Disabled.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/UI_game_nen_trong_suot_31_Highlighted.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/UI_game_nen_trong_suot_31_Normal.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/UI_game_nen_trong_suot_32_Disabled.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/UI_game_nen_trong_suot_32_Highlighted.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/AntigravityGen/UI_game_nen_trong_suot_32_Normal.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/BackgroundSoft.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; code/token Assets/_Project/Editor/UIArtVariants.cs
- `Assets/_Project/_Assets/UI/Generated/Block0Disabled.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/Block0Highlighted.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/Block0Normal.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/Block1Disabled.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/Block1Highlighted.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/Block1Normal.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/Block2Disabled.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/Block2Highlighted.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/Block2Normal.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/Block3Disabled.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/Block3Highlighted.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/Block3Normal.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/Block4Disabled.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/Block4Highlighted.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/Block4Normal.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/Block5Disabled.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/Block5Highlighted.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/Block5Normal.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/Block6Disabled.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/Block6Highlighted.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/Block6Normal.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/Block7Disabled.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/Block7Highlighted.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/Block7Normal.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/BlockBlast_Art_SpriteSheet.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/BlockWhite.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; code/token Assets/_Project/Editor/GameplayUIInstaller.cs; code/token Assets/_Project/Editor/ReferenceGameplayArt.cs; code/token Assets/_Project/Editor/ReferenceGameplayInstaller.cs
- `Assets/_Project/_Assets/UI/Generated/CellBeveled.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; code/token Assets/_Project/Editor/GameplayUIInstaller.cs
- `Assets/_Project/_Assets/UI/Generated/SettingsIcon.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas
- `Assets/_Project/_Assets/UI/Generated/StoneFrame.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; code/token Assets/_Project/Editor/GameplayUIInstaller.cs
- `Assets/_Project/_Assets/UI/Generated/TrophyIcon.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/UI_game_nen_trong_suot_27_Disabled.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/UI_game_nen_trong_suot_27_Highlighted.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/UI_game_nen_trong_suot_27_Normal.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/UI_game_nen_trong_suot_28_Disabled.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/UI_game_nen_trong_suot_28_Highlighted.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/UI_game_nen_trong_suot_28_Normal.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/UI_game_nen_trong_suot_29_Disabled.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/UI_game_nen_trong_suot_29_Highlighted.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/UI_game_nen_trong_suot_29_Normal.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/UI_game_nen_trong_suot_30_Disabled.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/UI_game_nen_trong_suot_30_Highlighted.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/UI_game_nen_trong_suot_30_Normal.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/UI_game_nen_trong_suot_31_Disabled.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/UI_game_nen_trong_suot_31_Highlighted.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/UI_game_nen_trong_suot_31_Normal.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/UI_game_nen_trong_suot_32_Disabled.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/UI_game_nen_trong_suot_32_Highlighted.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/Generated/UI_game_nen_trong_suot_32_Normal.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/ReferenceArt/BackgroundCliffs.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; code/token Assets/_Project/Editor/ReferenceGameplayArt.cs; code/token Assets/_Project/Editor/ReferenceGameplayInstaller.cs
- `Assets/_Project/_Assets/UI/ReferenceArt/BlockBlue.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; code/token Assets/_Project/_Assets/SkyIslandGameplay/Editor/GameplayArtInstaller.cs
- `Assets/_Project/_Assets/UI/ReferenceArt/BlockBlueDisabled.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas
- `Assets/_Project/_Assets/UI/ReferenceArt/BlockBlueHighlighted.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas
- `Assets/_Project/_Assets/UI/ReferenceArt/BlockCyan.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; code/token Assets/_Project/Editor/ReferenceGameplayArt.cs
- `Assets/_Project/_Assets/UI/ReferenceArt/BlockCyanDisabled.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas
- `Assets/_Project/_Assets/UI/ReferenceArt/BlockCyanHighlighted.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas
- `Assets/_Project/_Assets/UI/ReferenceArt/BlockGreen.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; code/token Assets/_Project/_Assets/SkyIslandGameplay/Editor/GameplayArtInstaller.cs
- `Assets/_Project/_Assets/UI/ReferenceArt/BlockGreenDisabled.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas
- `Assets/_Project/_Assets/UI/ReferenceArt/BlockGreenHighlighted.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas
- `Assets/_Project/_Assets/UI/ReferenceArt/BlockOrange.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas
- `Assets/_Project/_Assets/UI/ReferenceArt/BlockOrangeDisabled.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas
- `Assets/_Project/_Assets/UI/ReferenceArt/BlockOrangeHighlighted.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas
- `Assets/_Project/_Assets/UI/ReferenceArt/BlockPink.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; code/token Assets/_Project/Editor/ReferenceGameplayArt.cs
- `Assets/_Project/_Assets/UI/ReferenceArt/BlockPinkDisabled.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas
- `Assets/_Project/_Assets/UI/ReferenceArt/BlockPinkHighlighted.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas
- `Assets/_Project/_Assets/UI/ReferenceArt/BlockPurple.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; code/token Assets/_Project/Editor/ReferenceGameplayArt.cs; code/token Assets/_Project/_Assets/SkyIslandGameplay/Editor/GameplayArtInstaller.cs
- `Assets/_Project/_Assets/UI/ReferenceArt/BlockPurpleDisabled.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas
- `Assets/_Project/_Assets/UI/ReferenceArt/BlockPurpleHighlighted.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas
- `Assets/_Project/_Assets/UI/ReferenceArt/BlockRed.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas
- `Assets/_Project/_Assets/UI/ReferenceArt/BlockRedDisabled.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas
- `Assets/_Project/_Assets/UI/ReferenceArt/BlockRedHighlighted.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas
- `Assets/_Project/_Assets/UI/ReferenceArt/BlockWhiteDisabled.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/ReferenceArt/BlockWhiteHighlighted.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/UI/ReferenceArt/BlockYellow.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas
- `Assets/_Project/_Assets/UI/ReferenceArt/BlockYellowDisabled.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas
- `Assets/_Project/_Assets/UI/ReferenceArt/BlockYellowHighlighted.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas
- `Assets/_Project/_Assets/UI/ReferenceArt/BoardCrest.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; code/token Assets/_Project/Editor/ReferenceGameplayArt.cs
- `Assets/_Project/_Assets/UI/ReferenceArt/BoardStone.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; code/token Assets/_Project/Editor/ReferenceGameplayArt.cs
- `Assets/_Project/_Assets/UI/ReferenceArt/CellBlue.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; chưa thấy dependency; chưa chứng minh art nguồn dư thừa; code/token Assets/_Project/Editor/ReferenceGameplayArt.cs; code/token Assets/_Project/Editor/ReferenceGameplayInstaller.cs
- `Assets/_Project/_Assets/UI/ReferenceArt/Crown.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; code/token Assets/_Project/Editor/ReferenceGameplayArt.cs; code/token Assets/_Project/Editor/ReferenceGameplayInstaller.cs
- `Assets/_Project/_Assets/UI/ReferenceArt/HUDWood.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; code/token Assets/_Project/Editor/ReferenceGameplayArt.cs; code/token Assets/_Project/Editor/ReferenceGameplayInstaller.cs
- `Assets/_Project/_Assets/UI/ReferenceArt/SettingsButton.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; code/token Assets/_Project/Editor/ReferenceGameplayArt.cs; code/token Assets/_Project/Editor/ReferenceGameplayInstaller.cs; code/token Assets/_Project/_Assets/SkyIslandMainMenu/Editor/MenuInstaller.cs
- `Assets/_Project/_Assets/UI/ReferenceArt/TrayWood.png`: atlas folder packable Assets/_Project/_Assets/UI/Gameplay.spriteatlas; code/token Assets/_Project/Editor/ReferenceGameplayArt.cs; code/token Assets/_Project/Editor/ReferenceGameplayInstaller.cs
- `Assets/_Project/_Assets/UI_game_nen_trong_suot.png`: code/token Assets/_Project/Editor/GameplayUIInstaller.cs
- `Assets/_Project/_Assets/White.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa; code/token Assets/_Project/Editor/ReferenceGameplayArt.cs
- `Assets/_Project/_Assets/White_Disabled.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/White_Highlighted.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/White_Normal.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/Yellow.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa; code/token Assets/_Project/Editor/ReferenceGameplayArt.cs; code/token Assets/_Project/Editor/ReferenceGameplayInstaller.cs
- `Assets/_Project/_Assets/Yellow_Disabled.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/Yellow_Highlighted.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/_Assets/Yellow_Normal.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/Animations/dragon_fly_spritesheet.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/Animations/thac_nuoc_transparent.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/Animations/waterfall_spritesheet.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/_Project/Environment/Art/CloudLeafAtlas.png`: code/token Assets/_Project/_Assets/SkyIslandMainMenu/Editor/MenuInstaller.cs
- `Assets/_Project/Materials/Textures/BlueBlock1.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa
- `Assets/GoogleMobileAds/Editor/Resources/PlaceholderAds/AdImages/300x250.png`: ngoài tài nguyên riêng _Project; runtime special folder
- `Assets/GoogleMobileAds/Editor/Resources/PlaceholderAds/AdImages/320x50.png`: ngoài tài nguyên riêng _Project; runtime special folder
- `Assets/GoogleMobileAds/Editor/Resources/PlaceholderAds/AdImages/320x100.png`: ngoài tài nguyên riêng _Project; runtime special folder
- `Assets/GoogleMobileAds/Editor/Resources/PlaceholderAds/AdImages/320x480.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa; ngoài tài nguyên riêng _Project; runtime special folder
- `Assets/GoogleMobileAds/Editor/Resources/PlaceholderAds/AdImages/468x60.png`: ngoài tài nguyên riêng _Project; runtime special folder
- `Assets/GoogleMobileAds/Editor/Resources/PlaceholderAds/AdImages/480x320.png`: chưa thấy dependency; chưa chứng minh art nguồn dư thừa; ngoài tài nguyên riêng _Project; runtime special folder
- `Assets/GoogleMobileAds/Editor/Resources/PlaceholderAds/AdImages/728x90.png`: ngoài tài nguyên riêng _Project; runtime special folder
- `Assets/GoogleMobileAds/Editor/Resources/PlaceholderAds/AdImages/768x1024.png`: ngoài tài nguyên riêng _Project; runtime special folder
- `Assets/GoogleMobileAds/Editor/Resources/PlaceholderAds/AdImages/1024x768.png`: ngoài tài nguyên riêng _Project; runtime special folder
- `Assets/GoogleMobileAds/Editor/Resources/PlaceholderAds/AdImages/AdInspectorHome.png`: ngoài tài nguyên riêng _Project; runtime special folder
- `Assets/GoogleMobileAds/Editor/Resources/Ump/ConsentForm.png`: ngoài tài nguyên riêng _Project; runtime special folder
- `Assets/_Project/_Assets/sprite/Bộ giao diện game xếp khối .png`: filename in source Assets/_Project/Editor/ReferenceGameplayArt.cs

## Bảo vệ 5 thư mục
Đã đối chiếu SHA-256 291 file, bao gồm meta và metadata thư mục gốc, trong SkyIslandSetting/MainMenu/Loading/Gameplay/Gameover: tất cả không đổi sau di chuyển và test. Nội dung và toàn bộ meta của 6 file di chuyển không đổi byte; GUID giữ nguyên.

## Kiểm thử thực tế
- Nhóm 1: 4 dependency từ asset sử dụng được resolve sang đường dẫn mới.
- Sau nhóm 2: tổng 7 dependency được resolve; 127 Sprite vẫn load được qua LoadAllAssetsAtPath.
- Unity hoàn tất import/compile, không đổi script.
- Play Mode: Gameplay có 64 cell; Settings mở thành công; GameOver popup hiện thành công.
- MainMenu: gọi listener Settings/Close; PlaySceneLoader chạy loading và quay về GamePlay với 64 cell.
- Trở lại Edit Mode, giữ nguyên scene dirty trước đó; khôi phục runInBackground và bỏ network override test. Không thay đổi high score bằng test scoring.
- Console: lỗi Unity AI NoSubscription đã có trước; cảnh báo Animator.GotoState đã ghi nhận trong audit trước. Không phát hiện lỗi missing asset/compile mới trong smoke test. Chưa kiểm tra bằng mắt toàn bộ frame animation hoặc screenshot mọi độ phân giải; không tuyên bố toàn bộ gameplay đã regression đầy đủ.
- Android module được Unity báo hỗ trợ; active target Android. **Chưa build APK** vì scene có chỉnh sửa chưa lưu trước nhiệm vụ: không tự lưu/ghi đè để build trạng thái ngoài ý muốn. Cần người dùng lưu phiên bản scene muốn build rồi thực hiện Android build/device test riêng.

## Còn lại
Phần di chuyển an toàn hoàn tất; các tài nguyên bị giữ do path/atlas hoặc chưa rõ art nguồn nằm ở danh sách trên. Không có tài nguyên đạt đủ bằng chứng để xóa trong đợt này. Muốn chuyển tiếp cần task sửa path/generator hoặc quyết định lưu trữ art nguồn, không tự thực hiện ngoài phạm vi.


## Đợt xóa được yêu cầu bổ sung

Đã xóa 10 file PNG *_Normal và meta tương ứng, theo 2 nhóm 5 bằng Unity manage_asset(delete). Tổng byte ảnh loại bỏ: 368604 (~360 KiB), không phải dung lượng APK tiết kiệm. Mỗi ảnh trùng SHA-256 với bản gốc giữ lại; GetDependencies trên toàn asset không có inbound; không GUID/tên file trong code/serialized data; không thuộc Resources/StreamingAssets, atlas folder hay 5 thư mục bảo vệ. Giữ nguyên bản nguồn tương đương; không remap reference/importer.

- Xóa `Assets/_Project/_Assets/Black_Normal.png`; giữ `Assets/_Project/_Assets/Black.png`.
- Xóa `Assets/_Project/_Assets/Blue_Normal.png`; giữ `Assets/_Project/_Assets/Blue.png`.
- Xóa `Assets/_Project/_Assets/Cyan_Normal.png`; giữ `Assets/_Project/_Assets/Cyan.png`.
- Xóa `Assets/_Project/_Assets/Green_Normal.png`; giữ `Assets/_Project/_Assets/Green.png`.
- Xóa `Assets/_Project/_Assets/Orange_Normal.png`; giữ `Assets/_Project/_Assets/Orange.png`.
- Xóa `Assets/_Project/_Assets/Pink_Normal.png`; giữ `Assets/_Project/_Assets/Pink.png`.
- Xóa `Assets/_Project/_Assets/Purple_Normal.png`; giữ `Assets/_Project/_Assets/Purple.png`.
- Xóa `Assets/_Project/_Assets/Red_Normal.png`; giữ `Assets/_Project/_Assets/Red.png`.
- Xóa `Assets/_Project/_Assets/White_Normal.png`; giữ `Assets/_Project/_Assets/White.png`.
- Xóa `Assets/_Project/_Assets/Yellow_Normal.png`; giữ `Assets/_Project/_Assets/Yellow.png`.

Kiểm tra: bản gốc load được, meta của file xóa không còn, hash bản giữ không đổi; toàn bộ hash 5 thư mục bảo vệ không đổi. Play Mode Gameplay: 64 cell, 3 piece, Missing Script=0; Console không có lỗi mới (NoSubscription Unity AI đã có từ trước). Đã thoát Play Mode; không lưu scene. Chưa build Android hoặc regression mọi chức năng trong đợt xóa nhỏ này. Các ứng viên còn lại chưa chứng minh được dư thừa tiếp tục giữ nguyên.
