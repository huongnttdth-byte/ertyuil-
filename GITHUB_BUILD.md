# VELOCITY RUSH – Build APK qua GitHub Actions

1. Tạo repository riêng tư trên GitHub. Giải nén ZIP, đưa **nội dung** bên trong thư mục gốc lên repository (bao gồm `.github`, `.gitignore`, `Assets`, `Packages`, `ProjectSettings`). Không upload nguyên ZIP thay cho mã nguồn. Nếu dùng Git: `git add .`, `git commit -m "Unity alpha 0.2 mobile"`, `git push`.
2. Unity Personal: tạo license hợp lệ qua Unity Hub, theo https://game.ci/docs/github/activation/. Trong repository chọn Settings > Secrets and variables > Actions > New repository secret. Thêm UNITY_LICENSE (nội dung ULF), UNITY_EMAIL, UNITY_PASSWORD. Unity Pro: dùng UNITY_SERIAL thay UNITY_LICENSE, cùng email và password. Không commit hoặc gửi thông tin bí mật qua chat. Nếu phiên bản Hub không tạo ULF, xem hướng dẫn GameCI để xử lý; không bỏ qua license.
3. Chọn Actions > Build Android APK > Run workflow > Run workflow. Workflow chỉ chạy thủ công, không chạy tự động khi push để tránh tiêu hao phút build.
4. Khi job thành công, mở lần chạy và tải artifact VelocityRush-Android-APK. Giải nén artifact để lấy VelocityRush-mobile-alpha.apk, cài trên điện thoại Android ARM64 (Android 8 trở lên). Đây là APK debug-signed để thử nghiệm, không phải AAB phát hành Google Play.
5. Nếu lỗi, mở step Build native Android APK và xem lỗi đầu tiên. License, package import, compile, shader, SDK hoặc Gradle có thể gây lỗi; không thể xác nhận trước khi chạy thực tế.

Unity 6000.0.38f1; GameCI unity-builder v4; IL2CPP ARM64; Android min API 26. GitHub Actions có giới hạn phút chạy và lưu trữ tùy gói. Chưa chạy workflow hoặc Unity trong môi trường tạo gói này; mới kiểm tra tĩnh cấu trúc và YAML. Không cung cấp APK đã biên dịch.
