# Quy chuẩn C# — Sky Block Puzzle

Áp dụng cho mã dự án trong `Assets/_Project/Scripts`, `Editor` và `Tests`.
Không áp dụng tự động vào SDK, Package Cache, mã sinh tự động hoặc asset được bảo vệ.

- Thụt lề bằng 4 spaces, không trộn tab; không trailing whitespace; một newline cuối file.
- Allman braces cho type, method và control flow. Thêm braces cho embedded statement
  chỉ khi xác minh không đổi scope/ngữ nghĩa; thận trọng với directive và label.
- Mỗi statement độc lập một dòng. Method, lambda có block phải xuống dòng đầy đủ.
- Có dòng trống giữa các method; không chèn nhiều dòng trống liên tiếp.
- Giữ expression-bodied member ngắn, dễ đọc; không chuyển đổi hàng loạt giữa hai dạng.
- Xuống dòng đối số, initializer và điều kiện dài tại ranh giới cú pháp. Không chia
  hoặc sửa literal chỉ để đạt giới hạn cột. Không đổi thứ tự thực thi để làm gọn code.
- Giữ thứ tự using, field và method hiện có trong đợt formatting; không tự xóa using.
- Giữ encoding/BOM và line ending của từng file nếu không có lý do chuyển đổi riêng.
- Comment tập trung giải thích lý do, ràng buộc hoặc ngoại lệ. Bỏ hướng dẫn sửa code
  đã lỗi thời, đường phân cách trang trí và chú thích chỉ lặp lại câu lệnh hiển nhiên.
- Giữ comment về thuật toán, balancing, Unity lifecycle, serialization, binding,
  workaround, privacy/COPPA và callback Rewarded. Giữ bản quyền/license/attribution.
- Naming cho code mới: PascalCase cho type/method/property; tên biến phải nêu mục
  đích. Đợt 05.1 chỉ audit tên cũ; không đổi identifier, namespace hoặc public API.
- Không đổi serialized field/type/default/attribute, UnityEvent method, script GUID,
  thứ tự khởi tạo hoặc callback trong tác vụ formatting. Không di chuyển script/meta.
- Không xóa code nghi ngờ chết hoặc helper cũ trong đợt 1; ghi nhận để xác minh ở đợt 2.

Trước mỗi nhóm: lưu diff và hash byte hiện tại, không ghi đè chỉnh sửa có sẵn.
Sau mỗi nhóm: review diff, kiểm tra syntax/token/preprocessor và biên dịch Unity.
Sau cùng: chạy các bài test khả thi, đối chiếu asset/meta/scene/prefab, báo riêng lỗi
có sẵn và đánh dấu `NOT TESTED` cho hạng mục chưa kiểm chứng.
