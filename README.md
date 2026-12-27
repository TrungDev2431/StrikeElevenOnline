# StrikeEleven Online

Vertical Slice game bóng đá 3D góc nhìn Broadcast **5v5** lấy cảm hứng từ **FC Online (Garena)**, xây dựng trên **Unity 6 (`6000.1.8f1`) — URP 17 — Cinemachine 3.x — New Input System — uGUI/TextMeshPro**.

- Tài liệu thiết kế & full code hướng dẫn từng bước: [huongdanlamgame_fco.md](huongdanlamgame_fco.md)
- Tài liệu quyết định mạng NGO 2.14.0 (1v1 Online): [StrikeElevenOnline/NETWORKING.md](StrikeElevenOnline/NETWORKING.md)
- File nguồn Blender 5.3.1 chỉnh sửa được: [BlenderSource/StrikeEleven_Assets.blend](BlenderSource/StrikeEleven_Assets.blend) (xuất **8 model `.fbx`** vào `StrikeElevenOnline/Assets/_Project/Models/`)
- Bản quyền tài nguyên miễn phí (CC0 / SIL OFL 1.1): [CREDITS.md](CREDITS.md)
- Định hướng tài nguyên: **100% miễn phí / CC0 / mã nguồn mở** (Unity Personal, NGO 2.14.0, Blender, Poly Haven CC0, Google Fonts Be Vietnam Pro OFL, Mixamo/Quaternius/MPFB2).

---

## Chơi nhanh (Offline 5v5 & Online 1v1)

- **File chạy:** `StrikeElevenOnline/Builds/StrikeElevenOnline.exe` (`1280×720` Windowed, `runInBackground = true`). **Lưu ý:** chạy trực tiếp trong thư mục `Builds/` (hoặc copy kèm `UnityPlayer.dll`, `UnityCrashHandler64.exe`, `StrikeElevenOnline_Data/`, `MonoBleedingEdge/`, `D3D12/`).
- **Offline 5v5:** Chọn **CHƠI VỚI MÁY (5v5)**. Giao diện 100% tiếng Việt kèm nút **`HƯỚNG DẪN & PHÍM TẮT`** (3 cột) và đổi phím **`MŨI TÊN ↔ WASD`**:
  - Mặc định FC Online PC (`Mũi tên`): `E`/`Shift` Sprint (nhấp đúp **Knock-On**) · `C` Kèm người/Rê chậm · `Q` Đổi người/Gọi chạy chỗ · `A` Tạt/Lob · **`S` Chuyền sệt / Đổi người khi không bóng** · `W` Chọc khe · `Q+W` Chọc khe bổng · `D` Sút thường/Xoạc · **`F+D` Sút mạnh (`FD`)** · **`Z+D` Cứa lòng (`ZD`)** · **`D+D` Sút sệt (`DD`)** · `ESC` Tạm dừng · `Space`/`Enter` Bỏ qua Replay & Lễ trao cúp.
- **Đấu 2 Người (1 Bàn phím):** Chọn **ĐẤU 2 NGƯỜI (1 BÀN PHÍM)** trên Menu chính (không trùng phím):
  - **P1 (Đội Xanh — trái):** `WASD` di chuyển · `LShift` chạy nhanh (nhấp đúp **Knock-On**) · `E` Jockey · `F` Chuyền sệt / Đổi người · `R` Chọc khe · `T` Tạt · `G` Sút / Xoạc · `V+G` **FD** · `C+G` **ZD** · `G+G` **DD** · `Q` Gọi chạy chỗ (`Q+R` chọc khe bổng).
  - **P2 (Đội Đỏ — phải):** `Mũi tên` di chuyển · `RShift`/`Numpad0` chạy nhanh · `M`/`Numpad7` Jockey · `J`/`Numpad1` Chuyền sệt / Đổi người · `I`/`Numpad5` Chọc khe · `U`/`Numpad4` Tạt · `K`/`Numpad2` Sút / Xoạc · `H+K` **FD** · `L+K` **ZD** · `K+K` **DD** · `O`/`Numpad3` Gọi chạy chỗ (`O+I` chọc khe bổng).
- **Online 1v1 (2 cửa sổ hoặc LAN):** Mở 2 bản `StrikeElevenOnline.exe` → Cửa sổ 1 chọn **ĐẤU ONLINE 1v1 → TẠO PHÒNG (CỔNG 7777)** → Cửa sổ 2 giữ `127.0.0.1` (hoặc nhập IP LAN Host) chọn **VÀO PHÒNG**.

---

## Quy trình Git (Khuyến nghị)

1. Giữ nhánh `main` luôn xanh CI.
2. Mỗi giai đoạn code trên 1 nhánh riêng (đã hoàn tất & push):
   - `feat/phase-1-pitch` — Sân `48×30`, Broadcast Camera CM3, Config SOs
   - `feat/phase-2-physics` — `BallPhysics` (Magnus), `PlayerMotor`, `BallActions`
   - `feat/phase-3-ai` — `PlayerInputBrain`, `TeamManager`, `OutfieldAIBrain`, `GoalkeeperAI`
   - `feat/phase-4-match-loop` — `MatchManager`, `MatchHUD`, `StrikeElevenSceneBuilder`
   - `feat/phase-5-tests-build` — Serialization fix, TMP Essentials, PlayMode tests & Win64 build
   - `feat/phase-6a-stadium-gameplay` — Sân vận động 4 phía, cầu thủ 10 khớp, Lob/`Q+W`/Jockey, Radar, Replay, Title/Pause shell
   - `feat/phase-6b-online-ngo` — NGO `2.14.0` Listen Server 1v1 + `NETWORKING.md`
   - `feat/phase-7-final-polish` — 8 procedural SFX + crowd loop, Overhead Power Bar, `ARROWS ↔ WASD` toggle, Prefabs, `runInBackground = true`, đồng bộ tài liệu (`22/22` EditMode, `9/9` PlayMode, `0 Errors/0 Warnings`)
   - `feat/phase-8-blender-3d-assets` — 5 model `.fbx` Blender 5.3.1 (bóng 32 múi, khung thành + lưới cong, cầu thủ 6 khớp, khán đài có mái che, cột đèn pha LED) + `StrikeEleven_Assets.blend` (`22/22` EditMode, `10/10` PlayMode, `0 Errors/0 Warnings`, `103.3 MB`)
   - `feat/phase-9-senior-eng-audit` — Dọn rác starter template URP, Zero-GC hot loops, Audio Floor (9 SFX + sliders `SFX`/`Crowd` + `-6 dB` pause ducking + migration JSON), Clean Game Shell (`GameplayHudRoot`, `ScreenFadeOverlay`, `FullTimeMainMenuButton`, `raycastTarget = false`), nâng cấp `ci_unity_guard.py` (`24/24` EditMode, `11/11` PlayMode, `0 Errors/0 Warnings`, `103.3 MB`, CI `main` xanh)
   - `feat/phase-10-gen2-football` — Nâng cấp Thế hệ 2: Bóng tách rời (Touch-Based Dribbling, Knock-On, 1-Touch Buffer), skill `FD`/`ZD`/`DD`, cầu thủ 14 khớp gập gối/khuỷu tay + Banking, khán giả hình người 3D GPU-Instanced + Mexican Wave, cỏ & HDRI PBR CC0, Việt hóa 100% (`BeVietnamPro_VI_SDF`) + Hướng dẫn 3 cột, Bàn thắng Vàng & Lễ Trao Cúp Vô Địch (`30/30` EditMode, `15/15` PlayMode, `0 Errors/0 Warnings`, `107.5 MB`)
   - `feat/phase-11-full-audit-fix` — Tổng kiểm duyệt Phase 0→11 & `visual-scorecard`: Sửa lỗi tỷ lệ FBX `0.01×` (`useFileScale = false`), chuẩn hóa thứ tự submesh vật liệu trên toàn bộ 8 FBX, khán giả 16 khu vực `MeshRenderer` (`>= 200` người), xoay vòm bục vô địch `180°` & nâng hàng sau lên `y=0.52m`, cỏ xanh ngọc `Turf_MicroGrass.png`, `ActiveRing` `URP/Unlit` rỗng tâm, biển quảng cáo kín góc, ánh sáng `Trilight`/`80m`/Vignette, idle breathing, Việt hóa `OnlineSessionController` + gợi ý 2 dòng, test bounds mét thực tế (`31/31` EditMode, `17/17` PlayMode, `0 Errors/0 Warnings`, `107.1 MB`)
   - `feat/phase-12-free-ball-and-shot-fx` — Bóng tự do thuần PhysX & Hiệu ứng sút FC Online: Bỏ lực hút servo giữ bóng, `Physics.IgnoreCollision` với người sút/chuyền `0.32s` (chuyền `360°`/về sau không bật lại), `GroundDamping = 0.72f`, `MagnusCoefficient = 0.155f`, gỡ khóa `_switchGraceTimer` ở nút tấn công, fallback chuyền lúc giao bóng, `KickImpactBurst` (`KickSpark_Soft.png`), `KickShockwaveRing` (`Ring_WhiteMask.png`), `PassTargetRing`, callout `ĐẠI BÁC FD!` / `CỨA LÒNG ZD!` / `SÚT SỆT DD!` (`32/32` EditMode, `20/20` PlayMode, `0 Errors/0 Warnings`, `107.1 MB`)
   - `feat/phase-13-no-spin-pass-2p-local` — Khóa xoay tròn (`FreezeRotation` cả 3 trục + `_currentYawDeg` chỉ theo hướng phím), chuyền sệt lăn thấp (`Vector3.up * 0.08f`) + `FirstTouchDamping = 0.22f` + hãm đỡ bước một chống bật ống chân, `S`/`Q` đổi người khi không bóng, sửa `TeamManager.ResetFormation()` mất quyền điều khiển/`ActiveRing` lúc giao bóng, và chế độ **Đấu 2 Người (1 Bàn phím)** P1 `WASD` vs P2 `Mũi tên` không trùng phím (`35/35` EditMode, `24/24` PlayMode, `0 Errors/0 Warnings`, `107.2 MB`)
3. Chạy kiểm tra nhanh trước khi push:
   ```powershell
   python scripts/ci_unity_guard.py
   ```
4. Push nhánh → mở Pull Request vào `main` → đợi CI xanh rồi merge.

---

## Hệ thống CI/CD Miễn phí (2 tầng — GitHub Actions)

### Tầng 1 — Chạy NGAY trên mọi Push / PR (`repo-guard-ci.yml`)
- **Miễn phí 100%, không cần secret (~20 giây/lần chạy).**
- Kiểm tra cú pháp YAML của workflows, code fences trong `huongdanlamgame_fco.md`, chặn commit nhầm `Library/`/`Temp/`/`obj/`/`Builds/`.
- Khi có dự án Unity (`./` hoặc `./StrikeElevenOnline`), tự động bật thêm:
  - Kiểm tra đầy đủ `.meta` và phát hiện `.meta` mồ côi trong `Assets/`.
  - Kiểm tra JSON hợp lệ cho `Packages/manifest.json`.
  - Quét toàn bộ `Assets/_Project/Scripts/**/*.cs` chặn API Unity 2022 lỗi thời (`rb.velocity`, `.drag`, `PhysicMaterial`, `CinemachineVirtualCamera`, `FindObjectOfType`, `Input.GetKey`, `StandaloneInputModule`, `TODO:`, `NotImplementedException`) và kiểm tra cân bằng ngoặc `{ }`.

### Tầng 2 — Unity 6 Test & Build thật (`unity-ci.yml`, GameCI)
Mặc định tạm chờ cho đến khi bạn khởi tạo project Unity và kích hoạt license miễn phí Unity Personal (để tránh lỗi đỏ trước khi có code Unity).

**4 bước kích hoạt miễn phí:**
1. Vào tab **Actions** trên GitHub → chọn **Request Unity Personal License (.alf)** (`unity-activation.yml`) → bấm **Run workflow** → tải file artifact `Unity_v6000.1.8f1.alf`.
2. Truy cập <https://license.unity3d.com/manual>, đăng nhập tài khoản Unity Personal miễn phí, tải file `.alf` lên để nhận file **`Unity_v6000.x.ulf`**.
3. Vào **Settings → Secrets and variables → Actions → Secrets**, thêm 3 secret:
   - `UNITY_LICENSE`: toàn bộ nội dung file `.ulf`
   - `UNITY_EMAIL`: email tài khoản Unity
   - `UNITY_PASSWORD`: mật khẩu tài khoản Unity
4. Sang tab **Variables**, thêm:
   - `ENABLE_UNITY_CI` = `true`
   - *(Tùy chọn)* `UNITY_PROJECT_PATH` = tên thư mục chứa `Assets/` (mặc định `StrikeElevenOnline`).

> **Gợi ý chi phí:** Repo **Public** được GitHub Actions miễn phí không giới hạn phút; Repo **Private** được 2.000 phút/tháng miễn phí.
