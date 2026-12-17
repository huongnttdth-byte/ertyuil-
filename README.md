# VELOCITY RUSH: STREET LEGENDS
## Unity 3D — Alpha 0.2.0 – Mobile Controls / Offline vertical slice

**Đây là dự án Unity/C# gốc, không phải web game hoặc WebView.** Bản bàn giao ưu tiên gameplay cốt lõi theo phần D của yêu cầu. Môi trường tạo file không có Unity Editor, Unity Hub, Android SDK/NDK hay trình biên dịch C# Unity, nên chưa có xác nhận import/compile/Play/Build. Không có APK đi kèm. Không coi đây là bản phát hành thương mại.

### 1. Mở và chơi thử
1. Giải nén ZIP. Trong Unity Hub, cài Unity **6000.0.38f1 (Unity 6.0 LTS)**; có thể dùng bản vá 6000.0 LTS mới hơn nhưng cần kiểm tra package và sao lưu trước khi nâng cấp. Nếu build Android, chọn Android Build Support + Android SDK & NDK Tools + OpenJDK.
2. Unity Hub → Add → Add project from disk → chọn thư mục `VelocityRush` chứa `Assets`, `Packages`, `ProjectSettings`. Đợi Unity import package. Cần mạng cho lần tải package đầu tiên.
3. Trong Unity Editor, kiểm tra Console. Chạy **Velocity Rush → Prepare Project** nếu cần. Chấp nhận khởi động lại Editor khi Input System yêu cầu. Nếu không có menu Velocity Rush, kiểm tra lỗi biên dịch trước.
4. Kiểm tra Project Settings → Player → Other Settings → Active Input Handling: **Both** hoặc **Input System Package (New)**. Nếu chỉ dùng legacy, mã có nhánh fallback và EventSystem legacy. Kiểm tra Project Settings → Graphics và Quality đã có URP asset.
5. Nếu tự động tạo URP không thành công: Project → Assets/Settings → Assets → Create → Rendering → URP Asset (with Universal Renderer); gán asset này trong Project Settings → Graphics → Default Render Pipeline và Quality → Render Pipeline Asset. Sau đó chạy Prepare Project lại để tạo material giữ shader. Nếu vẫn có lỗi URP, kiểm tra Console và renderer asset; có thể chạy Built-in bằng cách bỏ pipeline asset ở Graphics và tất cả Quality levels để chẩn đoán. URP là pipeline mục tiêu, chưa được xác nhận bằng Unity thực tế.
6. **Velocity Rush → Open Practice → Play** để thử gameplay trực tiếp. Hoặc **Open Main Menu → Play → Enter Garage → Race** để kiểm tra toàn bộ luồng. Mở Boot để đi từ scene đầu. Race_NeonCity mở trực tiếp mặc định Practice (nếu không chọn chế độ trước).
7. Scene thực tế đã có trong Assets/Scenes nhưng hình học đường, xe, camera, đèn, UI được khởi tạo bằng C# lúc Play. Vì vậy Scene view trước Play chỉ có bootstrap; không phải lỗi thiếu mô hình. Menu **Generate Vehicle Visual Prefabs** có thể tạo 3 prefab ngoại hình có thể sửa trong Editor; các prefab chưa được bake tại môi trường bàn giao và runtime hiện dùng VehicleFactory.

### 2. Điều khiển
| Chức năng | Bàn phím | Cảm ứng |
|---|---|---|
| Tăng tốc | W / Up | GAS (giữ) |
| Phanh, lùi khi gần dừng | S / Down | BRAKE (giữ) |
| Rẽ | A/D hoặc Left/Right | LEFT/RIGHT |
| Drift | Space + đánh lái | DRIFT + LEFT/RIGHT |
| Nitro | Shift + tăng tốc | NITRO + GAS |
| Pause | Esc | II |
| Camera gần/xa | C | CAM |
| Phục hồi xe (phạt 3 giây) | R | RESET |

Mẹo: nhả tăng tốc và phanh trước cua gắt; giữ Drift khi xe đang tiến đủ nhanh, đánh lái để tạo trượt và nối combo; Nitro cần xe tiến và có ga. Đi qua đủ 12 cổng theo đúng hướng và thứ tự. Quick Race 2 vòng; Practice/Time Trial/Drift Challenge 1 vòng. Drift Challenge dùng điểm drift tích lũy của vòng, chưa có khu vực thưởng riêng. Time Trial lưu kỷ lục cá nhân. Practice không thưởng Credits. Xe và skin khác mở bằng Credits có được từ các cuộc đua.

### 2a. Điều khiển mobile nâng cấp (0.2)
- Android/iOS: chơi ngang, Safe Area, các vùng nút ga/phanh/rẽ/drift/Nitro tách biệt; giữ cùng lúc nhiều ngón. Nút đổi màu khi nhấn, nhả hoặc kéo ra ngoài để ngừng thao tác.
- Main Menu → Settings: Touch size 80–120%, Touch opacity 35–100%, Steering Left/Right (đảo cụm nút), Auto Gas ON/OFF (mặc định OFF). Lưu và áp dụng trong cuộc đua kế tiếp. Auto Gas cũng hoạt động trong Editor để kiểm tra. Phanh luôn ưu tiên hơn ga. Không có joystick hoặc nghiêng máy trong bản này.
- Khi tạm dừng, kết thúc cuộc đua, mất focus trên mobile hoặc hệ điều hành đưa app xuống nền, các nút giữ được xóa trạng thái; khi trở lại phải Resume và nhấn lại. Nếu Auto Gas bật, xe tự tăng ga sau Resume.
- Xem `Docs/MOBILE_QA.md` để kiểm thử thiết bị. Chưa chạy Unity/thiết bị thật.

### 3. Build Android (máy có Unity)
- Cài Android modules như bước 1. File → Build Profiles → Android → Switch Platform. Đợi import. Kiểm tra Scenes list: Boot, MainMenu, Garage, Race_NeonCity, Practice.
- Menu **Velocity Rush → Build Android APK**: đặt package `com.velocityrush.streetlegends`, version 0.2.0, landscape, IL2CPP, ARM64, min SDK 26, APK thay vì AAB. Nếu thành công, file ở `Builds/Android/VelocityRush-mobile-alpha.apk` trên máy bạn. Xem Console/Build Report để biết kết quả thật. Android SDK target dùng mặc định theo môi trường, cần rà soát yêu cầu cửa hàng nếu phát hành.
- Cắm điện thoại bật USB debugging và Build And Run hoặc `adb install -r Builds/Android/VelocityRush-mobile-alpha.apk`. Chỉ chạy sau khi có APK được build thành công. Kiểm thử cảm ứng nhiều ngón, Safe Area, pause, nhiệt độ/FPS, âm thanh và dữ liệu lưu. Bản chưa có keystore phát hành.
- iOS: cần macOS, Unity iOS Build Support, Xcode, signing. Dự án đã định hướng landscape và identifier iOS, nhưng chưa có build/kiểm thử iOS.

### 4. Nội dung và kiến trúc
- `Assets/Scenes`: năm scene bootstrap có thật.
- `Assets/Scripts/Core`: boot/menu, dữ liệu, procedural art; `VehicleCatalog.asset` chứa thông số 3 xe (ScriptableObject).
- `Vehicle`: Rigidbody, raycast suspension, điều khiển arcade, drift, Nitro, chuyển động bánh xe, camera, VFX; `Track`: Catmull-Rom road mesh, collider, rào chắn, checkpoint, cảnh thành phố; `AI`: điều khiển cùng vật lý với player; `Race`: vòng, xếp hạng, kết quả, phục hồi; `Garage`: orbit, preview, unlock/equip; `UI`: uGUI HUD, input, settings; `Save`: JSON cục bộ; `Audio`: engine/skid/one-shots.
- `Assets/Resources/Audio`: sáu WAV PCM tạo riêng cho bản alpha; không sử dụng nhạc/âm thanh có bản quyền của bên thứ ba.
- `Assets/Editor`: chuẩn bị dự án, mở scene, tạo prefab xe tùy chọn, build Android. `Assets/Tests/Editor`: mười NUnit Edit Mode test đã viết, chưa chạy.
- `Docs/STATUS.md`: phạm vi, hạn chế và kiểm thử còn thiếu. `Docs/STATIC_CHECKS.txt`: kiểm tra ngoài Unity.

### 5. Package đã chọn
URP 17.0.3, Input System 1.11.2, uGUI 2.0.0, Test Framework 1.4.5. Unity Package Manager sẽ giải quyết dependency; `packages-lock.json` chưa được tạo vì chưa chạy Unity. Không dùng Cinemachine trong alpha (camera riêng), không dùng Addressables, không dùng Shader Graph ở giai đoạn này (material PBR + emission property animation).

Tài liệu tham khảo chính thức: https://unity.com/releases/editor/whats-new/6000.0.38f1 ; https://docs.unity.com/en-us/engine/6000.0/manual/render-pipelines/universal-render-pipeline/urp-quality-settings/urp-asset-create


## Build on GitHub Actions
See [GITHUB_BUILD.md](GITHUB_BUILD.md). The manual workflow is `.github/workflows/build-android.yml`.
