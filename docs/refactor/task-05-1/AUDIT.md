# TASK 05.1 — Audit trước chỉnh sửa

Ngày 20/11/2026; branch hiện hành `codex/full-project-cleanup-audit`.
HEAD `af13fbf` (14/11/2026) là commit gần nhất, chưa có bằng chứng đủ để gọi đây là
commit ổn định. Không checkout/reset/stash/clean hoặc commit.

- Git trước tác vụ: 486 deleted, 58 modified, 35 untracked entries; đây là trạng thái
  có sẵn. Lưu nguyên diff/status trong `git-diff-before.patch`, `git-status-before.txt`.
- Đã đọc root AGENTS.md; không tìm thấy AGENTS.md con áp dụng. Phạm vi của task mới
  giới hạn ở formatting/comment, không thực hiện yêu cầu dựng UI cũ trong AGENTS.
- Không có `.editorconfig`. Unity project dùng C# 9 theo csproj hiện hành.
- Kiểm kê Assets có 119 file C#: 93 file dự án có thể xử lý; 13 file trong các thư
  mục asset được bảo vệ và 13 file SDK/tutorial bên ngoài `_Project` chỉ đọc.
  Không tìm thấy mã riêng cần đưa vào phạm vi ở ngoài `_Project`.
- Bản định dạng thử bằng Roslyn phân loại 89 `FORMAT_REQUIRED`, 4 `ALREADY_CLEAN`,
  26 `EXCLUDED`, 0 `HIGH_RISK` parse errors. Danh sách từng file trong
  `format-audit.json`; inventory encoding/BOM/newline/độ dài trong `source-inventory.json`.
- Những ví dụ cần xử lý: ClearPresentation nén Awake/Clear/Sweep thành một dòng;
  UIArtVariants có dòng 1.020 ký tự; GameplayUIInstaller có dòng 847 ký tự;
  BoardModel, UITween và SafeArea nén nhiều statement/method và thiếu Allman braces.
- Phần comment cần rà soát riêng: hướng dẫn dạng bước sửa code trong ShapeController,
  các đường phân cách trang trí trong GridBoard, XML doc lặp tên property/method trong
  BlockTileUI, chú thích mapping BEST cũ trong GameHUD. Không tự xóa code nghi ngờ chết.
- Naming không thống nhất (private field có/không prefix, constant viết hoa, tên
  biến ngắn trong Editor/FX); chỉ ghi nhận cho đợt 2, không đổi identifier đợt này.
- Console trước sửa: Unity Account API timeout và Unity AI NoSubscription. Editor
  idle, không compiling, scene MainMenu. Không phát hiện compiler error qua Console.
- Tests hiện có: Editor NUnit tests, các bộ kiểm tra UI lifecycle/responsive,
  gameplay interaction, scoring, shape, audio và LevelPlay mô phỏng qua menu.

Phương pháp an toàn: lưu bản byte gốc 93 file ở `Temp/Task051Baseline`, SHA256 của
1536 file Assets/Packages/ProjectSettings ở `baseline-hashes.json`. Formatter nằm
ngoài Assets, dùng Roslyn có sẵn trong .NET SDK, không cài package vào Unity.
Giữ nguyên thứ tự using/member/statement, literal, identifier, attribute và API.
Braces chỉ bọc embedded statement của control flow; không bọc nhãn hay nhánh có
directive. Bỏ các block mới thêm bằng annotation phải tái tạo cây/token ban đầu.
So sánh AST và token trước/sau formatting, kiểm tra directive/comment ở ba cấu hình
Editor Android, Android và không symbol trước khi áp dụng nhóm nhỏ.
