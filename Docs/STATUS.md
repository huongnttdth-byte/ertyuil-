# Trạng thái Alpha 0.2.0

Tất cả mục dưới đây là **đã có mã nguồn/tệp**, không phải xác nhận đã hoạt động trong Unity. Cần compile và kiểm thử trên máy thật trước khi nâng cấp. Không có APK, không có video gameplay thật, không có benchmark hoặc kết quả test Unity giả định.

| Hệ thống | Phạm vi đã triển khai | Chưa làm / chưa kiểm chứng |
|---|---|---|
| Gameplay | Rigidbody, box collider, treo raycast, lực ga/phanh, trượt ngang, drift combo, Nitro, reset | Tune xử lý cua, va chạm tốc độ cao, cân bằng xe, kiểm thử thiết bị |
| Neon City | Vòng kín procedural Catmull-Rom, mesh/collider, 12 checkpoint, rào, thùng cản, tòa nhà, đèn | Art low-poly nguyên thủy; chưa có texture chi tiết, đường hầm, địa hình nhiều cao độ, LOD, occlusion |
| Xe | 3 mẫu khác kích thước/cabin/cánh gió/thông số; bánh, đèn, gương, VFX | Chưa có 9 xe còn lại; chưa bake prefab trong môi trường hiện tại; mô hình chưa đạt chất lượng thương mại |
| AI | 3 rival, 3 độ khó, bám waypoint, phanh cua, tránh vật tĩnh, phục hồi | Chưa kiểm thử hoàn thành vòng; tránh xe khác nâng cao chưa có |
| Chế độ | Practice, Quick Race, Time Trial, Drift Challenge; lựa chọn mode trong garage | Drift Challenge chưa có target riêng; career/ghost/tournament/obstacle/seasonal/online chưa có |
| Garage | 3D showroom, camera xoay/zoom qua nút, xem trước xe/skin, unlock và equip | Chưa nhân vật, trang phục, decal, mâm tùy chọn, các chủ đề garage khác |
| Skin | Factory, Galaxy Overdrive, Cyber Phantom dạng màu/emission theo thời gian, dải năng lượng, Nitro particle | Chưa họa tiết thiên hà, shader graph, vệt skin riêng, 4 skin còn lại, đủ 7 trạng thái |
| UI | HUD, menu, pause, kết quả, settings, nút cảm ứng đa điểm, đảo cụm nút, tự động ga, đổi kích cỡ/độ mờ, xóa trạng thái khi pause | UI tiếng Anh cho alpha; chưa kéo thả tùy ý từng nút, chưa joystick/nghiêng máy, chưa minimap/ghost/collection UI riêng |
| Save | Credits, xe/skin, kỷ lục time trial/drift, số cuộc đua/thắng, settings JSON | Chưa mission, token, level, lịch sử chi tiết, cloud save, chống sửa save |
| Audio | Sáu clip PCM nguyên bản và pitch engine theo tốc độ | Chưa AudioMixer, nhạc nền, âm thanh cấp thương mại |
| Graphics | URP mục tiêu, fallback Built-in, 4 mức render scale/shadow/MSAA (URP) | Chưa xác minh asset URP tự tạo, shader variant, profiling FPS/nhiệt, reflection probe |
| Build | Cấu hình/tiện ích Android IL2CPP ARM64 | Chưa build Android/iOS; chưa ký phát hành; chưa kiểm thử thực tế |

## Checklist QA (chưa chạy)
1. Import package, Console không lỗi, chạy Prepare Project, xác nhận pipeline và Input System.
2. Play Practice: bắt đầu đếm ngược, W/A/S/D, phanh/lùi, drift đúng điều kiện, Nitro giảm và hồi; kiểm tra không cộng điểm khi đứng yên.
3. Va rào, thùng cản, reset; không xuyên collider; camera không xuyên tường và FOV trở về sau Nitro.
4. Đi ngược hoặc bỏ checkpoint không được tính vòng; đủ cổng đúng hướng hoàn thành 1 vòng; thử lại không restart app.
5. Quick Race: thử 3 độ khó, cả AI và người chơi hoàn tất 2 vòng; xác minh thứ hạng và phần thưởng.
6. Garage: preview đồ chưa sở hữu không làm thay đổi xe/skin đã trang bị; mua khi đủ Credits, từ chối khi thiếu; mở lại app xác minh lưu.
7. Time Trial lưu best time, Drift Challenge lưu best drift; pause/resume, chuyển scene và âm thanh.
8. Window → General → Test Runner → EditMode → Run All (10 test). Chạy Play Mode và test thiết bị riêng.
9. Build Android, cài máy thật, test nhiều ngón, Safe Area, FPS, bộ nhớ, nhiệt, pause khi chuyển ứng dụng. iOS kiểm riêng.

## Quyết định thiết kế trong alpha
Chọn một đường đua và ba xe khác cấu trúc, theo ưu tiên giai đoạn 1–2; dùng hình học nguyên bản procedural thay cho asset thương mại, UI tiếng Anh, chế độ ngang, dữ liệu cục bộ, không server/online. Không tự nhận đã hoàn thành game theo toàn bộ master prompt. Giữ phạm vi phát triển tiếp theo: ổn định gameplay trước → nâng chất lượng xe/garage → skin/nhân vật → bảy bản đồ → tiến trình, tối ưu → multiplayer.
