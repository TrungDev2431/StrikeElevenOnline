# StrikeEleven Online

Vertical Slice game bóng đá 3D góc nhìn Broadcast **5v5** lấy cảm hứng từ **FC Online (Garena)**, xây dựng trên **Unity 6 (`6000.1.8f1`) — URP 17 — Cinemachine 3.x — New Input System — uGUI/TextMeshPro**.

- Tài liệu thiết kế & full code hướng dẫn từng bước: [huongdanlamgame_fco.md](huongdanlamgame_fco.md)
- Định hướng tài nguyên: **100% miễn phí / CC0 / mã nguồn mở** (Unity Personal, Blender, Kenney, Quaternius, Mixamo, Poly Haven, Freesound CC0, Google Fonts).

---

## Quy trình Git (Khuyến nghị)

1. Giữ nhánh `main` luôn xanh CI.
2. Mỗi giai đoạn code trên 1 nhánh riêng:
   - `feat/phase-1-pitch`
   - `feat/phase-2-physics`
   - `feat/phase-3-ai`
   - `feat/phase-4-match-loop`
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
