# Mobile Controls 0.2 — Checklist kiểm thử chưa thực thi

| Kiểm thử | Kỳ vọng |
|---|---|
| Giữ GAS + LEFT/RIGHT + NITRO cùng lúc | Xe tăng tốc và rẽ; Nitro chạy nếu đủ điều kiện |
| Giữ GAS + DRIFT + LEFT/RIGHT | Drift nếu đạt điều kiện vật lý; nhả từng ngón không ảnh hưởng nút khác |
| GAS + BRAKE | Phanh ưu tiên, ga bằng 0 |
| Nhả ngón ngoài nút | Nút trở lại trạng thái thường, lệnh giữ được xóa |
| Đưa app nền, khóa máy, cuộc gọi | Cuộc đua pause; không kẹt ga/drift/Nitro; Resume thủ công |
| Pause khi đang giữ ga | Các lệnh cũ bị xóa; Auto Gas nếu bật sẽ hoạt động khi Resume |
| Auto Gas ON | Tự tăng tốc, phanh ngắt ga; OFF trở lại điều khiển giữ |
| Steering RIGHT | Cụm rẽ chuyển sang phải; trái/phải vẫn theo thứ tự tự nhiên |
| 80/100/120% và opacity 35/100% | Nút thay đổi kích thước/độ mờ, không chồng nhau |
| Màn hình ngang 16:9, 19.5:9, 20:9, tablet 4:3, tai thỏ | Nút nằm trong Safe Area; kiểm tra khả năng bấm và HUD |
| Restart, Garage, mở lại app | Không giữ lệnh cũ; tùy chọn được lưu |
| Android/iOS thiết bị thật | Kiểm tra Input System, touch đa điểm, hiệu suất, nhiệt độ |

Unity Test Runner: EditMode > Run All (10 bài, gồm 5 bài mobile mới). Các bài Edit Mode không thay thế test cảm ứng phần cứng. Chưa có Unity Editor/SDK trong môi trường tạo tệp; chưa compile, chưa chạy test, chưa build APK/IPA.
