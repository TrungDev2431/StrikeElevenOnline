# Hướng Dẫn Thiết Kế & Xây Dựng Game Bóng Đá 3D "StrikeEleven Online" (Unity 6 URP — Chuẩn FC Online)

> **Tài liệu Master Blueprint & Vertical Slice Guide (5v5 Broadcast Football)**  
> **Môi trường đích đã kiểm chứng:** Unity `6000.1.8f1` (URP 17) · Cinemachine `3.x` (`Unity.Cinemachine`) · New Input System (`com.unity.inputsystem`) · uGUI + TextMeshPro (`com.unity.ugui`) · Git.  
> **Workspace:** `d:\game\antiCodeGame`

## Bảng Tiến Độ Triển Khai

- [x] **Giai đoạn 0** — Git repo, `.gitignore`/`.gitattributes` LFS, GitHub Actions CI/CD 2 tầng (`main`, commit `6b34e21`)
- [x] **Giai đoạn 1** — Project Unity `6000.1.8f1` URP 17, Cinemachine `3.1.8`, Config SOs, sân `48×30`, Broadcast Camera CM3, 6/6 EditMode tests (`feat/phase-1-pitch`, commit `b67b1d4`)
- [x] **Giai đoạn 2** — `Contracts`, `BallPhysics` (Magnus), `PlayerMotor`, `BallActions`, `PlayerAgent`, sửa warning `.physicsMaterial` → `.asset`, 10/10 EditMode tests (`feat/phase-2-physics`, commit `99abfe4`)
- [x] **Giai đoạn 3** — `PlayerInputBrain`, `TeamManager` anti-clumping, `OutfieldAIBrain`, `GoalkeeperAI`, 14/14 EditMode tests (`feat/phase-3-ai`, commit `cbb46f7`)
- [x] **Giai đoạn 4** — `GoalTrigger`, `ProceduralSfxFactory`, `MatchManager`, `MatchHUD`, `StrikeElevenSceneBuilder` full 5v5 (`feat/phase-4-match-loop`, commit `3972c58`)
- [x] **Giai đoạn 5** — Sửa serialization runtime + TMP Essentials sync import, `14/14` EditMode, `5/5` PlayMode, build Windows x64 `StrikeElevenOnline.exe` (`0 Errors`, `0 Warnings`, `101.4 MB`), `CI Guard PASSED` (`feat/phase-5-tests-build`)
- [x] **Giai đoạn 6A (Post-MVP — Đồ họa & Gameplay)** — Sân vận động 4 phía + khán giả ăn mừng + đèn pha/LED, cầu thủ 10 khớp procedural animation, texture bóng/lưới PNG, `A` Lob/`Q+W` Loft/`C` Jockey/`ESC` Pause/`Space` Skip Replay, Minimap Radar, Instant Goal Replay, Local Career JSON, Title/Online/Pause shell, `18/18` EditMode, `5/5` PlayMode (`feat/phase-6a-stadium-gameplay`, commit `37b438e`)
- [x] **Giai đoạn 6B (Post-MVP — Online 1v1 NGO)** — Tích hợp `com.unity.netcode.gameobjects@2.14.0` (`com.unity.transport@2.6.0`), `NetworkPlayerInput`, `NetworkInputBrain`, `NetworkMatchBridge`, `OnlineSessionController`, `NETWORKING.md`, `20/20` EditMode, `8/8` PlayMode, build Windows x64 `StrikeElevenOnline.exe` (`0 Errors`, `0 Warnings`, `103.1 MB`), `CI Guard PASSED` (`feat/phase-6b-online-ngo`, commit `9e44cc7`)
- [x] **Giai đoạn 7 (Audit & Hoàn thiện)** — Rà soát toàn bộ guide: đủ 8 âm thanh procedural (`Whistle`, `Kick`, `FinesseWhoosh`, `TackleSlide`, `PostClang`, `GoalCheer`, `CountdownBeep`, `CrowdAmbience` loop), `OverheadPowerBar`, chuyển đổi phím `ARROWS ↔ WASD` lưu profile, đồng bộ Camera/Radar/HUD cho Client 1v1, `runInBackground = true` (`1280×720` Windowed), 3 Prefab tái sử dụng (`Ball.prefab`, `Player_Home.prefab`, `Player_Away.prefab`), `22/22` EditMode, `9/9` PlayMode, build Windows x64 (`0 Errors`, `0 Warnings`, `103.1 MB`), `CI Guard PASSED` (`feat/phase-7-final-polish`, commit `3a352da`)
- [x] **Giai đoạn 8 (Blender 5.3.1 3D Assets)** — Tự dựng & kiểm duyệt hình ảnh 5 model `.fbx` trên Blender 5.3.1 (`SoccerBall_32Panel`, `GoalFrame_3D`, `StylizedPlayer_3D`, `StadiumStand_Canopy`, `FloodlightTower_3D`) + file gốc `BlenderSource/StrikeEleven_Assets.blend`, thay thế toàn bộ vào `Match5v5.unity` & Prefab, `22/22` EditMode, `10/10` PlayMode, build Windows x64 (`0 Errors`, `0 Warnings`, `103.3 MB`), `CI Guard PASSED` (`feat/phase-8-blender-3d-assets`, commit `f88a2dd`)
- [x] **Giai đoạn 9 (Senior Game Engineering Audit & Optimization)** — Dọn rác starter template URP (`TutorialInfo`, `SampleScene`, `Readme.asset`), Zero-GC hot loops (`TeamManager`, `GoalReplayRecorder`, `MatchHUD`), Audio Floor 9 clip + `SFX`/`Crowd` sliders + `-6 dB` pause ducking + migration JSON, Clean Game Shell (`GameplayHudRoot`, `ScreenFadeOverlay`, `FullTimeMainMenuButton`, `raycastTarget = false`), nâng cấp `ci_unity_guard.py` (git-index meta parity, xóa `Audio.meta` mồ côi), `24/24` EditMode, `11/11` PlayMode, build Windows x64 (`0 Errors`, `0 Warnings`, `103.3 MB`), GitHub Actions `main` **XANH** (`feat/phase-9-senior-eng-audit` → `main`, commits `317cda2`, `03edf45`)
- [x] **Giai đoạn 10A (Vật lý Bóng Tách Rời & Chạm 1 Nhịp)** — Bỏ lò xo nam châm cứng (`ApplySoftSpringDribble`), chuyển sang Touch-Based Dribbling (`FreeBall` / `TouchDribble` / `GkHands`), `Knock-On` nhấp đúp `E`/`Shift`, First-Touch Cushioning, Input Buffer 1 chạm (`0.38s`) (`BallPhysics`, `PlayerAgent`, `PlayerInputBrain`, `BallActions`, `BallPhysicsConfigSO`)
- [x] **Giai đoạn 10B (Bộ Skill Sút FC Online: `D`, `FD`, `ZD`, `DD`)** — Bổ sung `F+D` (`H+K` WASD) Sút Mạnh Uy Lực `FD` (`28–42 m/s`, Knuckleball, FOV zoom `-4°`, Hit-Stop `0.065s`, Trail cam-đỏ, SFX boom), nâng cấp `Z+D` Cứa Lòng nhận hướng `aimDirection` + Magnus cong rõ + Trail xanh ngọc, thêm `D+D` Sút Sệt `DD`, đồng bộ cả NGO 1v1, Power Bar đổi màu + nhãn skill tiếng Việt
- [x] **Giai đoạn 10C (Nhân vật Thực tế, Khớp Chân Gập Gối & Chuyển động Mượt)** — Nâng cấp `StylizedPlayer_3D.fbx` trên Blender 5.3.1 lên mô hình giải phẫu **14 khớp** (`Left/RightElbowPivot`, `Left/RightKneePivot`, mặt có mắt/mũi/tóc, vai gọn, giày đinh), gập gối/khuỷu tay + xoay ngược chiều hông-vai + pose sút `FD`/`ZD`/`DD` & nâng cúp + `PlayerMotor` S-curve accel, `SmoothDampAngle`, Banking Roll `±14°`
- [x] **Giai đoạn 10D (Khán giả Hình Người 3D GPU-Instanced & Đồ họa Sân PBR)** — Dựng `SpectatorHumanoid_3D.fbx` 3 biến thể (`Sit`, `Cheer`, `Scarf`), GPU Instancing (`Graphics.DrawMeshInstanced` zero-GC) + **Mexican Wave** (`Ambient` / `GoalWave` / `Championship`), cỏ PBR CC0 & Skybox HDRI CC0 từ Poly Haven (`CREDITS.md`)
- [x] **Giai đoạn 10E (Việt hóa 100% Giao diện & Hướng dẫn Trực quan Tiếng Việt)** — Tích hợp Google Font OFL `Be Vietnam Pro` + `BeVietnamPro_VI_SDF.asset` (`2048×2048` dynamic SDF đủ dấu tiếng Việt), `VietnameseStrings.cs`, bảng `HƯỚNG DẪN & PHÍM TẮT` 3 cột tự đổi theo `Mũi tên ↔ WASD` và gợi ý ngữ cảnh động trong trận
- [x] **Giai đoạn 10F (Phần kết Lễ Trao Cúp Vô Địch & Ăn Mừng Đăng Quang)** — Dựng `ChampionshipTrophy_3D.fbx` & `ChampionPodium_3D.fbx` trên Blender 5.3.1, `MatchState.GoldenGoal` khi hòa, `MatchState.TrophyCeremony` (`7.5s`, `Space` skip), `TrophyCeremonyController`, `CM_CeremonyCamera` xoay quỹ đạo, Đội trưởng nâng cúp, 4 trụ pháo hoa + nhạc kèn đăng quang (`11` procedural SFX), lưu `TrophiesWon` vào `LocalCareerProfile.json` — `30/30` EditMode, `15/15` PlayMode, build Win64 (`0 Errors`, `0 Warnings`, `107.5 MB`), `CI Guard PASSED` (`feat/phase-10-gen2-football`)

---

## Mục Lục

1. [Chương 1 — Phân tích & Đánh giá Prompt gốc (Senior Architect Audit)](#chương-1--phân-tích--đánh-giá-prompt-gốc-senior-architect-audit)
2. [Chương 2 — Prompt V2 Hoàn Chỉnh (Production-Ready Master Prompt)](#chương-2--prompt-v2-hoàn-chỉnh-production-ready-master-prompt)
3. [Chương 3 — Hệ sinh thái Công cụ, Plugins & Skills (`/find-skills`) theo Tiến trình](#chương-3--hệ-sinh-thái-công-cụ-plugins--skills-find-skills-theo-tiến-trình)
4. [Chương 4 — Kiến trúc Hệ thống, Quy ước Sân & Cấu trúc Thư mục](#chương-4--kiến-trúc-hệ-thống-quy-ước-sân--cấu-trúc-thư-mục)
5. [Chương 5 — Tiến trình Triển khai Chi tiết & Full Code C# (Giai đoạn 0 → 4)](#chương-5--tiến-trình-triển-khai-chi-tiết--full-code-c-giai-đoạn-0--4)
6. [Chương 6 — Nâng chất Game Feel, Hình ảnh & Âm thanh (Chuẩn `craft-game-floors`)](#chương-6--nâng-chất-game-feel-hình-ảnh--âm-thanh-chuẩn-craft-game-floors)
7. [Chương 7 — Kiểm thử Tự động, Visual Scorecard & Troubleshooting (Giai đoạn 5)](#chương-7--kiểm-thử-tự-động-visual-scorecard--troubleshooting-giai-đoạn-5)
8. [Chương 8 — Lộ trình Mở rộng Sau MVP (Giai đoạn 6)](#chương-8--lộ-trình-mở-rộng-sau-mvp-giai-đoạn-6)
9. [Chương 9 — Kiểm toán Kiến trúc Chuẩn Kỹ sư Game (Senior Engineering Audit)](#chương-9--kiểm-toán-kiến-trúc-chuẩn-kỹ-sư-game-senior-engineering-audit)
10. [Chương 10 — Kế hoạch Nâng cấp Thế hệ 2: Bóng Tách Rời, Skill FD/ZD, Người Thật, Khán Giả 3D, Tiếng Việt & Lễ Nâng Cúp (Giai đoạn 10)](#chương-10--kế-hoạch-nâng-cấp-thế-hệ-2-bóng-tách-rời-skill-fdzd-người-thật-khán-giả-3d-tiếng-việt--lễ-nâng-cúp-giai-đoạn-10)

---

## Chương 1 — Phân tích & Đánh giá Prompt gốc (Senior Architect Audit)

### 1.1. Những điểm mạnh cần giữ lại

Prompt gốc đã có tư duy rất tốt của một bản **Vertical Slice**:
- **Phạm vi hợp lý (5v5 thu gọn):** Đủ ít người để debug AI dễ dàng, đủ nhịp độ để test chuyền – chạy chỗ – sút cứa lòng – ghi bàn trong vòng 3 phút.
- **Tách biệt kiến trúc `Brain` / `Motor`:** Đây là mẫu thiết kế vàng cho game bóng đá nhiều cầu thủ vì cho phép hoán đổi quyền điều khiển giữa người chơi và AI mà không làm gián đoạn vật lý di chuyển.
- **Định danh rõ trải nghiệm mục tiêu (FC Online):** Bám đúng tổ hợp phím quen thuộc của cộng đồng Việt Nam (`WASD`, `E/Shift`, `Q`, `S`, `W`, `D`, `Z+D`).
- **Có lộ trình 4 giai đoạn rõ ràng:** Đi từ Môi trường → Vật lý/Điều khiển → AI/Multi-player → Match Loop/UI.

### 1.2. 8 lỗ hổng kỹ thuật nghiêm trọng trong Prompt gốc & cách khắc phục ở V2

Nếu đưa nguyên văn prompt gốc cho AI hoặc lập trình viên triển khai trực tiếp trên **Unity 6 (`6000.1.8f1`)**, có 8 điểm gãy sẽ gây lỗi biên dịch, lỗi vật lý hoặc làm gameplay mất cảm giác:

| # | Lỗ hổng ở Prompt gốc | Hậu quả thực tế trên Unity 6 | Giải pháp chuẩn sản xuất ở Prompt V2 |
|---|---|---|---|
| **1** | Không chốt phiên bản Unity/Cinemachine; ghi *"New Input System hoặc Legacy Input"* | Template URP trên Unity `6000.1.8f1` mặc định **tắt Legacy Input** (`Input.GetKey` ném `InvalidOperationException` khi chạy). API cũ như `Rigidbody.velocity`, `.drag`, `.angularDrag`, `PhysicMaterial`, `CinemachineVirtualCamera` (2.x), `FindObjectOfType` đều **lỗi/obsolete**. | Khóa chặt **Unity 6 (`6000.1.8f1`)**, **URP 17**, **Cinemachine 3.x** (`Unity.Cinemachine`), **New Input System** (`InputActionMap`), **uGUI + TextMeshPro**. Toàn bộ code dùng `linearVelocity`, `linearDamping`, `angularDamping`, `PhysicsMaterial`, `FindFirstObjectByType`. |
| **2** | Thiếu **bộ phím Phòng ngự** & thiếu cơ chế **Possession Lockout** | Khi mất bóng người chơi không có nút tranh chấp (`Tackle`/`Contain`). Khi vừa sút hoặc chuyền (`S/W/D`), trigger chân của chính người sút **hút bóng ngược lại ngay ở frame tiếp theo**. | Bổ sung phím phòng ngự chuẩn FC Online (`D` Standing Tackle, `S` Contain/Press, `Q` đổi người thông minh). Thêm `kickImmunityTimer = 0.25s`, `lastKicker`, `intendedReceiver` vào `BallPhysics`. |
| **3** | Không chốt **Hệ tọa độ sân, kích thước chuẩn & luật Biên sân** | Mỗi script AI, GK, Camera tự đoán kích thước sân khác nhau khiến cầu thủ chạy xuyên biên hoặc đứng sai vòng cấm; bóng sút mạnh rơi ra ngoài map mãi mãi. | Tập trung toàn bộ hằng số vào `PitchConfigSO`: sân **`48m × 30m`** (`X ∈ [-24, +24]`, `Z ∈ [-15, +15]`), Đội Xanh tấn công **`+X`**, Đội Đỏ tấn công **`-X`**, khung thành `5.2m × 2.2m × 2.0m`, vòng cấm `7.5m × 14m`, kèm chế độ `PitchBoundsMode` (`ArcadeWalls` mặc định hoặc `QuickOutReset`). |
| **4** | Vật lý rê bóng & **Hiệu ứng Magnus** chưa chốt cơ chế | Nếu `SetParent` bóng vào cầu thủ + bật `isKinematic`, bóng sẽ xuyên tường và ngừng kích hoạt `OnTriggerEnter`. Collision `Discrete` để bóng `30 m/s` **bay xuyên lưới**. Sút `Z+D` với dấu $\vec{\omega}$ cố định sẽ bị xoáy **ngược ra ngoài** ở một trong hai cánh. | Giữ bóng luôn là `Rigidbody` Dynamic + **`CollisionDetectionMode.ContinuousDynamic`** + **`Interpolate`** + gọi `WakeUp()` trước `AddForce`. Rê bóng bằng **Soft-Spring Dribble Anchor**. Hiệu ứng Magnus $\vec{F} = k \cdot (\vec{\omega} \times \vec{v})$ tự động chọn dấu $\omega_y$ theo vị trí cánh để bóng luôn cong vào **góc xa (far post)**. Tách riêng `groundDamping` và `airDamping`. |
| **5** | Tách 2 class `TeammateAIBrain` & `OpponentAIBrain` và thiếu **Anti-Clumping Coordinator** | Trùng lặp ~80% logic bóng đá giữa đồng đội và đối thủ. Khi mất bóng, cả 4 AI đều lao thẳng vào người cầm bóng gây lỗi **Beehive (bu đàn ong)**. Khi đổi người bằng `Q`, ngón tay đang giữ phím `S/D` dễ vô tình thực hiện cú đá lỗi. | Hợp nhất thành **`OutfieldAIBrain`** dùng chung cho cả 2 đội. **`TeamManager`** làm trọng tài phân vai: **1 Primary Presser** + **1 Secondary Cover** + **2 Zonal Markers** theo sơ đồ **`1-1-2-1`**, kèm `postSwitchGrace = 0.15s`. |
| **6** | `GoalkeeperAI` thiếu pha **phân phối bóng** & `MatchManager` thiếu **FSM chống ghi đúp** | Thủ môn ôm bóng xong bị kẹt đứng im vô hạn. Bóng nảy qua lại trong `GoalTrigger` kích hoạt `OnTriggerEnter` 2–3 lần, cộng **2–3 bàn** cho một cú sút. | `GoalkeeperAI` chạy đủ chu trình `Position → Dive → Catch/Parry → Hold (1.2s) → Distribute`. `MatchManager` dùng FSM nghiêm ngặt: `PreMatchCountdown → KickOff → Playing → GoalCelebration → ResetPositions → FullTime`. |
| **7** | Đồ họa "Capsule thuần" thiếu chỉ dấu không gian & Game Feel | Từ góc Broadcast cao, Capsule tròn trơn không phân biệt được mặt trước/sau và **không đọc được độ cao bóng bay**. Không có độ nặng cú sút, không có âm thanh/phản hồi khi ghi bàn. | Áp dụng tiêu chuẩn `craft-game-floors`: Art Bible 3 dòng (`Palette.cs`), hình nhân ghép primitive (thân, đầu, visor chỉ hướng, quần short), chuyển động nhún/nghiêng procedural, **Ball Ground Shadow Blob** dán mặt cỏ ngay dưới bóng, `TrailRenderer`, `CinemachineImpulse`, hit-stop 45ms, `AudioMixer`. |
| **8** | Gắn tay 40–50 tham chiếu trong Inspector | Chỉ cần kéo sót 1 ô là `NullReferenceException` ngay khi bấm Play; không thể tái lập nhanh scene sạch để kiểm thử. | Bổ sung **`StrikeElevenSceneBuilder.cs`** (Editor tool 1-click trên menu Unity) tự tạo Layers, Tags, Layer Collision Matrix, `PhysicsMaterial`, sân cỏ, khung thành, 10 cầu thủ, Broadcast Camera CM3, HUD uGUI và nối toàn bộ tham chiếu. |

---

## Chương 2 — Prompt V2 Hoàn Chỉnh (Production-Ready Master Prompt)

Dưới đây là bản **Prompt V2** đã được nâng cấp toàn diện. Bạn có thể copy nguyên khối này để giao cho Antigravity hoặc bất kỳ AI coding agent nào khi triển khai dự án Unity 6:

```markdown
Hãy đóng vai Senior Unity Game Developer & Gameplay Architect. Thiết kế và xây dựng
Vertical Slice chơi được ngay cho tựa game bóng đá 3D góc nhìn Broadcast tên là
**"StrikeEleven Online"** (lấy cảm hứng từ cơ chế điều khiển và nhịp độ FC Online).

### 1. RÀNG BUỘC KỸ THUẬT CỨNG (KHÔNG ĐƯỢC VI PHẠM)
- Engine: **Unity 6 (`6000.1.8f1`)**, template **URP 3D (URP 17)**.
- Packages: `com.unity.cinemachine` (**3.x**, namespace `Unity.Cinemachine`),
  `com.unity.inputsystem` (**New Input System**, tạo `InputActionMap` bằng code hoặc asset),
  `com.unity.ugui` (**uGUI + TextMeshPro**), `com.unity.test-framework`.
- API Unity 6 bắt buộc:
  - Dùng `Rigidbody.linearVelocity`, `linearDamping`, `angularDamping` (KHÔNG dùng `.velocity/.drag/.angularDrag`).
  - Dùng `PhysicsMaterial` / `PhysicsMaterialCombine` (KHÔNG dùng `PhysicMaterial`).
  - Dùng `CinemachineCamera` + `CinemachineFollow` + `CinemachineRotationComposer` +
    `CinemachineImpulseSource/Listener` (KHÔNG dùng `CinemachineVirtualCamera` 2.x).
  - Dùng `FindFirstObjectByType` (KHÔNG dùng `FindObjectOfType`).
  - Dùng `Shader.Find("Universal Render Pipeline/Lit")` (KHÔNG dùng `"Standard"`).
  - Tuyệt đối KHÔNG dùng `Input.GetKey` / `Input.GetAxis`, KHÔNG gắn `CharacterController`
    chung GameObject với `Rigidbody`, KHÔNG để `TODO` hoặc hàm rỗng.

### 2. QUY ƯỚC SÂN, HỆ TỌA ĐỘ & LUẬT BIÊN (`PitchConfigSO`)
- Kích thước sân: **`48m × 30m`** (`X ∈ [-24, +24]`, `Z ∈ [-15, +15]`), mặt cỏ ở `Y = 0`.
- Hướng tấn công: **Đội Xanh (Home/Player)** tấn công về **`+X`**; **Đội Đỏ (Away/AI)** tấn công về **`-X`**.
- Khung thành mỗi đầu: Rộng `5.2m`, Cao `2.2m`, Sâu `2.0m`; cột/xà/lưới dày chống xuyên;
  `GoalTrigger` đặt lùi vào trong vạch vôi (`|X| > 24 + ballRadius`).
- Vòng cấm: Sâu `7.5m`, Rộng `14.0m`; Vòng tròn giữa sân bán kính `4.5m`.
- Sơ đồ 5v5: **`1-1-2-1`** (1 GK, 1 DEF, 2 MID cánh Trái/Phải, 1 FWD).
- Luật biên sân (`PitchBoundsMode`): mặc định **`ArcadeWalls`** (tường vô hình nảy nhẹ kiểu
  Futsal giúp nhịp độ nhanh, không mất bóng); hỗ trợ chuyển sang **`QuickOutReset`**.

### 3. BỘ ĐIỀU KHIỂN CHUẨN FC ONLINE (CÔNG & THỦ)
- Chung: `WASD`/Arrows (di chuyển 8 hướng), `E`/`LeftShift` (Sprint tiêu hao/hồi Stamina).
- Khi **CẦM BÓNG (Offense)**:
  - `Q`: Ra lệnh đồng đội gần hướng nhìn nhất băng lên chạy chỗ (`MakingForwardRun`).
  - `S` (giữ & thả): Chuyền sệt thông minh (chấm điểm đồng đội theo góc hướng bấm +
    khoảng cách + đường chuyền không bị đối thủ chắn). Tự động chuyển quyền điều khiển
    cho người nhận (`intendedReceiver`).
  - `W` (giữ & thả): Chọc khe đón đầu (dự đoán điểm đến cộng vận tốc chạy của đồng đội).
  - `D` (giữ & thả): Sút thường uy lực (lực và độ bổng tỉ lệ với thời gian nạp Power Bar).
  - `Z + D` (giữ & thả): Sút cứa lòng (Finesse Shot) nhắm **góc xa**, tự động tính dấu
    spin $\vec{\omega}$ theo cánh để lực Magnus $\vec{F} = k \cdot (\vec{\omega} \times \vec{v})$
    uốn bóng cong vào trong khung thành.
- Khi **KHÔNG BÓNG (Defense)**:
  - `Q`: Đổi sang cầu thủ gần bóng/đường bóng nhất (ưu tiên ngoài GK, chống spam).
  - `S`: Giữ vị trí áp sát mềm (Contain / Soft Press toward ball carrier).
  - `D`: Xoạc đứng tranh bóng (Standing Tackle có lunge, cooldown & stun ngắn đối thủ).
- An toàn chuyển đổi: `postSwitchGrace = 0.15s` (bỏ qua nhả phím sót sau khi vừa đổi người).

### 4. VẬT LÝ BÓNG, AI & MATCH LOOP
- `BallPhysics`: Dynamic `Rigidbody`, `ContinuousDynamic`, `Interpolate`, `rb.WakeUp()`
  trước mọi `AddForce`. Rê bóng bằng **Soft-Spring Dribble Anchor** (KHÔNG `SetParent`).
  Quản lý `kickImmunityTimer = 0.25s`, `lastKicker`, `intendedReceiver`, `groundDamping`
  khác `airDamping`, đồng bộ **Ground Shadow Blob** & `TrailRenderer`.
- `OutfieldAIBrain` (hợp nhất cho cả Đồng đội & Đối thủ): FSM gồm `HoldFormation`,
  `SupportCarrier`, `MakingForwardRun`, `PressBallCarrier`, `CoverAndMark`,
  `CarryAndDecide`, `RecoverStamina`. `TeamManager` phân vai **1 Primary Presser +
  1 Secondary Cover + 2 Zonal Markers** để chống bu đàn ong (Anti-Clumping).
- `GoalkeeperAI`: Khép góc theo phân giác trong vòng cấm, dự đoán giao điểm tia bóng
  với vạch vôi để bay người (`Dive`), bắt/đẩy bóng, giữ bóng `1.2s` rồi tự chuyền phân phối.
- `MatchManager`: FSM chặt chẽ `PreMatchCountdown → KickOff → Playing → GoalCelebration
  → ResetPositions → FullTime` (180 giây, chặn ghi bàn đúp, thống kê bàn thắng & cú sút,
  nút Rematch).

### 5. ART BIBLE, GAME FEEL & TỰ ĐỘNG HÓA SCENE
- Áp dụng `Palette.cs` (single-source hex colors), không dùng Default-Material hay Skybox
  xám. Cầu thủ ghép primitive có visor chỉ hướng mặt + nhún/nghiêng procedural.
- Cảm giác chơi: `CinemachineImpulseSource` khi sút căng/dội cột/ghi bàn, hit-stop `45ms`,
  banner `GOAL!` chạy bằng `unscaledDeltaTime`, AudioMixer (Master/SFX/Crowd/UI).
- Bắt buộc viết **`StrikeElevenSceneBuilder.cs`** (menu Editor 1-click) tự dựng toàn bộ
  Layers/Tags/Collision Matrix, `PhysicsMaterial`, sân, khung thành, bóng, 10 cầu thủ,
  Broadcast Camera CM3, HUD uGUI/TMP và nối 100% reference.

### 6. KIẾN TRÚC THƯ MỤC & TIÊU CHÍ NGHIỆM THU
- Đặt dưới `Assets/_Project/` (`Scripts/Config`, `Core`, `Ball`, `Player`, `AI`, `UI`,
  `Editor`, `Tests/EditMode`, `Tests/PlayMode`, `ScriptableObjects`, `Prefabs`, `Materials`,
  `Audio`, `Scenes`).
- Viết full code C# (không bỏ trống hàm), kèm EditMode/PlayMode tests và bảng kiểm
  Visual Scorecard 6 trục (≥ 3/5) + 0 Console Error + Player Build thành công.
```

---

## Chương 3 — Hệ sinh thái Công cụ, Plugins & Skills (`/find-skills`) theo Tiến trình

### 3.1. Trạng thái môi trường thực tế trên máy của bạn

| Thành phần | Trạng thái hiện tại | Đường dẫn / Ghi chú |
|---|---|---|
| **Workspace** | Đã hoàn tất full source + tests + Win64 build | `d:\game\antiCodeGame\StrikeElevenOnline` (kèm `Builds/StrikeElevenOnline.exe`) |
| **Unity Editor** | Đã cài sẵn **`6000.1.8f1`** | `D:\UnitySet\6000.1.8f1-x86_64` |
| **Unity Hub** | Đã cài sẵn | `D:\UnitySet\Unity Hub` |
| **Git & .NET** | Đã cài sẵn | `git.exe`, `dotnet.exe` trên `PATH` |
| **Official Unity Plugin** | **ĐÃ CÀI SẴN** (`antigravity-plugins-partners/plugin/unity`) | Chứa **35 official Unity skills** qua index `using-unity` |
| **Unity CLI (`unity`)** | Chưa cài trên `PATH` (tùy chọn) | Cài bằng PowerShell: `irm https://unity.com/install.ps1 \| iex` (cho phép agent điều khiển Editor live qua `unity-pipeline`) |

### 3.2. Danh mục Official Unity Skills (ĐÃ CÓ SẴN qua `using-unity`)

> **Không cần cài đặt thêm.** Các skill này đã nằm sẵn trong Antigravity Unity Plugin — chỉ cần gọi đúng theo từng giai đoạn:

| Skill (chính chủ Unity) | Vai trò trong dự án StrikeEleven Online | Giai đoạn |
|---|---|---|
| `new-unity-project` | Điều phối luồng tạo project URP 3D chuẩn, Git ignore, kiểm tra visual baseline và restore point | Giai đoạn 0–1 |
| `unity-cli` | Điều khiển Editor, cài module, build/test, quản lý project từ terminal | Xuyên suốt |
| `unity-package-management` | Cài/nâng cấp UPM packages an toàn (`com.unity.cinemachine`, `inputsystem`, `ugui`) — tránh sửa tay `manifest.json` | Giai đoạn 0–1 |
| `unity-pipeline` | Chạy builder script ngoài `Assets/` (`script run`), `[MethodReload]` sửa code nóng trong Play Mode, chụp `capture game_view`, `test run` | Giai đoạn 1–5 |
| `urp-postprocessing` | Thiết lập Volume URP (ACES Tonemapping, subtle Bloom, Color Adjustments) cho sân vận động sáng rõ | Giai đoạn 1 & 4 |
| `craft-game-floors` | Bộ chuẩn 13 tầng: Art Bible, Lighting, Camera Rigs CM3, Character Motion, Playable Loop, Game Feel, VFX, Audio, Shell, Visual Scorecard | Giai đoạn 1–5 |
| `fix-3d-physics-collisions` | Chẩn đoán xuyên lưới, `OnTriggerEnter` mất tín hiệu, Layer Collision Matrix, `ContinuousDynamic`, `WakeUp()` | Giai đoạn 2 & 5 |
| `ui` / `ui-ugui` | Dựng Canvas uGUI chuẩn, RectTransform co giãn 16:9/16:10, Power Bar & Full-Time modal | Giai đoạn 4 |
| `optimize-text-mesh-pro` | Cấu hình SDF font asset & fallback tiếng Việt sắc nét cho chữ `"GOAL!"`, tỷ số, đồng hồ | Giai đoạn 4 |
| `audio-setup-mixers` & `optimize-audio` | Phân nhóm AudioMixer (`Master`, `SFX`, `Crowd`, `UI`), nén âm thanh & 3D mono clip | Giai đoạn 4–5 |
| `build-multiplayer-game` | Kiến trúc mạng thật (NGO vs Unity Netcode / GhostObject), Sessions + Relay, Multiplayer Play Mode | Giai đoạn 6 |
| `build-live-game` | Backend UGS: đăng nhập ẩn danh/tài khoản, Cloud Save đội hình, Bảng xếp hạng Elo | Giai đoạn 6 |

### 3.3. Danh mục Community Skills đã kiểm chứng qua `/find-skills` (`npx skills find`)

> [!CAUTION]
> **Cảnh báo bảo mật (`LeaderboardCoup` — 12/2026):** Tháng 12/2026 đã xảy ra chiến dịch tấn công chuỗi cung ứng trên `skills.sh` với hàng nghìn skill giả mạo chèn script độc hại (nhắm cả từ khóa gamedev và Windows). **Ưu tiên tuyệt đối dùng bộ skill chính chủ Unity đã cài sẵn ở mục 3.2.** Nếu cài thêm community skill, chỉ chọn repo mã nguồn mở lớn, đã kiểm tra số sao GitHub, và **đọc kỹ file `SKILL.md` + thư mục scripts** trước khi chạy bất kỳ lệnh nào.

Các skill tùy chọn từ nguồn uy tín đã kiểm chứng **`gamedev-skills/awesome-gamedev-agent-skills`** (~17.6K GitHub stars):

| Skill | Lượt cài | Công dụng cho dự án | Lệnh cài đặt (tùy chọn) | Liên kết kiểm chứng |
|---|---:|---|---|---|
| `unity-csharp-scripting` | 31.4K | Mẫu lifecycle MonoBehaviour, tránh cấp phát GC trong `Update`/`FixedUpdate` | `npx skills add gamedev-skills/awesome-gamedev-agent-skills@unity-csharp-scripting -g` | [skills.sh](https://skills.sh/gamedev-skills/awesome-gamedev-agent-skills/unity-csharp-scripting) |
| `unity-animation` | 30.2K | Animator Blend Trees & Humanoid rigging khi thay Capsule ở Giai đoạn 6 | `npx skills add gamedev-skills/awesome-gamedev-agent-skills@unity-animation -g` | [skills.sh](https://skills.sh/gamedev-skills/awesome-gamedev-agent-skills/unity-animation) |
| `unity-input-system` | 30K | Thiết kế Action Maps, Hold/Release Interactions & composite binding `Z+D` | `npx skills add gamedev-skills/awesome-gamedev-agent-skills@unity-input-system -g` | [skills.sh](https://skills.sh/gamedev-skills/awesome-gamedev-agent-skills/unity-input-system) |
| `unity-scriptableobjects` | 30.5K | Kiến trúc Data-Driven (`PitchConfigSO`, `BallPhysicsConfigSO`, `PlayerStatsSO`) | `npx skills add gamedev-skills/awesome-gamedev-agent-skills@unity-scriptableobjects -g` | [skills.sh](https://skills.sh/gamedev-skills/awesome-gamedev-agent-skills/unity-scriptableobjects) |
| `unity-physics` | 29.7K | Best practices PhysX 3D, `ContinuousDynamic`, damping & trigger filtering | `npx skills add gamedev-skills/awesome-gamedev-agent-skills@unity-physics -g` | [skills.sh](https://skills.sh/gamedev-skills/awesome-gamedev-agent-skills/unity-physics) |
| `game-loop` | 9.5K | Thiết kế nhịp trận đấu, chuyển trạng thái và phản hồi vòng lặp | `npx skills add gamedev-skills/awesome-gamedev-agent-skills@game-loop -g` | [skills.sh](https://skills.sh/gamedev-skills/awesome-gamedev-agent-skills/game-loop) |
| `game-developer` | 7.8K | Tư duy tổng thể kiến trúc, vòng đời gameplay và tối ưu hiệu năng đa engine | `npx skills add jeffallan/claude-skills@game-developer -g` | [skills.sh](https://skills.sh/jeffallan/claude-skills/game-developer) |
| `unity` | 7K | Bộ quy ước triển khai Unity, tổ chức thư mục, scene & build pipeline | `npx skills add buruviqis88/agent-skills-kit@unity -g` | [skills.sh](https://skills.sh/buruviqis88/agent-skills-kit/unity) |
| `scenario-unity-architecture` | 1.3K | Mẫu thiết kế kiến trúc module/assembly (`asmdef`) & phân tách trách nhiệm trong Unity | `npx skills add scenario-labs/skills@scenario-unity-architecture -g` | [skills.sh](https://skills.sh/scenario-labs/skills/scenario-unity-architecture) |
| `game-development` | 1.1K | Thực hành kỹ thuật game dev cốt lõi, state machine & kiểm thử hồi quy | `npx skills add mindrally/skills@game-development -g` | [skills.sh](https://skills.sh/mindrally/skills/game-development) |

### 3.4. Công cụ ngoài & Nguồn tài nguyên 100% Miễn phí (CC0 / Open-Source)

| Công cụ / Nguồn | Giấy phép / Chi phí | Mục đích | Thời điểm dùng |
|---|---|---|---|
| **Visual Studio 2022 Community / VS Code + C# Dev Kit** | Miễn phí | Soạn code C#, debug breakpoint, IntelliSense Unity 6 | Xuyên suốt |
| **Git + Git LFS** (`git.exe` đã có) | Mã nguồn mở (miễn phí) | Quản lý phiên bản code & lưu binary `.fbx`, `.wav`, `.png` | Giai đoạn 0+ |
| **Blender** + plugin **Blender** (`antigravity-plugins-official/plugin/blender` — **đã cài sẵn**) | Mã nguồn mở (miễn phí) | Tự dựng/chỉnh sửa sân vận động, khung thành, lưới 3D, bóng và cầu thủ low-poly | Giai đoạn 6 |
| **Kenney.nl** & **Quaternius** | **CC0** (miễn phí, thương mại không cần ghi nguồn) | Kho model 3D low-poly stylized (nhân vật, sân thể thao, props) | Giai đoạn 6 |
| **Mixamo** | Miễn phí (cần tài khoản Adobe miễn phí) | Auto-rig & tải animation bóng đá (Idle, Run, Sprint, Kick, Tackle, Dive, Celebrate) | Giai đoạn 6 |
| **Poly Haven** & **Unity Asset Store (lọc Free)** | **CC0** / Free Assets | Texture mặt cỏ, HDRI bầu trời sân vận động, Starter Assets miễn phí | Giai đoạn 1 & 6 |
| **Audacity + Freesound.org (lọc CC0) + jsfxr** | Miễn phí / CC0 | Cắt ghép, tạo & chuẩn hóa SFX còi trọng tài, tiếng sút, cột dọc, khán đài | Giai đoạn 4–5 |
| **Google Fonts (Be Vietnam Pro / Montserrat)** | **OFL** (miễn phí) | Font tiếng Việt có dấu sắc nét để tạo TextMeshPro SDF Font Asset | Giai đoạn 4 |

### 3.5. Ma trận Tiến trình Từ Đầu đến Cuối (Phase 0 → Phase 6)

| Giai đoạn | Mục tiêu chính | Công cụ sử dụng | Skill kích hoạt | Đầu ra (Deliverables) | Cổng nghiệm thu (Gate) |
|---|---|---|---|---|---|
| **Phase 0** | Chuẩn bị môi trường, Git, IDE & CLI | Unity Hub, Unity `6000.1.8f1`, Git, `unity` CLI (tùy chọn), IDE | `unity-cli`, `new-unity-project` | Repo Git sạch + `.gitignore` Unity + dự án URP 3D rỗng | Mở được project, 0 lỗi Console |
| **Phase 1** | Cài package, Art Bible, Sân `48×30`, Khung thành & Broadcast Camera | Package Manager / Pipeline, Cinemachine 3, URP Volume | `unity-package-management`, `craft-game-floors`, `urp-postprocessing`, `unity-pipeline` | `Palette.cs`, `GameTypes.cs`, 4 `*ConfigSO`, `Match5v5.unity` có sân + camera CM3 | Restore point Git commit; camera bám mượt |
| **Phase 2** | Vật lý bóng (Magnus), Di chuyển, Sprint/Stamina & Bộ chiêu thức FC Online | PhysX 3D, ScriptableObjects, `TrailRenderer` | `fix-3d-physics-collisions`, `unity-physics`*, `unity-scriptableobjects`* | `BallPhysics.cs`, `PlayerMotor.cs`, `BallActions.cs`, `PlayerAgent.cs` | Sút `Z+D` cong đúng góc xa; không xuyên lưới; không tự hút lại bóng |
| **Phase 3** | Multi-Player `Q` Switch, AI hợp nhất & Thủ môn | New Input System, FSM, Team Role Arbitration | `unity-input-system`*, `unity-csharp-scripting`* | `PlayerInputBrain.cs`, `TeamManager.cs`, `OutfieldAIBrain.cs`, `GoalkeeperAI.cs` | 5v5 chạy mượt, không bu bóng, GK bắt & phát bóng lại |
| **Phase 4** | Match Loop, HUD uGUI/TMP, Scene Builder, Game Feel & SFX | uGUI + TMP, Cinemachine Impulse, AudioMixer | `ui`, `ui-ugui`, `optimize-text-mesh-pro`, `audio-setup-mixers`, `craft-game-floors`, `game-loop`* | `GoalTrigger.cs`, `BroadcastCameraTarget.cs`, `MatchManager.cs`, `MatchHUD.cs`, `StrikeElevenSceneBuilder.cs` | Chơi trọn trận 3 phút, ghi bàn đúng 1 lần, bấm Rematch reset sạch |
| **Phase 5** | Automated Tests, Visual Scorecard & Build Proof | Unity Test Runner, `unity-pipeline`, Unity Build | `craft-game-floors`, `unity-cli`, `optimize-audio` | EditMode/PlayMode Tests, báo cáo Visual Scorecard, file `StrikeEleven.exe` | Test pass 100%, 6/6 trục ≥ 3/5, 0 Console Error, build `.exe` > 0 MB |
| **Phase 6** | Đồ họa 3D thật, Online Multiplayer & Live Services | Blender, Kenney/Quaternius (CC0), Mixamo, NGO/Unity Netcode, UGS Free Tier | `unity-animation`*, `build-multiplayer-game`, `build-live-game` | Nhân vật có rig, trận PvP qua Relay/Dedicated, tài khoản & BXH Elo | Kiểm thử 2 tiến trình MPPM có giả lập lag |

*(Các skill có dấu `*` là community skill tùy chọn từ `gamedev-skills/awesome-gamedev-agent-skills`.)*

---

## Chương 4 — Kiến trúc Hệ thống, Quy ước Sân & Cấu trúc Thư mục

### 4.1. Sơ đồ kiến trúc dữ liệu & điều khiển (Data-Driven Brain/Motor)

```mermaid
flowchart LR
    subgraph Brains ["Bộ Não (IPlayerBrain)"]
        PIB["PlayerInputBrain\n(New Input System)"]
        OAI["OutfieldAIBrain\n(FSM Đồng đội & Đối thủ)"]
        GK["GoalkeeperAI\n(Khép góc / Dive / Phát bóng)"]
    end

    subgraph Configs ["Cấu hình ScriptableObject"]
        PC["PitchConfigSO"]
        BC["BallPhysicsConfigSO"]
        PS["PlayerStatsSO"]
        MR["MatchRulesSO"]
    end

    subgraph Body ["Cơ Thể (PlayerAgent)"]
        PM["PlayerMotor\n(Move / Sprint / Tackle / Anim)"]
        BA["BallActions\n(S / W / D / Z+D / Tackle / Q)"]
    end

    subgraph World ["Thế Giới & Điều Phối"]
        BP["BallPhysics\n(Soft-Spring / Magnus / Shadow)"]
        TM["TeamManager\n(Switch Q / Anti-Clumping / Ring)"]
        MM["MatchManager\n(FSM / Timer / Score / Reset)"]
        CAM["BroadcastCameraTarget\n(Cinemachine 3 Follow)"]
        HUD["MatchHUD\n(Score / Power / Goal / FullTime)"]
    end

    PIB --> PM & BA
    OAI --> PM & BA
    GK --> PM & BA
    Configs -.-> PM & BA & BP & OAI & GK & MM
    BA <--> BP
    PM <--> BP
    TM --> PIB & OAI & GK
    BP --> MM & CAM
    MM --> TM & HUD
    PIB --> HUD
```

### 4.2. Sơ đồ trạng thái `MatchManager` & `OutfieldAIBrain`

```mermaid
stateDiagram-v2
    [*] --> PreMatchCountdown
    PreMatchCountdown --> KickOff : Hết 2.5s
    KickOff --> Playing : Bóng được chạm hoặc hết 0.2s
    Playing --> GoalCelebration : Ball vào GoalTrigger
    GoalCelebration --> ResetPositions : Hết 2.8s
    ResetPositions --> KickOff : Còn thời gian trận
    Playing --> FullTime : MatchTimer = 0
    GoalCelebration --> FullTime : MatchTimer = 0 sau ăn mừng
    FullTime --> PreMatchCountdown : Bấm Chơi lại (Rematch)
```

```mermaid
stateDiagram-v2
    [*] --> HoldFormation
    HoldFormation --> CarryAndDecide : Giữ bóng
    HoldFormation --> SupportCarrier : Đồng đội giữ bóng
    HoldFormation --> MakingForwardRun : Nhận lệnh Q chạy chỗ
    HoldFormation --> PressBallCarrier : Được gán vai Primary Presser
    HoldFormation --> CoverAndMark : Được gán vai Cover/Zonal
    SupportCarrier --> MakingForwardRun : Nhận lệnh Q
    MakingForwardRun --> CarryAndDecide : Nhận được bóng
    MakingForwardRun --> HoldFormation : Hết 3.0s hoặc mất bóng
    PressBallCarrier --> CarryAndDecide : Cướp được bóng
    CoverAndMark --> PressBallCarrier : Đổi vai gần bóng nhất
    CarryAndDecide --> HoldFormation : Đã chuyền / sút / bị cướp
    HoldFormation --> RecoverStamina : Stamina cạn < 15%
    RecoverStamina --> HoldFormation : Stamina hồi > 35%
```

### 4.3. Cấu trúc thư mục chuẩn dưới `Assets/_Project/`

```text
Assets/_Project/
├── Audio/                      # (Tùy chọn) AudioMixer / clip Freesound CC0 thay thế procedural SFX
├── Materials/                  # URP Lit Materials sinh từ Palette.cs + *.asset (Ball/Pitch/Net PhysicsMaterial) + Ball_Pattern.png + GoalNet_Grid.png + MatchPostProfile.asset
├── Models/                     # 5 Blender 5.3.1 FBX: SoccerBall_32Panel, GoalFrame_3D, StylizedPlayer_3D, StadiumStand_Canopy, FloodlightTower_3D
├── Prefabs/                    # Ball.prefab, Player_Home.prefab, Player_Away.prefab
├── Scenes/
│   └── Match5v5.unity          # Scene chính 5v5 Vertical Slice + Stadium + NGO 2.14.0
├── ScriptableObjects/          # PitchConfig.asset, BallPhysicsConfig.asset, PlayerStats.asset, MatchRules.asset
├── Scripts/
│   ├── AI/
│   │   ├── GoalkeeperAI.cs
│   │   └── OutfieldAIBrain.cs
│   ├── Ball/
│   │   └── BallPhysics.cs
│   ├── Config/
│   │   ├── BallPhysicsConfigSO.cs
│   │   ├── MatchRulesSO.cs
│   │   ├── PitchConfigSO.cs
│   │   └── PlayerStatsSO.cs
│   ├── Core/
│   │   ├── BroadcastCameraTarget.cs
│   │   ├── Contracts.cs
│   │   ├── CrowdCelebrator.cs
│   │   ├── GameTypes.cs
│   │   ├── GoalReplayRecorder.cs
│   │   ├── GoalTrigger.cs
│   │   ├── LocalCareerProfile.cs
│   │   ├── MatchManager.cs
│   │   ├── Palette.cs
│   │   ├── ProceduralSfxFactory.cs
│   │   └── TeamManager.cs
│   ├── Editor/
│   │   ├── StrikeElevenBuildTool.cs
│   │   └── StrikeElevenSceneBuilder.cs
│   ├── Networking/
│   │   ├── NetworkInputBrain.cs
│   │   ├── NetworkMatchBridge.cs
│   │   ├── NetworkPlayerInput.cs
│   │   └── OnlineSessionController.cs
│   ├── Player/
│   │   ├── ArticulatedPlayerAnimator.cs
│   │   ├── BallActions.cs
│   │   ├── PlayerAgent.cs
│   │   ├── PlayerInputBrain.cs
│   │   └── PlayerMotor.cs
│   └── UI/
│       ├── MatchHUD.cs
│       └── MatchRadarHUD.cs
└── Tests/
    ├── EditMode/               # 22/22 EditMode tests (Magnus, pass scoring, Lob/Q+W, replay, profile, NGO input, 8 SFX)
    └── PlayMode/               # 9/9 PlayMode tests (scene, goal lock, kick immunity, GK clear, rematch, stadium, pause, NGO Host, polish)
```

### 4.4. Quy ước Sân, Đội hình `1-1-2-1`, Phím điều khiển & Physics Matrix

#### Thông số sân (`48m × 30m`) & Tọa độ đội hình Kick-off

| Vị trí (`PlayerRole`) | Số lượng | Tọa độ **Đội Xanh (Home, tấn công `+X`)** | Tọa độ **Đội Đỏ (Away, tấn công `-X`)** | Vai trò chiến thuật |
|---|---:|---|---|---|
| `Goalkeeper` | 1 | `(-22.2, 0, 0)` | `(+22.2, 0, 0)` | Khép góc trong vòng cấm `7.5 × 14m` |
| `Defender` | 1 | `(-14.5, 0, 0)` | `(+14.5, 0, 0)` | Chốt chặn trước vòng cấm, lùi cover |
| `MidfielderLeft` | 1 | `(-6.5, 0, +7.2)` | `(+6.5, 0, -7.2)` | Kéo biên trái, xâm nhập góc xa |
| `MidfielderRight` | 1 | `(-6.5, 0, -7.2)` | `(+6.5, 0, +7.2)` | Kéo biên phải, xâm nhập góc xa |
| `Forward` | 1 | `(-1.6, 0, 0)` | `(+2.6, 0, 0)` | Đứng giao bóng giữa sân / mũi nhọn |

#### Ma trận phím điều khiển (Chuẩn FC Online — New Input System, có nút đổi `ARROWS ↔ WASD` ngay trong Title/Pause Menu)

| Phím (Chế độ Arrows mặc định) | Phím (Chế độ WASD) | Khi đang cầm bóng (Offense) | Khi không cầm bóng (Defense) |
|---|---|---|---|
| `Arrows` | `WASD` | Di chuyển 8 hướng, tự rê bóng trước chân | Di chuyển kèm người 8 hướng |
| `E` / `Left Shift` | `Left Shift` | Chạy nước rút (Sprint, tốn Stamina) | Bứt tốc đuổi bóng / áp sát |
| `C` | `O` | Che bóng / giữ nhịp (Jockey) | Kèm mặt bóng (Jockey strafe) |
| `Q` | `Q` | Ra lệnh đồng đội phía trước băng lên chạy chỗ | Đổi sang cầu thủ gần bóng nhất (ưu tiên ngoài GK) |
| `A` (giữ & thả) | `U` (giữ & thả) | Tạt cánh / Chuyền bổng (Lob Pass) | *(Phá bóng khi tranh chấp)* |
| `S` (giữ & thả) | `J` (giữ & thả) | Chuyền sệt thông minh (chấm điểm đồng đội) | Áp sát mềm giữ cự ly (Contain / Soft Press) |
| `W` (giữ & thả) | `I` (giữ & thả) | Chọc khe đón đầu theo vận tốc đồng đội | Hỗ trợ bọc lót hướng đường chuyền |
| `Q + W` (giữ & thả) | `Q + I` (giữ & thả) | Chọc khe bổng (Lofted Through Ball) | — |
| `D` (giữ & thả) | `K` (giữ & thả) | Sút thường uy lực (Power Bar đáy + trên đầu) | Xoạc đứng tranh bóng (Standing Tackle) |
| `Z + D` (giữ & thả) | `L + K` (giữ & thả) | Sút cứa lòng (Finesse) — Magnus xoáy vào góc xa | — |
| `ESC` | `ESC` | Tạm dừng / mở Pause Menu (`Resume`, `Rematch`, `Controls`, `Sound`, `Main Menu`) | — |
| `Space` / `Enter` | `Space` / `Enter` | Bỏ qua nhanh Replay bàn thắng | — |

#### Layers, Tags & Collision Matrix

| Layer Index | Tên Layer | Va chạm với | Mục đích |
|---:|---|---|---|
| `6` | `Pitch` | `Ball`, `Player` | Mặt cỏ (`Y = 0`), phát hiện bóng chạm đất |
| `7` | `Ball` | `Pitch`, `Player`, `GoalNet`, `GoalTrigger`, `Boundary` | Bóng vật lý (`ContinuousDynamic`) |
| `8` | `Player` | `Pitch`, `Ball`, `Player`, `Boundary` | Thân cầu thủ (`CapsuleCollider`) |
| `9` | `GoalNet` | `Ball`, `Player` | Cột dọc, xà ngang, lưới sau/bên dày `0.35m` |
| `10` | `GoalTrigger` | **Chỉ `Ball`** | Trigger kiểm tra bàn thắng đặt sâu sau vạch vôi |
| `11` | `Boundary` | `Ball`, `Player` | Tường vô hình `ArcadeWalls` giữ nhịp trận 5v5 |

**Tags cần có:** `Ball`, `PlayerHome`, `PlayerAway`, `GoalHome`, `GoalAway`.  
**`PhysicsMaterial` cho Bóng (`BallPhysicsMat.asset`):** `dynamicFriction = 0.25`, `staticFriction = 0.20`, `bounciness = 0.62`, `frictionCombine = Average`, `bounceCombine = Maximum`.  
**`PhysicsMaterial` cho Lưới (`NetPhysicsMat.asset`):** `dynamicFriction = 0.6`, `staticFriction = 0.6`, `bounciness = 0.12` (giảm nảy văng ra ngoài khi sút căng).  
**`PhysicsMaterial` cho Mặt cỏ (`PitchPhysicsMat.asset`):** `dynamicFriction = 0.45`, `staticFriction = 0.40`, `bounciness = 0.15`.
*(Lưu ý Unity 6: dùng đuôi `.asset` thay vì `.physicsMaterial` để tránh cảnh báo `CreateAsset()` khi tạo asset từ script.)*

---
## Chương 5 — Tiến trình Triển khai Chi tiết & Full Code C# (Giai đoạn 0 → 4)

> **Quy tắc Unity 6 bắt buộc áp dụng xuyên suốt mọi file code dưới đây:**
> - Vật lý: `linearVelocity`, `linearDamping`, `angularDamping`, `PhysicsMaterial`.
> - Camera: `using Unity.Cinemachine;`, `CinemachineCamera`, `CinemachineFollow`, `CinemachineRotationComposer`, `CinemachineImpulseSource/Listener`.
> - Input: `using UnityEngine.InputSystem;` (không dùng `Input.GetKey`/`Input.GetAxis`).
> - Tìm object: `FindFirstObjectByType` (không dùng `FindObjectOfType`).
> - Material URP: `Shader.Find("Universal Render Pipeline/Lit")`.

---

### [x] Giai đoạn 0 — Chuẩn bị Môi trường, Git & Khởi tạo Project URP 3D

#### Bước 0.1 — Tùy chọn cài `unity` CLI (nếu muốn Agent điều khiển Editor live)
```powershell
# Chạy trên PowerShell (mở shell mới sau khi cài để nhận PATH)
irm https://unity.com/install.ps1 | iex
unity --version
```

#### Bước 0.2 — Tạo Unity 6 Project (chọn 1 trong 2 cách)

**Cách A — Qua Unity Hub (dễ nhất):**
1. Mở `D:\UnitySet\Unity Hub\Unity Hub.exe`.
2. Chọn **Projects → New project**.
3. Chọn Editor **`6000.1.8f1`** → Template **Universal 3D (URP)**.
4. Đặt tên: `StrikeElevenOnline`, Location: `d:\game\antiCodeGame` (sẽ tạo thư mục `d:\game\antiCodeGame\StrikeElevenOnline` — hoặc chọn thẳng vào workspace nếu muốn).
5. Nhấn **Create project**.

**Cách B — Qua `unity` CLI (tự động hóa):**
```powershell
unity auth status --format json
unity license status --format json
# Sau khi đã đăng nhập & accept terms:
unity projects create "StrikeElevenOnline" `
  --output-dir "d:\game\antiCodeGame" `
  --editor-version "6000.1.8f1" `
  --template 3d `
  --format json
```

#### Bước 0.3 — Cài UPM Packages cần thiết
- **Trong Unity Editor (`Window → Package Manager → Unity Registry`):**
  1. `Cinemachine` (`com.unity.cinemachine`, bản **3.x**, VD `3.1.x`)
  2. `Input System` (`com.unity.inputsystem` — template URP 6 thường đã cài sẵn)
  3. `Unity UI (uGUI)` (`com.unity.ugui` — đã tích hợp TextMeshPro)
  4. `Test Framework` (`com.unity.test-framework`)
- **Kiểm tra Player Settings:** `Edit → Project Settings → Player → Other Settings → Active Input Handling` đặt là **`Input System Package (New)`**.
- **Nhập TMP Essentials:** `Window → TextMeshPro → Import TMP Essential Resources` (bắt buộc để chữ TMP không bị lỗi hồng/rỗng).
- **Nếu dùng `unity-pipeline`:** chạy `unity pipeline install --project-path "<project-path>"` (lưu ý **không** sửa tay `Packages/manifest.json`).

#### Bước 0.4 — Tạo Restore Point với Git
Tạo file `.gitignore` chuẩn Unity ở gốc project (loại trừ `Library/`, `Temp/`, `obj/`, `Logs/`, `Build/`, `Builds/`, `UserSettings/`, `Assets/Captures/`):
```powershell
git init
git add .gitignore Assets Packages ProjectSettings
git status   # Đảm bảo Library/ Temp/ obj/ Build/ KHÔNG bị stage
git commit -m "chore: initial Unity 6 URP project with packages"
```

---

### [x] Giai đoạn 1 — Thiết lập Sân cỏ 3D, Art Bible, Broadcast Camera & Data Configs

#### Bước 1.1 — Hướng dẫn dựng Scene thủ công (nếu không dùng Scene Builder)
1. **Layers (`Edit → Project Settings → Tags and Layers`):** Tạo các Layer `6: Pitch`, `7: Ball`, `8: Player`, `9: GoalNet`, `10: GoalTrigger`, `11: Boundary`.
2. **Tags:** Tạo `Ball`, `PlayerHome`, `PlayerAway`, `GoalHome`, `GoalAway`.
3. **Layer Collision Matrix (`Edit → Project Settings → Physics`):** Tắt va chạm của `GoalTrigger` với mọi Layer **ngoại trừ** `Ball`.
4. **Sân cỏ (`48m × 30m`):** Đặt `Pitch` ở `(0, 0, 0)` mặt trên đúng `Y = 0` (`BoxCollider` dày `1m`, tâm `Y = -0.5f`). Phủ vật liệu sọc cỏ xen kẽ `#2D7A3E` và `#246632`. Kẻ vạch vôi (`#F4F6F0`) cao `Y = 0.015f` không gắn collider.
5. **Khung thành (`5.2m × 2.2m × 2.0m`):** Đặt ở `X = -24` (Home/Blue) và `X = +24` (Away/Red). Cột dọc, xà ngang, lưới sau/trên/bên dùng `BoxCollider` dày `0.35m` (Layer `GoalNet`, `NetPhysics.physicsMaterial`) để bóng tốc độ `31 m/s` không xuyên lưới.
6. **`GoalTrigger`:** `BoxCollider` đặt **lùi sâu sau vạch vôi** (`size = (1.8, 2.1, 4.9)`, tâm `|X| = 24 + 0.18 + 0.9 = 25.08`, `Is Trigger = true`, Layer `GoalTrigger`). Gắn `GoalTrigger.cs`.
7. **Tường biên `ArcadeWalls`:** 4 `BoxCollider` vô hình bao quanh `X = ±24.25` (trừ khoảng miệng khung thành!) và `Z = ±15.25`, cao `6m`, Layer `Boundary`.
8. **Broadcast Camera (Cinemachine 3):**
   - `Main Camera` gắn `CinemachineBrain`, `Projection = Perspective`, **`FOV = 34`**.
   - Tạo `BroadcastCam` gắn `CinemachineCamera`: `TrackingTarget` & `LookAtTarget` trỏ vào object **`CameraTargetProxy`** (gắn `BroadcastCameraTarget.cs`).
   - Thêm `CinemachineFollow` (`FollowOffset = (0, 18, -22)`, `TrackerSettings.BindingMode = WorldSpace`, `PositionDamping = (0.6, 0.4, 0.8)`).
   - Thêm `CinemachineRotationComposer` (`Damping = (0.5, 0.5)`).
   - Thêm `CinemachineImpulseListener` để nhận rung chấn từ `MatchManager`.
9. *(Khuyên dùng)* **Tự động hóa 100% các bước 1–8 bằng `StrikeElevenSceneBuilder.cs`** ở cuối Giai đoạn 4 — chỉ 1 click menu `StrikeEleven → Build 5v5 Vertical Slice Scene`.

#### Bước 1.2 — `Assets/_Project/Scripts/Core/Palette.cs`
```csharp
using UnityEngine;

namespace StrikeEleven.Core
{
    /// <summary>
    /// Art Bible (3 dòng) — StrikeEleven Online:
    /// 1. Style: Stylized Broadcast 3D sạch sẽ, hình khối tối giản sắc nét, đọc rõ từ góc máy truyền hình.
    /// 2. Palette: Sân xanh ngọc bích kẻ sọc đậm/nhạt, đội Xanh Royal vs Đỏ Crimson, vòng active Cyan neon.
    /// 3. Mood: Chiều nắng vàng ấm chiếu xiên từ khán đài, bóng đổ xanh lạnh mềm tạo chiều sâu sân.
    /// </summary>
    public static class Palette
    {
        public static readonly Color TurfLight = Hex("#2D7A3E");
        public static readonly Color TurfDark = Hex("#246632");
        public static readonly Color SurroundGrass = Hex("#1A4B26");
        public static readonly Color ChalkWhite = Hex("#F4F6F0");

        public static readonly Color HomePrimary = Hex("#1E6BFF");
        public static readonly Color HomeSecondary = Hex("#0D2F7A");
        public static readonly Color HomeGk = Hex("#F5B700");

        public static readonly Color AwayPrimary = Hex("#E83B3B");
        public static readonly Color AwaySecondary = Hex("#6D1515");
        public static readonly Color AwayGk = Hex("#00C2A8");

        public static readonly Color SkinTone = Hex("#E8BE9E");
        public static readonly Color DarkHair = Hex("#1C1F26");
        public static readonly Color VisorGlow = Hex("#FFF4CC");

        public static readonly Color BallWhite = Hex("#F8FAFC");
        public static readonly Color ShadowBlob = new Color(0.04f, 0.08f, 0.05f, 0.45f);
        public static readonly Color ActiveRing = Hex("#29F0FF");
        public static readonly Color RunIndicator = Hex("#FFD447");

        public static readonly Color GoalPost = Hex("#E8EEF2");
        public static readonly Color GoalNet = new Color(0.92f, 0.96f, 0.98f, 0.55f);

        public static readonly Color SunWarm = Hex("#FFF1D6");
        public static readonly Color SkyHorizon = Hex("#8EC5FC");
        public static readonly Color FogCool = Hex("#A9CBE8");

        public static readonly Color HudPanel = new Color(0.06f, 0.09f, 0.14f, 0.86f);
        public static readonly Color HudBorder = Hex("#2B3B54");
        public static readonly Color HudText = Hex("#F4F7FB");
        public static readonly Color PowerLow = Hex("#22C55E");
        public static readonly Color PowerMid = Hex("#F59E0B");
        public static readonly Color PowerHigh = Hex("#EF4444");
        public static readonly Color AccentGold = Hex("#FFC83D");

        private static Color Hex(string hex)
        {
            return ColorUtility.TryParseHtmlString(hex, out Color color) ? color : Color.magenta;
        }
    }
}
```

#### Bước 1.3 — `Assets/_Project/Scripts/Core/GameTypes.cs`
```csharp
using StrikeEleven.Player;
using UnityEngine;

namespace StrikeEleven.Core
{
    public enum TeamSide
    {
        Home = 0, // Đội Xanh (người chơi) — tấn công về +X
        Away = 1  // Đội Đỏ (AI) — tấn công về -X
    }

    public enum PlayerRole
    {
        Goalkeeper = 0,
        Defender = 1,
        MidfielderLeft = 2,
        MidfielderRight = 3,
        Forward = 4
    }

    public enum MatchState
    {
        PreMatchCountdown = 0,
        KickOff = 1,
        Playing = 2,
        GoalCelebration = 3,
        ResetPositions = 4,
        FullTime = 5
    }

    public enum KickType
    {
        GroundPass = 0,
        ThroughBall = 1,
        PowerShot = 2,
        FinesseShot = 3,
        GkClear = 4,
        TackleDeflect = 5
    }

    public enum PitchBoundsMode
    {
        ArcadeWalls = 0,  // Mặc định 5v5: tường vô hình nảy nhẹ giữ nhịp độ cao
        QuickOutReset = 1 // Đưa bóng nhanh vào giữa sân gần biên sau 1 giây
    }

    public enum DefensiveAssignment
    {
        None = 0,
        PrimaryPresser = 1,
        SecondaryCover = 2,
        ZonalMarker = 3
    }

    public struct PlayerCommand
    {
        public Vector2 MoveInput;       // X = trục X sân, Y = trục Z sân
        public bool SprintHeld;
        public bool ContainHeld;
        public bool SwitchOrRunPressed; // Q
        public bool TacklePressed;      // D (khi không giữ bóng)
    }

    public interface IPlayerBrain
    {
        void Bind(PlayerAgent agent);
        void OnActivated();
        void OnDeactivated();
        void Tick(float deltaTime);
        void ResetState();
        bool IsHumanControlled { get; }
        float ChargeNormalized { get; }
        bool IsCharging { get; }
        bool IsFinesseModifierHeld { get; }
    }
}
```

#### Bước 1.4 — `Assets/_Project/Scripts/Config/PitchConfigSO.cs`
```csharp
using StrikeEleven.Core;
using UnityEngine;

namespace StrikeEleven.Config
{
    [CreateAssetMenu(fileName = "PitchConfig", menuName = "StrikeEleven/Config/Pitch Config")]
    public class PitchConfigSO : ScriptableObject
    {
        [Header("Kích thước sân (48m x 30m)")]
        public float HalfLength = 24f;
        public float HalfWidth = 15f;
        public float CenterCircleRadius = 4.5f;

        [Header("Khung thành")]
        public float GoalWidth = 5.2f;
        public float GoalHeight = 2.2f;
        public float GoalDepth = 2.0f;
        public float PostThickness = 0.22f;
        public float NetWallThickness = 0.35f;

        [Header("Vòng cấm")]
        public float PenaltyBoxLength = 7.5f;
        public float PenaltyBoxWidth = 14f;

        [Header("Luật biên sân")]
        public PitchBoundsMode BoundsMode = PitchBoundsMode.ArcadeWalls;
        public float OutResetDelay = 1.0f;

        public int GetAttackDirectionX(TeamSide team)
        {
            return team == TeamSide.Home ? 1 : -1;
        }

        public Vector3 GetDefendedGoalCenter(TeamSide defendingTeam)
        {
            float x = defendingTeam == TeamSide.Home ? -HalfLength : HalfLength;
            return new Vector3(x, 0f, 0f);
        }

        public Vector3 GetTargetGoalCenter(TeamSide attackingTeam)
        {
            float x = attackingTeam == TeamSide.Home ? HalfLength : -HalfLength;
            return new Vector3(x, 0f, 0f);
        }

        public Vector3 ClampToPitch(Vector3 pos, float margin = 0.6f)
        {
            pos.x = Mathf.Clamp(pos.x, -HalfLength + margin, HalfLength - margin);
            pos.z = Mathf.Clamp(pos.z, -HalfWidth + margin, HalfWidth - margin);
            return pos;
        }

        public Vector3 ClampToPenaltyBox(Vector3 pos, TeamSide defendingTeam, float margin = 0.55f)
        {
            float halfBoxZ = PenaltyBoxWidth * 0.5f - margin;
            pos.z = Mathf.Clamp(pos.z, -halfBoxZ, halfBoxZ);

            if (defendingTeam == TeamSide.Home)
            {
                pos.x = Mathf.Clamp(pos.x, -HalfLength + margin, -HalfLength + PenaltyBoxLength - margin);
            }
            else
            {
                pos.x = Mathf.Clamp(pos.x, HalfLength - PenaltyBoxLength + margin, HalfLength - margin);
            }
            return pos;
        }

        public Vector3 GetKickoffPosition(TeamSide team, PlayerRole role)
        {
            float dir = GetAttackDirectionX(team);
            float zFlip = team == TeamSide.Home ? 1f : -1f;

            return role switch
            {
                PlayerRole.Goalkeeper => new Vector3(-dir * (HalfLength - 1.8f), 0f, 0f),
                PlayerRole.Defender => new Vector3(-dir * 14.5f, 0f, 0f),
                PlayerRole.MidfielderLeft => new Vector3(-dir * 6.5f, 0f, 7.2f * zFlip),
                PlayerRole.MidfielderRight => new Vector3(-dir * 6.5f, 0f, -7.2f * zFlip),
                PlayerRole.Forward => team == TeamSide.Home ? new Vector3(-1.6f, 0f, 0f) : new Vector3(2.8f, 0f, 0f),
                _ => Vector3.zero
            };
        }
    }
}
```

#### Bước 1.5 — `Assets/_Project/Scripts/Config/BallPhysicsConfigSO.cs`
```csharp
using UnityEngine;

namespace StrikeEleven.Config
{
    [CreateAssetMenu(fileName = "BallPhysicsConfig", menuName = "StrikeEleven/Config/Ball Physics Config")]
    public class BallPhysicsConfigSO : ScriptableObject
    {
        [Header("Thuộc tính bóng")]
        public float Radius = 0.22f; // Phóng nhẹ để đọc rõ trên góc Broadcast
        public float Mass = 0.45f;
        public float GroundDamping = 1.35f;
        public float AirDamping = 0.28f;
        public float AngularDamping = 1.1f;
        public float GroundCheckHeight = 0.30f;

        [Header("Hiệu ứng Magnus & Giới hạn")]
        public float MagnusCoefficient = 0.085f;
        public float MaxSpeed = 32f;
        public float MaxSpinRadPerSec = 28f;

        [Header("Soft-Spring Dribble Anchor")]
        public float DribbleOffsetForward = 0.85f;
        public float DribbleSpringStiffness = 58f;
        public float DribbleSpringDamping = 9.5f;
        public float DribbleMaxStretch = 2.1f;

        [Header("Possession Lockout")]
        public float KickImmunitySeconds = 0.25f;
        public float TackleStealImmunitySeconds = 0.35f;

        [Header("Tốc độ Chuyền / Chọc khe / Sút")]
        public float MinPassSpeed = 10.5f;
        public float MaxPassSpeed = 20.5f;
        public float MinThroughSpeed = 12.5f;
        public float MaxThroughSpeed = 23.5f;
        public float MinShotSpeed = 18.5f;
        public float MaxShotSpeed = 31.0f;
        public float FinesseSpeedMultiplier = 0.89f;
        public float FinesseSpinRadPerSec = 22.0f;

        [Header("Hiệu ứng hình ảnh")]
        public float TrailMinSpeed = 13.5f;
    }
}
```

#### Bước 1.6 — `Assets/_Project/Scripts/Config/PlayerStatsSO.cs`
```csharp
using UnityEngine;

namespace StrikeEleven.Config
{
    [CreateAssetMenu(fileName = "PlayerStats", menuName = "StrikeEleven/Config/Player Stats")]
    public class PlayerStatsSO : ScriptableObject
    {
        [Header("Di chuyển & Xoay người")]
        public float MoveSpeed = 6.2f;
        public float SprintSpeed = 8.9f;
        public float CarrySpeedMultiplier = 0.91f;
        public float Acceleration = 28f;
        public float Deceleration = 24f;
        public float TurnSpeedDeg = 760f;

        [Header("Thể lực (Stamina)")]
        public float MaxStamina = 100f;
        public float SprintDrainPerSec = 25f;
        public float RegenPerSec = 16f;
        public float ExhaustedRecoverThreshold = 22f;

        [Header("Tranh chấp & Giữ bóng")]
        public float TackleSpeed = 12.5f;
        public float TackleDuration = 0.28f;
        public float TackleCooldown = 0.85f;
        public float TackleRadius = 1.4f;
        public float StunDuration = 0.55f;
        public float DribblePickupRadius = 1.15f;
        public float ControlMaxBallHeight = 1.65f;

        [Header("Power Bar & Chuyển người")]
        public float MaxChargeTime = 0.85f;
        public float PostSwitchGraceSeconds = 0.15f;

        [Header("Thủ môn (GK)")]
        public float GkMoveSpeed = 6.6f;
        public float GkDiveImpulse = 11.8f;
        public float GkDiveCooldown = 1.05f;
        public float GkCatchRadius = 1.5f;
        public float GkHoldDuration = 1.2f;
    }
}
```

#### Bước 1.7 — `Assets/_Project/Scripts/Config/MatchRulesSO.cs`
```csharp
using UnityEngine;

namespace StrikeEleven.Config
{
    [CreateAssetMenu(fileName = "MatchRules", menuName = "StrikeEleven/Config/Match Rules")]
    public class MatchRulesSO : ScriptableObject
    {
        public float MatchDurationSeconds = 180f;
        public float CountdownSeconds = 2.5f;
        public float GoalCelebrationSeconds = 2.8f;

        [Header("Game Feel")]
        public float HitStopSeconds = 0.045f;
        public float HitStopTimeScale = 0.12f;
        public float HeavyShotImpulse = 0.35f;
        public float GoalImpulse = 0.85f;
        public float PostHitImpulse = 0.45f;
    }
}
```

---

### [x] Giai đoạn 2 — Core Physics, Di chuyển & Bộ chiêu thức FC Online

#### Bước 2.1 — `Assets/_Project/Scripts/Ball/BallPhysics.cs`
> Chú ý: **Không** bao giờ gọi `transform.SetParent` bóng vào cầu thủ. Bóng luôn là `Rigidbody` Dynamic, `ContinuousDynamic`, kéo theo chân bằng **Soft-Spring Dribble Anchor** và áp lực xoáy Magnus $\vec{F} = k \cdot (\vec{\omega} \times \vec{v})$ trong `FixedUpdate`.

```csharp
using System;
using StrikeEleven.Config;
using StrikeEleven.Core;
using StrikeEleven.Player;
using UnityEngine;

namespace StrikeEleven.Ball
{
    [RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
    public class BallPhysics : MonoBehaviour
    {
        [SerializeField] private BallPhysicsConfigSO _config;
        [SerializeField] private PitchConfigSO _pitch;
        [SerializeField] private Transform _groundShadowBlob;
        [SerializeField] private TrailRenderer _trail;

        private Rigidbody _rb;
        private SphereCollider _collider;
        private float _kickImmunityTimer;
        private float _outOfBoundsTimer;
        private Vector3 _lastValidPitchPos;

        public PlayerAgent CurrentOwner { get; private set; }
        public PlayerAgent LastKicker { get; private set; }
        public PlayerAgent IntendedReceiver { get; private set; }
        public Rigidbody Body => _rb;
        public BallPhysicsConfigSO Config => _config;
        public bool HasOwner => CurrentOwner != null;
        public bool IsAirborne => transform.position.y > (_config != null ? _config.GroundCheckHeight : 0.3f);
        public Vector3 Position => transform.position;
        public Vector3 Velocity => _rb != null ? _rb.linearVelocity : Vector3.zero;
        public float KickImmunityRemaining => _kickImmunityTimer;

        public event Action<Vector3, KickType, float> OnBallKicked;
        public event Action<Vector3, float> OnPostHit;
        public event Action<Vector3> OnOutOfBoundsReset;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _collider = GetComponent<SphereCollider>();
            ApplyPhysicsSettings();
            _lastValidPitchPos = transform.position;
        }

        public void Configure(
            BallPhysicsConfigSO config,
            PitchConfigSO pitch,
            Transform groundShadowBlob,
            TrailRenderer trail)
        {
            _config = config;
            _pitch = pitch;
            _groundShadowBlob = groundShadowBlob;
            _trail = trail;
            ApplyPhysicsSettings();
        }

        private void ApplyPhysicsSettings()
        {
            if (_rb == null || _config == null) return;

            _rb.mass = _config.Mass;
            _rb.linearDamping = _config.GroundDamping;
            _rb.angularDamping = _config.AngularDamping;
            _rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            _rb.interpolation = RigidbodyInterpolation.Interpolate;
            _rb.maxAngularVelocity = _config.MaxSpinRadPerSec;
            _rb.useGravity = true;

            if (_collider != null)
            {
                _collider.radius = _config.Radius;
            }
        }

        private void FixedUpdate()
        {
            if (_config == null || _rb == null) return;

            float dt = Time.fixedDeltaTime;
            if (_kickImmunityTimer > 0f)
            {
                _kickImmunityTimer = Mathf.Max(0f, _kickImmunityTimer - dt);
            }

            if (CurrentOwner != null)
            {
                ApplySoftSpringDribble(dt);
                _rb.linearDamping = _config.GroundDamping;
            }
            else
            {
                _rb.linearDamping = IsAirborne ? _config.AirDamping : _config.GroundDamping;
                ApplyMagnusForce();
            }

            // Chặn vượt ngưỡng tốc độ để tránh xuyên lưới hoặc lỗi số học
            if (_rb.linearVelocity.sqrMagnitude > _config.MaxSpeed * _config.MaxSpeed)
            {
                _rb.linearVelocity = _rb.linearVelocity.normalized * _config.MaxSpeed;
            }

            HandleQuickOutMode(dt);
        }

        private void LateUpdate()
        {
            UpdateGroundShadow();
            UpdateTrail();
        }

        private void ApplySoftSpringDribble(float dt)
        {
            if (CurrentOwner == null) return;

            Vector3 forward = CurrentOwner.transform.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.001f) forward = Vector3.right;
            forward.Normalize();

            float ballY = CurrentOwner.IsHoldingBallInHands ? 1.05f : _config.Radius + 0.02f;
            float offset = CurrentOwner.IsHoldingBallInHands ? 0.55f : _config.DribbleOffsetForward;

            Vector3 anchor = CurrentOwner.transform.position + forward * offset;
            anchor.y = ballY;

            Vector3 toAnchor = anchor - _rb.position;
            if (toAnchor.magnitude > _config.DribbleMaxStretch)
            {
                ReleaseOwner(0.05f);
                return;
            }

            _rb.WakeUp();
            Vector3 targetVel = CurrentOwner.Motor.HorizontalVelocity;
            Vector3 springAccel = (toAnchor * _config.DribbleSpringStiffness)
                                - ((_rb.linearVelocity - targetVel) * _config.DribbleSpringDamping);

            if (!CurrentOwner.IsHoldingBallInHands)
            {
                // Giữ bóng bám mặt cỏ khi rê thường
                springAccel.y = (ballY - _rb.position.y) * 45f - _rb.linearVelocity.y * 8f;
            }

            _rb.AddForce(springAccel, ForceMode.Acceleration);

            // Tạo hiệu ứng lăn chân thật khi rê bóng dưới đất
            if (!CurrentOwner.IsHoldingBallInHands && _rb.linearVelocity.sqrMagnitude > 0.1f)
            {
                Vector3 rollAxis = Vector3.Cross(Vector3.up, _rb.linearVelocity);
                _rb.angularVelocity = rollAxis / Mathf.Max(0.08f, _config.Radius);
            }
        }

        private void ApplyMagnusForce()
        {
            Vector3 omega = _rb.angularVelocity;
            Vector3 vel = _rb.linearVelocity;
            if (omega.sqrMagnitude < 0.5f || vel.sqrMagnitude < 4f) return;

            // Hiệu ứng Magnus: F = k * (ω × v)
            Vector3 magnusForce = _config.MagnusCoefficient * Vector3.Cross(omega, vel);
            _rb.WakeUp();
            _rb.AddForce(magnusForce, ForceMode.Force);
        }

        private void HandleQuickOutMode(float dt)
        {
            if (_pitch == null) return;

            bool insidePitch = Mathf.Abs(transform.position.x) <= _pitch.HalfLength
                            && Mathf.Abs(transform.position.z) <= _pitch.HalfWidth;
            if (insidePitch)
            {
                _lastValidPitchPos = _pitch.ClampToPitch(transform.position, 1.2f);
                _lastValidPitchPos.y = _config.Radius + 0.05f;
                _outOfBoundsTimer = 0f;
                return;
            }

            if (_pitch.BoundsMode != PitchBoundsMode.QuickOutReset) return;

            // Bỏ qua nếu bóng đang nằm trong miệng khung thành (để GoalTrigger xử lý)
            bool withinGoalMouthZ = Mathf.Abs(transform.position.z) <= _pitch.GoalWidth * 0.5f;
            if (withinGoalMouthZ && transform.position.y <= _pitch.GoalHeight) return;

            _outOfBoundsTimer += dt;
            if (_outOfBoundsTimer >= _pitch.OutResetDelay)
            {
                _outOfBoundsTimer = 0f;
                ResetTo(_lastValidPitchPos);
                OnOutOfBoundsReset?.Invoke(_lastValidPitchPos);
            }
        }

        public bool CanBeClaimedBy(PlayerAgent agent)
        {
            if (agent == null || agent.Motor.IsStunned) return false;
            if (CurrentOwner == agent) return false;
            if (_kickImmunityTimer > 0f && LastKicker == agent) return false;
            if (CurrentOwner != null && CurrentOwner.IsHoldingBallInHands) return false;
            return true;
        }

        public void SetOwner(PlayerAgent agent, float immunityOverride = -1f)
        {
            if (CurrentOwner != null && CurrentOwner != agent)
            {
                CurrentOwner.SetHoldingBallInHands(false);
            }

            CurrentOwner = agent;
            if (agent != null)
            {
                IntendedReceiver = null;
                _rb.WakeUp();
                _rb.angularVelocity = Vector3.zero;
                if (immunityOverride >= 0f)
                {
                    _kickImmunityTimer = immunityOverride;
                }
            }
        }

        public void ReleaseOwner(float immunityDuration = -1f)
        {
            if (CurrentOwner != null)
            {
                CurrentOwner.SetHoldingBallInHands(false);
                LastKicker = CurrentOwner;
                CurrentOwner = null;
            }

            if (immunityDuration >= 0f)
            {
                _kickImmunityTimer = immunityDuration;
            }
        }

        public void Kick(
            PlayerAgent kicker,
            Vector3 initialVelocity,
            Vector3 angularSpinRadPerSec,
            KickType kickType,
            float power01,
            PlayerAgent intendedReceiver = null)
        {
            if (kicker != null)
            {
                kicker.SetHoldingBallInHands(false);
            }

            CurrentOwner = null;
            LastKicker = kicker;
            IntendedReceiver = intendedReceiver;
            _kickImmunityTimer = _config != null ? _config.KickImmunitySeconds : 0.25f;

            // Tách nhẹ khỏi chân người đá trước khi áp vận tốc mới
            if (kicker != null && initialVelocity.sqrMagnitude > 0.01f)
            {
                Vector3 dir = new Vector3(initialVelocity.x, 0f, initialVelocity.z).normalized;
                Vector3 startPos = _rb.position;
                if (Vector3.Distance(startPos, kicker.transform.position) < 0.7f)
                {
                    startPos = kicker.transform.position + dir * 0.75f;
                    startPos.y = Mathf.Max(startPos.y, _config != null ? _config.Radius + 0.05f : 0.25f);
                    _rb.position = startPos;
                }
            }

            float maxSpeed = _config != null ? _config.MaxSpeed : 32f;
            float maxSpin = _config != null ? _config.MaxSpinRadPerSec : 28f;

            _rb.WakeUp();
            _rb.linearVelocity = Vector3.ClampMagnitude(initialVelocity, maxSpeed);
            _rb.angularVelocity = Vector3.ClampMagnitude(angularSpinRadPerSec, maxSpin);

            OnBallKicked?.Invoke(_rb.position, kickType, Mathf.Clamp01(power01));
        }

        public void ResetTo(Vector3 worldPosition)
        {
            if (CurrentOwner != null)
            {
                CurrentOwner.SetHoldingBallInHands(false);
            }

            CurrentOwner = null;
            LastKicker = null;
            IntendedReceiver = null;
            _kickImmunityTimer = 0f;
            _outOfBoundsTimer = 0f;

            float y = _config != null ? _config.Radius + 0.02f : 0.24f;
            Vector3 target = new Vector3(worldPosition.x, Mathf.Max(y, worldPosition.y), worldPosition.z);

            _rb.position = target;
            transform.position = target;
            _rb.linearVelocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
            _rb.WakeUp();

            if (_trail != null) _trail.Clear();
        }

        private void UpdateGroundShadow()
        {
            if (_groundShadowBlob == null) return;

            float height = Mathf.Max(0f, transform.position.y - (_config != null ? _config.Radius : 0.22f));
            _groundShadowBlob.position = new Vector3(transform.position.x, 0.02f, transform.position.z);

            float scale = Mathf.Lerp(0.75f, 0.35f, Mathf.Clamp01(height / 4.5f));
            _groundShadowBlob.localScale = new Vector3(scale, 0.01f, scale);
        }

        private void UpdateTrail()
        {
            if (_trail == null || _config == null) return;
            _trail.emitting = !HasOwner && _rb.linearVelocity.magnitude >= _config.TrailMinSpeed;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.layer == LayerMask.NameToLayer("GoalNet"))
            {
                float impact = collision.relativeVelocity.magnitude;
                if (impact >= 6f)
                {
                    OnPostHit?.Invoke(collision.GetContact(0).point, Mathf.Clamp01(impact / 28f));
                }
            }
        }
    }
}
```

#### Bước 2.2 — `Assets/_Project/Scripts/Player/PlayerMotor.cs`
> Tách toàn bộ vật lý di chuyển, chạy nước rút, thể lực (Stamina), Tackle lunge, Stun và animation nhún/nghiêng procedural vào 1 module độc lập. **Không** gắn chung với `CharacterController`.

```csharp
using StrikeEleven.Config;
using UnityEngine;

namespace StrikeEleven.Player
{
    [RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
    public class PlayerMotor : MonoBehaviour
    {
        [SerializeField] private PlayerStatsSO _stats;
        [SerializeField] private Transform _visualRoot;

        private Rigidbody _rb;
        private Vector3 _currentMoveVel;
        private Vector3 _desiredDir;
        private bool _sprintRequested;
        private bool _hasBallCarryPenalty;

        private float _stamina;
        private bool _isExhausted;

        private float _tackleTimer;
        private float _tackleCooldownTimer;
        private Vector3 _tackleDir;
        private float _stunTimer;
        private float _gaitPhase;

        public Vector3 HorizontalVelocity => new Vector3(_rb.linearVelocity.x, 0f, _rb.linearVelocity.z);
        public float StaminaNormalized => _stats != null && _stats.MaxStamina > 0f ? _stamina / _stats.MaxStamina : 1f;
        public bool IsTackling => _tackleTimer > 0f;
        public bool IsStunned => _stunTimer > 0f;
        public bool CanTackle => _tackleCooldownTimer <= 0f && _tackleTimer <= 0f && _stunTimer <= 0f;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _rb.useGravity = false;
            _rb.constraints = RigidbodyConstraints.FreezePositionY
                            | RigidbodyConstraints.FreezeRotationX
                            | RigidbodyConstraints.FreezeRotationZ;
            _rb.interpolation = RigidbodyInterpolation.Interpolate;
            _rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

            if (_stats != null)
            {
                _stamina = _stats.MaxStamina;
            }
        }

        public void Configure(PlayerStatsSO stats, Transform visualRoot)
        {
            _stats = stats;
            _visualRoot = visualRoot;
            _stamina = _stats != null ? _stats.MaxStamina : 100f;
        }

        public void SetMoveInput(Vector3 worldDir, bool sprint, bool hasBall)
        {
            worldDir.y = 0f;
            _desiredDir = worldDir.sqrMagnitude > 1f ? worldDir.normalized : worldDir;
            _sprintRequested = sprint;
            _hasBallCarryPenalty = hasBall;
        }

        public bool TryStartTackle(Vector3 direction)
        {
            if (!CanTackle || _stats == null) return false;

            direction.y = 0f;
            if (direction.sqrMagnitude < 0.01f) direction = transform.forward;
            _tackleDir = direction.normalized;
            _tackleTimer = _stats.TackleDuration;
            _tackleCooldownTimer = _stats.TackleCooldown;
            _rb.MoveRotation(Quaternion.LookRotation(_tackleDir, Vector3.up));
            return true;
        }

        public void ApplyStun(float duration)
        {
            _stunTimer = Mathf.Max(_stunTimer, duration);
            _tackleTimer = 0f;
            _currentMoveVel = Vector3.zero;
        }

        public void ApplyDiveImpulse(Vector3 lateralDir, float speed)
        {
            lateralDir.y = 0f;
            if (lateralDir.sqrMagnitude < 0.001f) return;
            _rb.WakeUp();
            _rb.linearVelocity = lateralDir.normalized * speed;
            _currentMoveVel = _rb.linearVelocity;
        }

        public void ResetMotor(Vector3 worldPos, Quaternion worldRot)
        {
            Vector3 clamped = new Vector3(worldPos.x, 0f, worldPos.z);
            _rb.position = clamped;
            transform.SetPositionAndRotation(clamped, worldRot);
            _rb.linearVelocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
            _currentMoveVel = Vector3.zero;
            _desiredDir = Vector3.zero;
            _tackleTimer = 0f;
            _tackleCooldownTimer = 0f;
            _stunTimer = 0f;
            _isExhausted = false;
            _stamina = _stats != null ? _stats.MaxStamina : 100f;

            if (_visualRoot != null)
            {
                _visualRoot.localPosition = Vector3.zero;
                _visualRoot.localRotation = Quaternion.identity;
            }
        }

        private void FixedUpdate()
        {
            if (_stats == null) return;
            float dt = Time.fixedDeltaTime;

            if (_tackleCooldownTimer > 0f) _tackleCooldownTimer = Mathf.Max(0f, _tackleCooldownTimer - dt);

            if (_stunTimer > 0f)
            {
                _stunTimer = Mathf.Max(0f, _stunTimer - dt);
                _rb.linearVelocity = Vector3.Lerp(_rb.linearVelocity, Vector3.zero, dt * 12f);
                return;
            }

            if (_tackleTimer > 0f)
            {
                _tackleTimer = Mathf.Max(0f, _tackleTimer - dt);
                float fade = Mathf.Lerp(0.45f, 1f, _tackleTimer / Mathf.Max(0.01f, _stats.TackleDuration));
                _rb.linearVelocity = _tackleDir * (_stats.TackleSpeed * fade);
                return;
            }

            UpdateStamina(dt);

            bool isSprinting = _sprintRequested && !_isExhausted && _desiredDir.sqrMagnitude > 0.05f;
            float maxSpeed = isSprinting ? _stats.SprintSpeed : _stats.MoveSpeed;
            if (_hasBallCarryPenalty) maxSpeed *= _stats.CarrySpeedMultiplier;

            Vector3 targetVel = _desiredDir * maxSpeed;
            float accel = targetVel.sqrMagnitude > _currentMoveVel.sqrMagnitude ? _stats.Acceleration : _stats.Deceleration;
            _currentMoveVel = Vector3.MoveTowards(_currentMoveVel, targetVel, accel * dt);
            _rb.linearVelocity = _currentMoveVel;

            if (_desiredDir.sqrMagnitude > 0.02f)
            {
                Quaternion targetRot = Quaternion.LookRotation(_desiredDir, Vector3.up);
                Quaternion nextRot = Quaternion.RotateTowards(_rb.rotation, targetRot, _stats.TurnSpeedDeg * dt);
                _rb.MoveRotation(nextRot);
            }
        }

        private void UpdateStamina(float dt)
        {
            bool moving = _desiredDir.sqrMagnitude > 0.05f;
            if (_sprintRequested && moving && !_isExhausted)
            {
                _stamina = Mathf.Max(0f, _stamina - _stats.SprintDrainPerSec * dt);
                if (_stamina <= 0.1f) _isExhausted = true;
            }
            else
            {
                float regenScale = moving ? 0.55f : 1.0f;
                _stamina = Mathf.Min(_stats.MaxStamina, _stamina + _stats.RegenPerSec * regenScale * dt);
                if (_isExhausted && _stamina >= _stats.ExhaustedRecoverThreshold)
                {
                    _isExhausted = false;
                }
            }
        }

        private void LateUpdate()
        {
            UpdateProceduralMotion();
        }

        private void UpdateProceduralMotion()
        {
            if (_visualRoot == null || _stats == null) return;

            float speed = HorizontalVelocity.magnitude;
            float speedN = Mathf.Clamp01(speed / Mathf.Max(0.1f, _stats.SprintSpeed));

            if (_tackleTimer > 0f)
            {
                _visualRoot.localPosition = new Vector3(0f, -0.18f, 0f);
                _visualRoot.localRotation = Quaternion.Euler(28f, 0f, 0f);
                return;
            }

            if (_stunTimer > 0f)
            {
                _visualRoot.localPosition = Vector3.zero;
                _visualRoot.localRotation = Quaternion.Euler(-12f, 0f, Mathf.Sin(Time.time * 28f) * 8f);
                return;
            }

            // Nhún bước chạy + thở nhẹ khi đứng yên
            float freq = Mathf.Lerp(0.8f, 3.1f, speedN);
            _gaitPhase += Time.deltaTime * freq * Mathf.PI * 2f;
            float bobAmp = Mathf.Lerp(0.02f, 0.085f, speedN);
            float bobY = Mathf.Abs(Mathf.Sin(_gaitPhase)) * bobAmp;

            float leanPitch = speedN * 9f;
            float swayRoll = Mathf.Sin(_gaitPhase) * Mathf.Lerp(0.5f, 3.5f, speedN);

            _visualRoot.localPosition = Vector3.Lerp(
                _visualRoot.localPosition,
                new Vector3(0f, bobY, 0f),
                Time.deltaTime * 14f);

            _visualRoot.localRotation = Quaternion.Slerp(
                _visualRoot.localRotation,
                Quaternion.Euler(leanPitch, 0f, swayRoll),
                Time.deltaTime * 12f);
        }
    }
}
```

#### Bước 2.3 — `Assets/_Project/Scripts/Player/BallActions.cs`
> Chứa đầy đủ các pha xử lý FC Online: Chuyền sệt thông minh (`S`), Chọc khe đón đầu (`W`), Sút thường (`D`), Sút cứa lòng Magnus góc xa (`Z+D`), Xoạc đứng phòng ngự (`D`), Phát bóng thủ môn.

```csharp
using System.Collections.Generic;
using StrikeEleven.Ball;
using StrikeEleven.Config;
using StrikeEleven.Core;
using UnityEngine;

namespace StrikeEleven.Player
{
    public class BallActions : MonoBehaviour
    {
        [SerializeField] private PitchConfigSO _pitch;
        [SerializeField] private BallPhysicsConfigSO _ballConfig;
        [SerializeField] private PlayerStatsSO _stats;

        private PlayerAgent _agent;
        private BallPhysics _ball;

        public void Initialize(
            PlayerAgent agent,
            BallPhysics ball,
            PitchConfigSO pitch,
            BallPhysicsConfigSO ballConfig,
            PlayerStatsSO stats)
        {
            _agent = agent;
            _ball = ball;
            _pitch = pitch;
            _ballConfig = ballConfig;
            _stats = stats;
        }

        public bool HasBall => _ball != null && _ball.CurrentOwner == _agent;

        public bool ExecuteGroundPass(Vector3 aimDirection, float power01)
        {
            if (!HasBall) return false;

            aimDirection = SanitizeAimDirection(aimDirection);
            PlayerAgent target = FindBestPassTarget(aimDirection, isThroughBall: false);

            Vector3 dir;
            float dist = 12f;
            if (target != null)
            {
                Vector3 toTarget = target.transform.position - transform.position;
                toTarget.y = 0f;
                dist = toTarget.magnitude;
                dir = toTarget.normalized;
            }
            else
            {
                dir = aimDirection;
            }

            float minSpd = _ballConfig.MinPassSpeed;
            float maxSpd = _ballConfig.MaxPassSpeed;
            float speed = Mathf.Lerp(minSpd, maxSpd, Mathf.Clamp01(power01 * 0.7f + Mathf.InverseLerp(4f, 24f, dist) * 0.3f));

            Vector3 vel = dir * speed + Vector3.up * 0.45f;
            _ball.Kick(_agent, vel, Vector3.zero, KickType.GroundPass, power01, target);

            if (target != null)
            {
                _agent.Team.NotifyPassSent(target);
            }
            return true;
        }

        public bool ExecuteThroughBall(Vector3 aimDirection, float power01)
        {
            if (!HasBall) return false;

            aimDirection = SanitizeAimDirection(aimDirection);
            PlayerAgent target = FindBestPassTarget(aimDirection, isThroughBall: true);

            Vector3 attackDir = new Vector3(_pitch.GetAttackDirectionX(_agent.TeamSide), 0f, 0f);
            Vector3 targetPoint;
            if (target != null)
            {
                // Đón đầu: cộng thêm vận tốc hiện tại + xu hướng chạy lên trước
                float leadTime = Mathf.Lerp(0.45f, 0.95f, Mathf.Clamp01(power01));
                Vector3 leadOffset = target.Motor.HorizontalVelocity * leadTime + attackDir * Mathf.Lerp(2.5f, 5.5f, power01);
                targetPoint = _pitch.ClampToPitch(target.transform.position + leadOffset, 1.0f);
            }
            else
            {
                targetPoint = _pitch.ClampToPitch(transform.position + aimDirection * Mathf.Lerp(8f, 16f, power01), 1.0f);
            }

            Vector3 toPoint = targetPoint - transform.position;
            toPoint.y = 0f;
            Vector3 dir = toPoint.sqrMagnitude > 0.01f ? toPoint.normalized : aimDirection;

            float speed = Mathf.Lerp(_ballConfig.MinThroughSpeed, _ballConfig.MaxThroughSpeed, Mathf.Clamp01(power01));
            Vector3 vel = dir * speed + Vector3.up * Mathf.Lerp(0.9f, 2.1f, power01);
            _ball.Kick(_agent, vel, Vector3.zero, KickType.ThroughBall, power01, target);

            if (target != null)
            {
                _agent.Team.NotifyPassSent(target);
            }
            return true;
        }

        public bool ExecutePowerShot(Vector3 aimDirection, float power01)
        {
            if (!HasBall) return false;

            float p = Mathf.Clamp01(power01);
            Vector3 goalCenter = _pitch.GetTargetGoalCenter(_agent.TeamSide);
            float spreadZ = Mathf.Clamp(aimDirection.z, -1f, 1f) * (_pitch.GoalWidth * 0.36f);
            Vector3 target = new Vector3(goalCenter.x, Mathf.Lerp(0.55f, _pitch.GoalHeight * 0.85f, p), spreadZ);

            Vector3 toGoal = target - _ball.Position;
            float horizDist = new Vector2(toGoal.x, toGoal.z).magnitude;
            float speed = Mathf.Lerp(_ballConfig.MinShotSpeed, _ballConfig.MaxShotSpeed, p);

            // Tính độ nâng nhẹ để bù trọng lực khi sút từ xa
            float flightTime = horizDist / Mathf.Max(8f, speed);
            float gravityComp = 0.5f * Mathf.Abs(Physics.gravity.y) * flightTime * 0.42f;
            Vector3 dir = toGoal.normalized;
            Vector3 vel = dir * speed;
            vel.y = Mathf.Clamp(vel.y + gravityComp, 1.2f, 8.5f);

            // Back-spin nhẹ giúp bóng bay căng và đằm
            Vector3 backSpinAxis = Vector3.Cross(Vector3.up, new Vector3(dir.x, 0f, dir.z)).normalized;
            _ball.Kick(_agent, vel, -backSpinAxis * (6f * p), KickType.PowerShot, p, null);
            return true;
        }

        public bool ExecuteFinesseShot(float power01)
        {
            if (!HasBall) return false;

            float p = Mathf.Clamp01(power01);
            Vector3 goalCenter = _pitch.GetTargetGoalCenter(_agent.TeamSide);

            // Tự động chọn góc xa (far post) dựa theo vị trí cánh hiện tại
            float playerZ = transform.position.z;
            float farPostZ = playerZ >= 0f ? -(_pitch.GoalWidth * 0.38f) : (_pitch.GoalWidth * 0.38f);
            Vector3 target = new Vector3(goalCenter.x, Mathf.Lerp(0.85f, _pitch.GoalHeight * 0.82f, p), farPostZ);

            Vector3 dir = (target - _ball.Position).normalized;
            float attackX = _pitch.GetAttackDirectionX(_agent.TeamSide);

            // Mở góc bắn ra ngoài biên một chút trước khi Magnus uốn cong ngược vào góc xa
            float outSignZ = Mathf.Sign(farPostZ);
            if (Mathf.Abs(outSignZ) < 0.01f) outSignZ = 1f;
            Vector3 curvedLaunchDir = (dir + new Vector3(0f, 0f, outSignZ * 0.24f)).normalized;

            float speed = Mathf.Lerp(_ballConfig.MinShotSpeed, _ballConfig.MaxShotSpeed, p) * _ballConfig.FinesseSpeedMultiplier;
            float flightTime = Vector3.Distance(_ball.Position, target) / Mathf.Max(8f, speed);
            Vector3 vel = curvedLaunchDir * speed;
            vel.y = Mathf.Clamp(vel.y + 0.5f * Mathf.Abs(Physics.gravity.y) * flightTime * 0.55f, 2.2f, 9.2f);

            // Kiểm tra dấu ω_y theo quy tắc bàn tay phải: ω × v phải đẩy về phía tâm khung thành (-outSignZ)
            Vector3 trialForce = Vector3.Cross(Vector3.up, new Vector3(attackX, 0f, 0f));
            float desiredSign = (Mathf.Sign(trialForce.z) == -outSignZ) ? 1f : -1f;
            float spinY = desiredSign * _ballConfig.FinesseSpinRadPerSec * Mathf.Lerp(0.65f, 1.15f, p);

            _ball.Kick(_agent, vel, new Vector3(0f, spinY, 0f), KickType.FinesseShot, p, null);
            return true;
        }

        public bool ExecuteGkClear(PlayerAgent targetOrNull)
        {
            if (!HasBall) return false;

            Vector3 vel;
            if (targetOrNull != null)
            {
                Vector3 toTarget = targetOrNull.transform.position - transform.position;
                toTarget.y = 0f;
                vel = toTarget.normalized * Mathf.Lerp(_ballConfig.MinPassSpeed, _ballConfig.MaxPassSpeed, 0.45f) + Vector3.up * 0.8f;
                _ball.Kick(_agent, vel, Vector3.zero, KickType.GkClear, 0.5f, targetOrNull);
                _agent.Team.NotifyPassSent(targetOrNull);
            }
            else
            {
                Vector3 forward = new Vector3(_pitch.GetAttackDirectionX(_agent.TeamSide), 0f, Random.Range(-0.25f, 0.25f)).normalized;
                vel = forward * 20f + Vector3.up * 5.2f;
                _ball.Kick(_agent, vel, Vector3.zero, KickType.GkClear, 0.7f, null);
            }
            return true;
        }

        public bool ExecuteStandingTackle(Vector3 inputDir)
        {
            Vector3 tackleDir = inputDir.sqrMagnitude > 0.05f ? inputDir.normalized : (_ball.Position - transform.position);
            tackleDir.y = 0f;
            if (tackleDir.sqrMagnitude < 0.001f) tackleDir = transform.forward;
            tackleDir.Normalize();

            if (!_agent.Motor.TryStartTackle(tackleDir)) return false;

            // Kiểm tra tranh chấp bóng ngay khi vào tầm
            float distToBall = Vector3.Distance(transform.position, _ball.Position);
            if (distToBall <= _stats.TackleRadius + 0.55f && _ball.CurrentOwner != _agent)
            {
                PlayerAgent prevOwner = _ball.CurrentOwner;
                if (prevOwner != null && prevOwner.TeamSide != _agent.TeamSide && !prevOwner.IsHoldingBallInHands)
                {
                    prevOwner.Motor.ApplyStun(_stats.StunDuration);
                    _ball.ReleaseOwner(0f);
                    _ball.SetOwner(_agent, _ballConfig.TackleStealImmunitySeconds);
                    _agent.Team.NotifyPossessionGained(_agent);
                }
                else if (prevOwner == null && _ball.CanBeClaimedBy(_agent))
                {
                    _ball.SetOwner(_agent, 0.1f);
                    _agent.Team.NotifyPossessionGained(_agent);
                }
            }
            return true;
        }

        public bool TriggerForwardRun(Vector3 aimDirection)
        {
            if (_agent.Team == null) return false;
            return _agent.Team.CommandTeammateForwardRun(_agent, SanitizeAimDirection(aimDirection));
        }

        public PlayerAgent FindBestPassTarget(Vector3 aimDir, bool isThroughBall)
        {
            IReadOnlyList<PlayerAgent> teammates = _agent.Team.Players;
            IReadOnlyList<PlayerAgent> opponents = _agent.OpponentTeam != null ? _agent.OpponentTeam.Players : null;

            float bestScore = float.MinValue;
            PlayerAgent best = null;
            int attackX = _pitch.GetAttackDirectionX(_agent.TeamSide);

            for (int i = 0; i < teammates.Count; i++)
            {
                PlayerAgent mate = teammates[i];
                if (mate == _agent) continue;

                Vector3 toMate = mate.transform.position - transform.position;
                toMate.y = 0f;
                float dist = toMate.magnitude;
                if (dist < 1.8f || dist > 38f) continue;

                Vector3 dir = toMate / dist;
                float align = Vector3.Dot(aimDir, dir);
                if (align < -0.15f) continue;

                float score = align * 55f;
                score -= Mathf.Abs(dist - (isThroughBall ? 14f : 10f)) * 1.1f;

                if (isThroughBall)
                {
                    float forwardProgress = (mate.transform.position.x - transform.position.x) * attackX;
                    score += Mathf.Clamp(forwardProgress, -6f, 18f) * 2.1f;
                }

                // Tránh ưu tiên chuyền ngược về GK trừ khi không còn lựa chọn
                if (mate.Role == PlayerRole.Goalkeeper) score -= 28f;

                // Trừ điểm nếu có đối thủ chắn gần đường chuyền
                if (opponents != null)
                {
                    float minLaneDist = MinDistanceToSegment(transform.position, mate.transform.position, opponents);
                    if (minLaneDist < 1.35f) score -= 35f;
                    else if (minLaneDist < 2.3f) score -= 12f;
                }

                if (score > bestScore)
                {
                    bestScore = score;
                    best = mate;
                }
            }

            return best;
        }

        private float MinDistanceToSegment(Vector3 a, Vector3 b, IReadOnlyList<PlayerAgent> blockers)
        {
            Vector2 pA = new Vector2(a.x, a.z);
            Vector2 pB = new Vector2(b.x, b.z);
            Vector2 ab = pB - pA;
            float lenSq = ab.sqrMagnitude;
            if (lenSq < 0.001f) return 999f;

            float minDist = 999f;
            for (int i = 0; i < blockers.Count; i++)
            {
                Vector3 pos = blockers[i].transform.position;
                Vector2 p = new Vector2(pos.x, pos.z);
                float t = Mathf.Clamp01(Vector2.Dot(p - pA, ab) / lenSq);
                if (t < 0.1f || t > 0.92f) continue;
                float d = Vector2.Distance(p, pA + ab * t);
                if (d < minDist) minDist = d;
            }
            return minDist;
        }

        private Vector3 SanitizeAimDirection(Vector3 dir)
        {
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f)
            {
                dir = transform.forward;
                dir.y = 0f;
            }
            return dir.sqrMagnitude > 0.001f ? dir.normalized : new Vector3(_pitch.GetAttackDirectionX(_agent.TeamSide), 0f, 0f);
        }
    }
}
```

#### Bước 2.4 — `Assets/_Project/Scripts/Player/PlayerAgent.cs`
> Hub trung tâm nối `PlayerMotor`, `BallActions`, `IPlayerBrain`, vòng tròn định vị dưới chân, cờ chạy chỗ `Q`, và logic nhận bóng an toàn trong `FixedUpdate` (tránh lỗi missed `OnTriggerEnter` khi cầu thủ đã đứng sát bóng).

```csharp
using StrikeEleven.Ball;
using StrikeEleven.Config;
using StrikeEleven.Core;
using UnityEngine;

namespace StrikeEleven.Player
{
    [RequireComponent(typeof(PlayerMotor), typeof(BallActions))]
    public class PlayerAgent : MonoBehaviour
    {
        [SerializeField] private TeamSide _teamSide;
        [SerializeField] private PlayerRole _role;
        [SerializeField] private GameObject _activeRing;
        [SerializeField] private GameObject _runBadge;
        [SerializeField] private Transform _visualRoot;

        private PlayerMotor _motor;
        private BallActions _actions;
        private BallPhysics _ball;
        private PitchConfigSO _pitch;
        private PlayerStatsSO _stats;
        private IPlayerBrain _activeBrain;
        private IPlayerBrain _defaultAiBrain;

        public TeamSide TeamSide => _teamSide;
        public PlayerRole Role => _role;
        public TeamManager Team { get; private set; }
        public TeamManager OpponentTeam { get; private set; }
        public PlayerMotor Motor => _motor;
        public BallActions Actions => _actions;
        public BallPhysics Ball => _ball;
        public PitchConfigSO Pitch => _pitch;
        public PlayerStatsSO Stats => _stats;
        public IPlayerBrain ActiveBrain => _activeBrain;
        public Vector3 FormationAnchor { get; private set; }
        public bool IsHoldingBallInHands { get; private set; }
        public bool IsHumanControlled => _activeBrain != null && _activeBrain.IsHumanControlled;
        public bool HasBall => _ball != null && _ball.CurrentOwner == this;
        public DefensiveAssignment DefensiveRole { get; set; }

        private float _runBadgeTimer;

        private void Awake()
        {
            _motor = GetComponent<PlayerMotor>();
            _actions = GetComponent<BallActions>();
            if (_activeRing != null) _activeRing.SetActive(false);
            if (_runBadge != null) _runBadge.SetActive(false);
        }

        public void Initialize(
            TeamSide side,
            PlayerRole role,
            TeamManager team,
            TeamManager opponentTeam,
            BallPhysics ball,
            PitchConfigSO pitch,
            BallPhysicsConfigSO ballConfig,
            PlayerStatsSO stats,
            GameObject activeRing,
            GameObject runBadge,
            Transform visualRoot,
            IPlayerBrain defaultAiBrain)
        {
            _teamSide = side;
            _role = role;
            Team = team;
            OpponentTeam = opponentTeam;
            _ball = ball;
            _pitch = pitch;
            _stats = stats;
            _activeRing = activeRing;
            _runBadge = runBadge;
            _visualRoot = visualRoot;
            _defaultAiBrain = defaultAiBrain;

            FormationAnchor = pitch.GetKickoffPosition(side, role);
            _motor.Configure(stats, visualRoot);
            _actions.Initialize(this, ball, pitch, ballConfig, stats);

            if (_defaultAiBrain != null)
            {
                _defaultAiBrain.Bind(this);
                SetBrain(_defaultAiBrain);
            }
        }

        public void SetBrain(IPlayerBrain nextBrain)
        {
            if (_activeBrain == nextBrain) return;
            _activeBrain?.OnDeactivated();
            _activeBrain = nextBrain;
            if (_activeBrain != null)
            {
                _activeBrain.Bind(this);
                _activeBrain.OnActivated();
            }

            if (_activeRing != null)
            {
                _activeRing.SetActive(IsHumanControlled);
            }
        }

        public void RestoreDefaultAIBrain()
        {
            SetBrain(_defaultAiBrain);
        }

        public void SetHoldingBallInHands(bool holding)
        {
            IsHoldingBallInHands = holding;
        }

        public void ShowForwardRunBadge(float duration)
        {
            _runBadgeTimer = Mathf.Max(_runBadgeTimer, duration);
            if (_runBadge != null) _runBadge.SetActive(true);
        }

        public void ResetToKickoff()
        {
            IsHoldingBallInHands = false;
            _runBadgeTimer = 0f;
            if (_runBadge != null) _runBadge.SetActive(false);

            FormationAnchor = _pitch.GetKickoffPosition(_teamSide, _role);
            float facingX = _pitch.GetAttackDirectionX(_teamSide);
            _motor.ResetMotor(FormationAnchor, Quaternion.LookRotation(new Vector3(facingX, 0f, 0f), Vector3.up));
            _activeBrain?.ResetState();
        }

        private void Update()
        {
            if (Team != null && !Team.IsMatchPlayable)
            {
                _motor.SetMoveInput(Vector3.zero, false, false);
                return;
            }

            _activeBrain?.Tick(Time.deltaTime);

            if (_runBadgeTimer > 0f)
            {
                _runBadgeTimer -= Time.deltaTime;
                if (_runBadgeTimer <= 0f && _runBadge != null) _runBadge.SetActive(false);
            }
        }

        private void FixedUpdate()
        {
            if (Team == null || !Team.IsMatchPlayable || _ball == null || _stats == null) return;
            TryClaimLooseOrInterceptionBall();
        }

        private void TryClaimLooseOrInterceptionBall()
        {
            if (!_ball.CanBeClaimedBy(this)) return;

            Vector3 diff = _ball.Position - transform.position;
            float horizDist = new Vector2(diff.x, diff.z).magnitude;
            float pickupRadius = _role == PlayerRole.Goalkeeper ? _stats.GkCatchRadius : _stats.DribblePickupRadius;

            if (horizDist > pickupRadius) return;
            if (_ball.Position.y > _stats.ControlMaxBallHeight && _role != PlayerRole.Goalkeeper) return;

            // Trường hợp bóng đang tự do hoặc đường chuyền đi qua chân đối thủ
            if (_ball.CurrentOwner == null)
            {
                _ball.SetOwner(this, 0.08f);
                Team.NotifyPossessionGained(this);
            }
            else if (_ball.CurrentOwner.TeamSide != _teamSide && _motor.IsTackling)
            {
                PlayerAgent prev = _ball.CurrentOwner;
                prev.Motor.ApplyStun(_stats.StunDuration);
                _ball.ReleaseOwner(0f);
                _ball.SetOwner(this, _ball.Config.TackleStealImmunitySeconds);
                Team.NotifyPossessionGained(this);
            }
        }
    }
}
```

---
### [x] Giai đoạn 3 — Multi-Player Switching, AI Chiến thuật hợp nhất & Thủ môn

#### Bước 3.1 — `Assets/_Project/Scripts/Player/PlayerInputBrain.cs`
> Dùng hoàn toàn **`UnityEngine.InputSystem`** (tạo `InputActionMap` trực tiếp bằng code nên chạy ngay sau khi cài package, không lỗi thiếu asset). Hỗ trợ nạp Power Bar (giữ & thả, tự thả khi đầy `maxChargeTime`), modifier cứa lòng **`Z + D`**, và **`postSwitchGrace = 0.15s`** chống nhả phím sót khi vừa đổi người.
>
> **Lưu ý xung đột phím quan trọng (từ kinh nghiệm làm game FC Online PC):** Prompt gốc dùng `WASD` để di chuyển nhưng đồng thời dùng `W/S/D` để chọc khe/chuyền/sút. Để không bao giờ bị ấn chạy lên mà lại vô tình chọc khe, script dưới đây mặc định dùng **chuẩn FC Online PC (`Arrow Keys` di chuyển + `S/W/D/Z+D/Q/E` hành động)** và có sẵn cờ `_useWasdMovement` (khi bật lên sẽ tự đổi phím hành động sang `J` Chuyền / `I` Chọc khe / `K` Sút / `L` Cứa lòng / `Shift` Sprint).

```csharp
using StrikeEleven.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace StrikeEleven.Player
{
    public class PlayerInputBrain : MonoBehaviour, IPlayerBrain
    {
        [Tooltip("false = Chuẩn FC Online PC (Arrow di chuyển, S/W/D/Z+D/Q/E hành động). true = WASD di chuyển, J/I/K/L hành động.")]
        [SerializeField] private bool _useWasdMovement = false;

        private enum ChargeAction
        {
            None = 0,
            GroundPass = 1,
            ThroughBall = 2,
            Shot = 3,
            FinesseShot = 4
        }

        private InputActionMap _actionMap;
        private InputAction _moveAction;
        private InputAction _sprintAction;
        private InputAction _switchOrRunAction;
        private InputAction _passAction;
        private InputAction _throughAction;
        private InputAction _shootAction;
        private InputAction _finesseAction;

        private PlayerAgent _agent;
        private ChargeAction _activeCharge = ChargeAction.None;
        private float _chargeTimer;
        private float _switchGraceTimer;
        private Vector3 _lastAimDir = Vector3.right;

        public bool IsHumanControlled => true;
        public bool IsCharging => _activeCharge != ChargeAction.None;
        public float ChargeNormalized
        {
            get
            {
                if (_agent == null || _agent.Stats == null || _activeCharge == ChargeAction.None) return 0f;
                return Mathf.Clamp01(_chargeTimer / Mathf.Max(0.1f, _agent.Stats.MaxChargeTime));
            }
        }
        public bool IsFinesseModifierHeld => _finesseAction != null && _finesseAction.IsPressed();

        private void Awake()
        {
            BuildInputActions();
        }

        private void OnEnable()
        {
            _actionMap?.Enable();
        }

        private void OnDisable()
        {
            _actionMap?.Disable();
        }

        private void OnDestroy()
        {
            _actionMap?.Dispose();
        }

        private void BuildInputActions()
        {
            _actionMap?.Dispose();
            _actionMap = new InputActionMap("StrikeElevenGameplay");

            _moveAction = _actionMap.AddAction("Move", InputActionType.Value);
            if (_useWasdMovement)
            {
                _moveAction.AddCompositeBinding("2DVector")
                    .With("Up", "<Keyboard>/w")
                    .With("Down", "<Keyboard>/s")
                    .With("Left", "<Keyboard>/a")
                    .With("Right", "<Keyboard>/d");
                _moveAction.AddCompositeBinding("2DVector")
                    .With("Up", "<Keyboard>/upArrow")
                    .With("Down", "<Keyboard>/downArrow")
                    .With("Left", "<Keyboard>/leftArrow")
                    .With("Right", "<Keyboard>/rightArrow");

                _sprintAction = _actionMap.AddAction("Sprint", InputActionType.Button, "<Keyboard>/leftShift");
                _switchOrRunAction = _actionMap.AddAction("SwitchOrRun", InputActionType.Button, "<Keyboard>/q");
                _passAction = _actionMap.AddAction("Pass", InputActionType.Button, "<Keyboard>/j");
                _throughAction = _actionMap.AddAction("Through", InputActionType.Button, "<Keyboard>/i");
                _shootAction = _actionMap.AddAction("Shoot", InputActionType.Button, "<Keyboard>/k");
                _finesseAction = _actionMap.AddAction("Finesse", InputActionType.Button, "<Keyboard>/l");
            }
            else
            {
                _moveAction.AddCompositeBinding("2DVector")
                    .With("Up", "<Keyboard>/upArrow")
                    .With("Down", "<Keyboard>/downArrow")
                    .With("Left", "<Keyboard>/leftArrow")
                    .With("Right", "<Keyboard>/rightArrow");

                _sprintAction = _actionMap.AddAction("Sprint", InputActionType.Button);
                _sprintAction.AddBinding("<Keyboard>/e");
                _sprintAction.AddBinding("<Keyboard>/leftShift");

                _switchOrRunAction = _actionMap.AddAction("SwitchOrRun", InputActionType.Button, "<Keyboard>/q");
                _passAction = _actionMap.AddAction("Pass", InputActionType.Button, "<Keyboard>/s");
                _throughAction = _actionMap.AddAction("Through", InputActionType.Button, "<Keyboard>/w");
                _shootAction = _actionMap.AddAction("Shoot", InputActionType.Button, "<Keyboard>/d");
                _finesseAction = _actionMap.AddAction("Finesse", InputActionType.Button, "<Keyboard>/z");
            }

            _actionMap.Enable();
        }

        public void Bind(PlayerAgent agent)
        {
            _agent = agent;
        }

        public void OnActivated()
        {
            CancelCharge();
            float grace = _agent != null && _agent.Stats != null ? _agent.Stats.PostSwitchGraceSeconds : 0.15f;
            _switchGraceTimer = grace;
        }

        public void OnDeactivated()
        {
            CancelCharge();
        }

        public void ResetState()
        {
            CancelCharge();
            _switchGraceTimer = 0f;
            _lastAimDir = Vector3.right;
        }

        public void Tick(float deltaTime)
        {
            if (_agent == null || _agent.Stats == null) return;

            if (_switchGraceTimer > 0f)
            {
                _switchGraceTimer = Mathf.Max(0f, _switchGraceTimer - deltaTime);
            }

            Vector2 moveInput = _moveAction.ReadValue<Vector2>();
            bool sprintHeld = _sprintAction.IsPressed();
            bool hasBall = _agent.HasBall;

            // Lưu ý thực tế cho FC Online: khi giữ S/W/D để nạp lực lúc cầm bóng,
            // ta vẫn cho phép người chơi di chuyển mượt bằng các phím mũi tên hoặc vector hiện tại.
            Vector3 moveWorld = new Vector3(moveInput.x, 0f, moveInput.y);
            if (moveWorld.sqrMagnitude > 0.04f)
            {
                _lastAimDir = moveWorld.normalized;
            }
            else if (_agent.transform.forward.sqrMagnitude > 0.04f)
            {
                _lastAimDir = new Vector3(_agent.transform.forward.x, 0f, _agent.transform.forward.z).normalized;
            }

            // Phím Q: Cầm bóng -> Gọi đồng đội chạy chỗ | Không bóng -> Đổi cầu thủ
            if (_switchOrRunAction.WasPressedThisFrame())
            {
                if (hasBall)
                {
                    _agent.Actions.TriggerForwardRun(_lastAimDir);
                }
                else if (_agent.Team != null)
                {
                    _agent.Team.SwitchToBestDefender(_agent);
                    return;
                }
            }

            if (hasBall)
            {
                HandleOffenseInputs(deltaTime, moveWorld, sprintHeld);
            }
            else
            {
                CancelCharge();
                HandleDefenseInputs(moveWorld, sprintHeld);
            }
        }

        private void HandleOffenseInputs(float dt, Vector3 moveWorld, bool sprintHeld)
        {
            if (_switchGraceTimer <= 0f)
            {
                if (_activeCharge == ChargeAction.None)
                {
                    if (_shootAction.WasPressedThisFrame())
                    {
                        _activeCharge = IsFinesseModifierHeld ? ChargeAction.FinesseShot : ChargeAction.Shot;
                        _chargeTimer = 0f;
                    }
                    else if (_passAction.WasPressedThisFrame())
                    {
                        _activeCharge = ChargeAction.GroundPass;
                        _chargeTimer = 0f;
                    }
                    else if (_throughAction.WasPressedThisFrame())
                    {
                        _activeCharge = ChargeAction.ThroughBall;
                        _chargeTimer = 0f;
                    }
                }
                else
                {
                    _chargeTimer += dt;
                    bool released = IsChargeKeyReleased(_activeCharge);
                    bool maxed = _chargeTimer >= _agent.Stats.MaxChargeTime;

                    if (released || maxed)
                    {
                        ReleaseChargedAction();
                    }
                }
            }

            // Khi đang nạp lực trên bàn phím dùng chung WASD/S/W/D, giảm tốc nhẹ để giữ hướng ngắm ổn định
            Vector3 finalMove = IsCharging ? moveWorld * 0.45f : moveWorld;
            _agent.Motor.SetMoveInput(finalMove, sprintHeld && !IsCharging, hasBall: true);
        }

        private void HandleDefenseInputs(Vector3 moveWorld, bool sprintHeld)
        {
            Vector3 finalMove = moveWorld;

            // S (không bóng): Contain / Áp sát mềm giữ cự ly trước người cầm bóng
            if (_passAction.IsPressed() && _agent.Ball != null && _agent.Ball.Position != Vector3.zero)
            {
                Vector3 toBall = _agent.Ball.Position - _agent.transform.position;
                toBall.y = 0f;
                if (toBall.magnitude > 1.6f)
                {
                    finalMove = Vector3.Lerp(moveWorld, toBall.normalized, 0.72f);
                }
                else
                {
                    finalMove = moveWorld * 0.5f;
                }
            }

            // D (không bóng): Xoạc đứng tranh bóng (Standing Tackle)
            if (_switchGraceTimer <= 0f && _shootAction.WasPressedThisFrame())
            {
                _agent.Actions.ExecuteStandingTackle(finalMove);
            }

            _agent.Motor.SetMoveInput(finalMove, sprintHeld, hasBall: false);
        }

        private bool IsChargeKeyReleased(ChargeAction action)
        {
            return action switch
            {
                ChargeAction.GroundPass => !_passAction.IsPressed(),
                ChargeAction.ThroughBall => !_throughAction.IsPressed(),
                ChargeAction.Shot => !_shootAction.IsPressed(),
                ChargeAction.FinesseShot => !_shootAction.IsPressed(),
                _ => true
            };
        }

        private void ReleaseChargedAction()
        {
            float power01 = Mathf.Clamp(_chargeTimer / Mathf.Max(0.1f, _agent.Stats.MaxChargeTime), 0.12f, 1f);
            ChargeAction executed = _activeCharge;
            CancelCharge();

            switch (executed)
            {
                case ChargeAction.GroundPass:
                    _agent.Actions.ExecuteGroundPass(_lastAimDir, power01);
                    break;
                case ChargeAction.ThroughBall:
                    _agent.Actions.ExecuteThroughBall(_lastAimDir, power01);
                    break;
                case ChargeAction.Shot:
                    _agent.Actions.ExecutePowerShot(_lastAimDir, power01);
                    break;
                case ChargeAction.FinesseShot:
                    _agent.Actions.ExecuteFinesseShot(power01);
                    break;
            }
        }

        private void CancelCharge()
        {
            _activeCharge = ChargeAction.None;
            _chargeTimer = 0f;
        }
    }
}
```

#### Bước 3.2 — `Assets/_Project/Scripts/Core/TeamManager.cs`
> Điều phối toàn bộ đội hình 5 người `1-1-2-1`:
> - Quản lý đổi cầu thủ thông minh bằng `Q` (loại trừ GK trừ khi bắt buộc) và tự động đổi sang người nhận bóng.
> - **Anti-Clumping Coordinator:** mỗi khung hình khi mất bóng, chỉ gán **1 `PrimaryPresser`**, **1 `SecondaryCover`**, và **2 `ZonalMarker`** để triệt tiêu lỗi 4 AI cùng bu vào 1 quả bóng.

```csharp
using System;
using System.Collections.Generic;
using StrikeEleven.AI;
using StrikeEleven.Ball;
using StrikeEleven.Config;
using StrikeEleven.Player;
using UnityEngine;

namespace StrikeEleven.Core
{
    public class TeamManager : MonoBehaviour
    {
        private readonly List<PlayerAgent> _players = new List<PlayerAgent>(5);

        private TeamSide _side;
        private bool _isHumanTeam;
        private TeamManager _opponent;
        private BallPhysics _ball;
        private PitchConfigSO _pitch;
        private PlayerStatsSO _stats;
        private PlayerInputBrain _inputBrain;

        public TeamSide Side => _side;
        public bool IsHumanTeam => _isHumanTeam;
        public bool IsMatchPlayable { get; private set; }
        public IReadOnlyList<PlayerAgent> Players => _players;
        public PlayerAgent ActivePlayer { get; private set; }
        public PlayerInputBrain InputBrain => _inputBrain;
        public PlayerAgent BallCarrier => _ball != null && _ball.CurrentOwner != null && _ball.CurrentOwner.TeamSide == _side
            ? _ball.CurrentOwner
            : null;

        public event Action<PlayerAgent> OnActivePlayerChanged;

        public void Initialize(
            TeamSide side,
            bool isHumanTeam,
            TeamManager opponent,
            BallPhysics ball,
            PitchConfigSO pitch,
            PlayerStatsSO stats,
            PlayerInputBrain inputBrain)
        {
            _side = side;
            _isHumanTeam = isHumanTeam;
            _opponent = opponent;
            _ball = ball;
            _pitch = pitch;
            _stats = stats;
            _inputBrain = inputBrain;
        }

        public void SetOpponent(TeamManager opponent)
        {
            _opponent = opponent;
        }

        public void RegisterPlayers(List<PlayerAgent> players)
        {
            _players.Clear();
            _players.AddRange(players);
        }

        public void SetMatchPlayable(bool playable)
        {
            IsMatchPlayable = playable;
        }

        public void ResetFormation()
        {
            for (int i = 0; i < _players.Count; i++)
            {
                _players[i].RestoreDefaultAIBrain();
                _players[i].DefensiveRole = DefensiveAssignment.None;
                _players[i].ResetToKickoff();
            }

            if (_isHumanTeam)
            {
                PlayerAgent starter = FindByRole(PlayerRole.Forward) ?? (_players.Count > 0 ? _players[0] : null);
                if (starter != null) ForceActivePlayer(starter);
            }
            else
            {
                ActivePlayer = null;
            }
        }

        public void ForceActivePlayer(PlayerAgent target)
        {
            if (!_isHumanTeam || target == null || _inputBrain == null) return;
            if (ActivePlayer == target) return;

            if (ActivePlayer != null)
            {
                ActivePlayer.RestoreDefaultAIBrain();
            }

            ActivePlayer = target;
            ActivePlayer.SetBrain(_inputBrain);
            OnActivePlayerChanged?.Invoke(ActivePlayer);
        }

        public void NotifyPassSent(PlayerAgent receiver)
        {
            if (_isHumanTeam && receiver != null && receiver.TeamSide == _side)
            {
                ForceActivePlayer(receiver);
            }
        }

        public void NotifyPossessionGained(PlayerAgent owner)
        {
            if (owner == null || owner.TeamSide != _side) return;
            if (_isHumanTeam)
            {
                ForceActivePlayer(owner);
            }
        }

        public bool SwitchToBestDefender(PlayerAgent exclude = null)
        {
            if (!_isHumanTeam || _ball == null) return false;

            Vector3 refPos = _ball.Position + _ball.Velocity * 0.25f;
            PlayerAgent best = null;
            float bestDist = float.MaxValue;

            for (int i = 0; i < _players.Count; i++)
            {
                PlayerAgent p = _players[i];
                if (p == exclude || p.Role == PlayerRole.Goalkeeper) continue;

                float d = Vector3.Distance(p.transform.position, refPos);
                if (d < bestDist)
                {
                    bestDist = d;
                    best = p;
                }
            }

            if (best == null && exclude == null)
            {
                best = FindByRole(PlayerRole.Goalkeeper);
            }

            if (best != null)
            {
                ForceActivePlayer(best);
                return true;
            }
            return false;
        }

        public bool CommandTeammateForwardRun(PlayerAgent carrier, Vector3 aimDir)
        {
            if (_pitch == null) return false;
            int attackX = _pitch.GetAttackDirectionX(_side);

            PlayerAgent bestRunner = null;
            float bestScore = float.MinValue;

            for (int i = 0; i < _players.Count; i++)
            {
                PlayerAgent mate = _players[i];
                if (mate == carrier || mate.Role == PlayerRole.Goalkeeper) continue;

                Vector3 toMate = mate.transform.position - carrier.transform.position;
                toMate.y = 0f;
                float dist = toMate.magnitude;
                if (dist < 2.2f || dist > 26f) continue;

                float align = Vector3.Dot(aimDir, toMate / dist);
                float forwardBonus = (mate.transform.position.x - carrier.transform.position.x) * attackX;
                float score = align * 40f + forwardBonus * 1.8f - dist * 0.5f;

                if (score > bestScore)
                {
                    bestScore = score;
                    bestRunner = mate;
                }
            }

            if (bestRunner == null) return false;

            OutfieldAIBrain ai = bestRunner.GetComponent<OutfieldAIBrain>();
            if (ai != null)
            {
                ai.CommandForwardRun(3.0f);
                bestRunner.ShowForwardRunBadge(3.0f);
                return true;
            }
            return false;
        }

        public PlayerAgent FindByRole(PlayerRole role)
        {
            for (int i = 0; i < _players.Count; i++)
            {
                if (_players[i].Role == role) return _players[i];
            }
            return null;
        }

        private void Update()
        {
            if (!IsMatchPlayable || _ball == null) return;
            UpdateDefensiveAssignments();
        }

        /// <summary>
        /// Chống bu đàn ong (Anti-Clumping): chỉ 1 cầu thủ ép bóng trực tiếp (PrimaryPresser),
        /// 1 cầu thủ bọc lót (SecondaryCover), các cầu thủ còn lại kèm khu vực (ZonalMarker).
        /// </summary>
        private void UpdateDefensiveAssignments()
        {
            bool teamHasBall = BallCarrier != null;
            for (int i = 0; i < _players.Count; i++)
            {
                _players[i].DefensiveRole = DefensiveAssignment.None;
            }

            if (teamHasBall) return;

            var candidates = new List<PlayerAgent>(4);
            for (int i = 0; i < _players.Count; i++)
            {
                PlayerAgent p = _players[i];
                if (p.Role == PlayerRole.Goalkeeper || p.IsHumanControlled) continue;
                candidates.Add(p);
            }

            Vector3 ballPos = _ball.Position;
            candidates.Sort((a, b) =>
                Vector3.Distance(a.transform.position, ballPos)
                    .CompareTo(Vector3.Distance(b.transform.position, ballPos)));

            for (int i = 0; i < candidates.Count; i++)
            {
                if (i == 0) candidates[i].DefensiveRole = DefensiveAssignment.PrimaryPresser;
                else if (i == 1) candidates[i].DefensiveRole = DefensiveAssignment.SecondaryCover;
                else candidates[i].DefensiveRole = DefensiveAssignment.ZonalMarker;
            }
        }
    }
}
```

#### Bước 3.3 — `Assets/_Project/Scripts/AI/OutfieldAIBrain.cs`
> Bộ não FSM hợp nhất dùng chung cho cả **Đồng đội (Home)** và **Đối thủ (Away)**. Khi đội nhà mất bóng, AI chỉ lao vào tranh khi được `TeamManager` gán **`PrimaryPresser`**, nhờ đó đội hình giữ cự ly đẹp như FC Online.

```csharp
using StrikeEleven.Core;
using StrikeEleven.Player;
using UnityEngine;

namespace StrikeEleven.AI
{
    public class OutfieldAIBrain : MonoBehaviour, IPlayerBrain
    {
        private enum AIState
        {
            HoldFormation = 0,
            SupportCarrier = 1,
            MakingForwardRun = 2,
            PressBallCarrier = 3,
            CoverAndMark = 4,
            CarryAndDecide = 5,
            RecoverStamina = 6
        }

        private PlayerAgent _agent;
        private AIState _state = AIState.HoldFormation;
        private float _forwardRunTimer;
        private float _decisionTimer;
        private float _carryTimer;
        private bool _isRecovering;

        public bool IsHumanControlled => false;
        public float ChargeNormalized => 0f;
        public bool IsCharging => false;
        public bool IsFinesseModifierHeld => false;

        public void Bind(PlayerAgent agent)
        {
            _agent = agent;
        }

        public void OnActivated()
        {
            _decisionTimer = Random.Range(0.15f, 0.35f);
        }

        public void OnDeactivated()
        {
            _forwardRunTimer = 0f;
        }

        public void ResetState()
        {
            _state = AIState.HoldFormation;
            _forwardRunTimer = 0f;
            _decisionTimer = 0.25f;
            _carryTimer = 0f;
            _isRecovering = false;
        }

        public void CommandForwardRun(float duration)
        {
            _forwardRunTimer = Mathf.Max(_forwardRunTimer, duration);
            _state = AIState.MakingForwardRun;
        }

        public void Tick(float deltaTime)
        {
            if (_agent == null || _agent.Ball == null || _agent.Pitch == null) return;

            if (_forwardRunTimer > 0f)
            {
                _forwardRunTimer = Mathf.Max(0f, _forwardRunTimer - deltaTime);
            }

            UpdateRecoveryHysteresis();
            SelectState();
            ExecuteState(deltaTime);
        }

        private void UpdateRecoveryHysteresis()
        {
            float st = _agent.Motor.StaminaNormalized;
            if (!_isRecovering && st < 0.14f) _isRecovering = true;
            else if (_isRecovering && st > 0.36f) _isRecovering = false;
        }

        private void SelectState()
        {
            if (_agent.HasBall)
            {
                _state = AIState.CarryAndDecide;
                return;
            }

            if (_forwardRunTimer > 0f && _agent.Team.BallCarrier != null)
            {
                _state = AIState.MakingForwardRun;
                return;
            }

            if (_isRecovering && _agent.DefensiveRole != DefensiveAssignment.PrimaryPresser)
            {
                _state = AIState.RecoverStamina;
                return;
            }

            if (_agent.Team.BallCarrier != null)
            {
                _state = AIState.SupportCarrier;
                return;
            }

            if (_agent.Ball.IntendedReceiver == _agent)
            {
                _state = AIState.PressBallCarrier;
                return;
            }

            if (_agent.DefensiveRole == DefensiveAssignment.PrimaryPresser)
            {
                _state = AIState.PressBallCarrier;
            }
            else if (_agent.DefensiveRole == DefensiveAssignment.SecondaryCover ||
                     _agent.DefensiveRole == DefensiveAssignment.ZonalMarker)
            {
                _state = AIState.CoverAndMark;
            }
            else
            {
                _state = AIState.HoldFormation;
            }
        }

        private void ExecuteState(float dt)
        {
            int attackX = _agent.Pitch.GetAttackDirectionX(_agent.TeamSide);
            Vector3 ballPos = _agent.Ball.Position;
            Vector3 goalTarget = _agent.Pitch.GetTargetGoalCenter(_agent.TeamSide);
            Vector3 defendGoal = _agent.Pitch.GetDefendedGoalCenter(_agent.TeamSide);

            switch (_state)
            {
                case AIState.CarryAndDecide:
                    ExecuteCarryAndDecide(dt, attackX, goalTarget);
                    break;

                case AIState.MakingForwardRun:
                    {
                        Vector3 runTarget = new Vector3(
                            goalTarget.x - attackX * 5.0f,
                            0f,
                            Mathf.Clamp(_agent.FormationAnchor.z * 0.7f, -_agent.Pitch.HalfWidth + 2.5f, _agent.Pitch.HalfWidth - 2.5f));
                        MoveToward(runTarget, sprint: true, stopDist: 1.0f);
                        break;
                    }

                case AIState.SupportCarrier:
                    {
                        Vector3 anchor = _agent.FormationAnchor;
                        float ballShiftX = ballPos.x * 0.35f;
                        Vector3 target = new Vector3(anchor.x + ballShiftX + attackX * 3.5f, 0f, anchor.z + ballPos.z * 0.18f);
                        if (_agent.Role == PlayerRole.Defender)
                        {
                            target.x = Mathf.Lerp(defendGoal.x, ballPos.x, 0.38f);
                        }
                        MoveToward(_agent.Pitch.ClampToPitch(target, 1.8f), sprint: false, stopDist: 1.2f);
                        break;
                    }

                case AIState.PressBallCarrier:
                    {
                        Vector3 intercept = ballPos + _agent.Ball.Velocity * 0.18f;
                        intercept.y = 0f;
                        float dist = Vector3.Distance(_agent.transform.position, intercept);
                        bool shouldSprint = dist > 2.8f && !_isRecovering;
                        MoveToward(_agent.Pitch.ClampToPitch(intercept, 0.8f), shouldSprint, stopDist: 0.4f);

                        if (dist <= _agent.Stats.TackleRadius &&
                            _agent.Ball.CurrentOwner != null &&
                            _agent.Ball.CurrentOwner.TeamSide != _agent.TeamSide &&
                            _agent.Motor.CanTackle)
                        {
                            _agent.Actions.ExecuteStandingTackle(intercept - _agent.transform.position);
                        }
                        break;
                    }

                case AIState.CoverAndMark:
                    {
                        float coverLerp = _agent.DefensiveRole == DefensiveAssignment.SecondaryCover ? 0.52f : 0.35f;
                        Vector3 lane = Vector3.Lerp(defendGoal, ballPos, coverLerp);
                        Vector3 blended = Vector3.Lerp(_agent.FormationAnchor, lane, 0.6f);
                        blended.z = Mathf.Lerp(_agent.FormationAnchor.z, ballPos.z, _agent.DefensiveRole == DefensiveAssignment.SecondaryCover ? 0.45f : 0.2f);
                        MoveToward(_agent.Pitch.ClampToPitch(blended, 1.6f), sprint: false, stopDist: 1.0f);
                        break;
                    }

                case AIState.RecoverStamina:
                    MoveToward(_agent.FormationAnchor, sprint: false, stopDist: 1.8f);
                    break;

                default:
                    MoveToward(_agent.FormationAnchor, sprint: false, stopDist: 1.2f);
                    break;
            }
        }

        private void ExecuteCarryAndDecide(float dt, int attackX, Vector3 goalTarget)
        {
            _carryTimer += dt;
            _decisionTimer -= dt;

            // Dẫn bóng hướng về khung thành đối phương
            Vector3 toGoal = goalTarget - _agent.transform.position;
            toGoal.y = 0f;
            float distToGoal = toGoal.magnitude;
            Vector3 driveDir = toGoal.sqrMagnitude > 0.01f ? toGoal.normalized : new Vector3(attackX, 0f, 0f);
            _agent.Motor.SetMoveInput(driveDir, sprint: distToGoal > 12f && !_isRecovering, hasBall: true);

            if (_decisionTimer > 0f) return;
            _decisionTimer = Random.Range(0.28f, 0.52f);

            // 1. Sút ngay khi vào tầm nguy hiểm
            if (distToGoal < 15.5f)
            {
                bool useFinesse = Mathf.Abs(_agent.transform.position.z) > 4.2f && distToGoal > 8.5f;
                if (useFinesse)
                {
                    _agent.Actions.ExecuteFinesseShot(Random.Range(0.55f, 0.85f));
                }
                else
                {
                    float aimZ = Random.Range(-0.85f, 0.85f);
                    _agent.Actions.ExecutePowerShot(new Vector3(attackX, 0f, aimZ), Random.Range(0.55f, 0.9f));
                }
                _carryTimer = 0f;
                return;
            }

            // 2. Chuyền nếu có đối thủ áp sát < 3.6m hoặc đã cầm bóng > 1.8s
            bool underPressure = IsOpponentClose(3.8f);
            if (underPressure || _carryTimer > 1.85f)
            {
                PlayerAgent mate = _agent.Actions.FindBestPassTarget(driveDir, isThroughBall: distToGoal > 18f);
                if (mate != null)
                {
                    float power = Random.Range(0.45f, 0.78f);
                    if ((mate.transform.position.x - _agent.transform.position.x) * attackX > 5f)
                    {
                        _agent.Actions.ExecuteThroughBall(driveDir, power);
                    }
                    else
                    {
                        _agent.Actions.ExecuteGroundPass(driveDir, power);
                    }
                    _carryTimer = 0f;
                }
            }
        }

        private bool IsOpponentClose(float radius)
        {
            if (_agent.OpponentTeam == null) return false;
            var opps = _agent.OpponentTeam.Players;
            for (int i = 0; i < opps.Count; i++)
            {
                if (Vector3.Distance(_agent.transform.position, opps[i].transform.position) <= radius)
                {
                    return true;
                }
            }
            return false;
        }

        private void MoveToward(Vector3 target, bool sprint, float stopDist)
        {
            Vector3 diff = target - _agent.transform.position;
            diff.y = 0f;
            if (diff.magnitude <= stopDist)
            {
                _agent.Motor.SetMoveInput(Vector3.zero, false, false);
                return;
            }
            _agent.Motor.SetMoveInput(diff.normalized, sprint, false);
        }
    }
}
```

#### Bước 3.4 — `Assets/_Project/Scripts/AI/GoalkeeperAI.cs`
> Đầy đủ chu trình thủ môn chuyên nghiệp: **Khép góc theo đường phân giác → Dự đoán giao điểm tia bóng với vạch vôi → Bay người (`Dive`) → Bắt dính / Đẩy bóng → Giữ bóng `1.2s` → Tự chuyền phân phối lên đồng đội thoáng nhất**.

```csharp
using StrikeEleven.Core;
using StrikeEleven.Player;
using UnityEngine;

namespace StrikeEleven.AI
{
    public class GoalkeeperAI : MonoBehaviour, IPlayerBrain
    {
        private PlayerAgent _agent;
        private float _diveCooldownTimer;
        private float _holdTimer;
        private bool _holdingToDistribute;

        public bool IsHumanControlled => false;
        public float ChargeNormalized => 0f;
        public bool IsCharging => false;
        public bool IsFinesseModifierHeld => false;

        public void Bind(PlayerAgent agent)
        {
            _agent = agent;
        }

        public void OnActivated() { }

        public void OnDeactivated()
        {
            _holdingToDistribute = false;
            _holdTimer = 0f;
        }

        public void ResetState()
        {
            _diveCooldownTimer = 0f;
            _holdTimer = 0f;
            _holdingToDistribute = false;
        }

        public void Tick(float deltaTime)
        {
            if (_agent == null || _agent.Ball == null || _agent.Pitch == null || _agent.Stats == null) return;

            if (_diveCooldownTimer > 0f) _diveCooldownTimer = Mathf.Max(0f, _diveCooldownTimer - deltaTime);

            // Pha 1: Đang ôm bóng → giữ 1.2s rồi tự chuyền phân phối
            if (_agent.HasBall)
            {
                HandleDistribution(deltaTime);
                return;
            }

            _holdingToDistribute = false;
            _agent.SetHoldingBallInHands(false);

            Vector3 defendGoal = _agent.Pitch.GetDefendedGoalCenter(_agent.TeamSide);
            int attackX = _agent.Pitch.GetAttackDirectionX(_agent.TeamSide);
            Vector3 ballPos = _agent.Ball.Position;
            Vector3 ballVel = _agent.Ball.Velocity;

            // Pha 2: Phát hiện cú sút hướng về khung thành → dự đoán giao điểm & Dive
            if (!_agent.Ball.HasOwner && TryPredictGoalLineIntercept(defendGoal.x, attackX, ballPos, ballVel, out float interceptZ, out float tImpact))
            {
                float dz = interceptZ - _agent.transform.position.z;
                if (tImpact < 0.72f && Mathf.Abs(dz) > 0.6f && Mathf.Abs(dz) < 4.5f && _diveCooldownTimer <= 0f)
                {
                    _diveCooldownTimer = _agent.Stats.GkDiveCooldown;
                    _agent.Motor.ApplyDiveImpulse(new Vector3(0f, 0f, Mathf.Sign(dz)), _agent.Stats.GkDiveImpulse);
                    TryParryOrCatchBall(ballPos);
                    return;
                }

                Vector3 blockPos = _agent.Pitch.ClampToPenaltyBox(new Vector3(defendGoal.x + attackX * 1.4f, 0f, interceptZ), _agent.TeamSide, 0.55f);
                MoveGkToward(blockPos);
                TryParryOrCatchBall(ballPos);
                return;
            }

            // Pha 3: Khép góc theo phân giác nối tâm khung thành tới bóng
            Vector3 toBall = ballPos - defendGoal;
            toBall.y = 0f;
            float standDist = Mathf.Clamp(toBall.magnitude * 0.25f, 1.4f, 4.0f);
            Vector3 desired = defendGoal + toBall.normalized * standDist;
            desired.z = Mathf.Clamp(desired.z, -_agent.Pitch.GoalWidth * 0.48f, _agent.Pitch.GoalWidth * 0.48f);
            desired = _agent.Pitch.ClampToPenaltyBox(desired, _agent.TeamSide, 0.55f);

            MoveGkToward(desired);
            TryParryOrCatchBall(ballPos);
        }

        private void HandleDistribution(float dt)
        {
            if (!_holdingToDistribute)
            {
                _holdingToDistribute = true;
                _holdTimer = _agent.Stats.GkHoldDuration;
                _agent.SetHoldingBallInHands(true);
            }

            _agent.Motor.SetMoveInput(Vector3.zero, false, true);
            _holdTimer -= dt;
            if (_holdTimer > 0f) return;

            _holdingToDistribute = false;
            _agent.SetHoldingBallInHands(false);

            Vector3 forward = new Vector3(_agent.Pitch.GetAttackDirectionX(_agent.TeamSide), 0f, 0f);
            PlayerAgent mate = _agent.Actions.FindBestPassTarget(forward, isThroughBall: false);
            _agent.Actions.ExecuteGkClear(mate);
        }

        private bool TryPredictGoalLineIntercept(
            float goalLineX,
            int attackX,
            Vector3 ballPos,
            Vector3 ballVel,
            out float interceptZ,
            out float timeToLine)
        {
            interceptZ = 0f;
            timeToLine = 99f;

            // Bóng phải đang bay về phía khung thành mình (-attackX)
            if (ballVel.x * attackX >= -2.5f) return false;

            float dx = goalLineX - ballPos.x;
            timeToLine = dx / ballVel.x;
            if (timeToLine <= 0f || timeToLine > 1.8f) return false;

            interceptZ = ballPos.z + ballVel.z * timeToLine;
            return Mathf.Abs(interceptZ) <= _agent.Pitch.GoalWidth * 0.72f;
        }

        private void TryParryOrCatchBall(Vector3 ballPos)
        {
            if (!_agent.Ball.CanBeClaimedBy(_agent)) return;
            float dist = Vector3.Distance(_agent.transform.position, ballPos);
            if (dist > _agent.Stats.GkCatchRadius || ballPos.y > _agent.Pitch.GoalHeight + 0.25f) return;

            float ballSpeed = _agent.Ball.Velocity.magnitude;
            if (ballSpeed < 20f)
            {
                _agent.Ball.SetOwner(_agent, 0.2f);
                _agent.Team.NotifyPossessionGained(_agent);
            }
            else
            {
                // Bóng quá căng → đấm bóng dạt sang biên an toàn
                int attackX = _agent.Pitch.GetAttackDirectionX(_agent.TeamSide);
                float sideZ = ballPos.z >= 0f ? 1f : -1f;
                Vector3 parryDir = new Vector3(attackX * 0.65f, 0.35f, sideZ * 0.8f).normalized;
                _agent.Ball.Kick(_agent, parryDir * 14f, Vector3.zero, KickType.TackleDeflect, 0.5f, null);
            }
        }

        private void MoveGkToward(Vector3 target)
        {
            Vector3 diff = target - _agent.transform.position;
            diff.y = 0f;
            if (diff.magnitude < 0.22f)
            {
                _agent.Motor.SetMoveInput(Vector3.zero, false, false);
                return;
            }
            float speedRatio = Mathf.Clamp01(diff.magnitude / 1.5f);
            _agent.Motor.SetMoveInput(diff.normalized * speedRatio, sprint: true, hasBall: false);
        }
    }
}
```

---
### [x] Giai đoạn 4 — Match Loop, Broadcast Camera Proxy, HUD & One-Click Scene Builder

#### Bước 4.1 — `Assets/_Project/Scripts/Core/GoalTrigger.cs`
> Trigger lùi sâu sau vạch vôi (`|X| = 24 + ballRadius + 0.9`). Chỉ chấp nhận Layer `Ball` và chuyển quyền quyết định sang `MatchManager` (để chặn hoàn toàn lỗi cộng 2–3 bàn khi bóng nảy trong lưới).

```csharp
using StrikeEleven.Ball;
using UnityEngine;

namespace StrikeEleven.Core
{
    [RequireComponent(typeof(BoxCollider))]
    public class GoalTrigger : MonoBehaviour
    {
        [Tooltip("Đội đang bảo vệ khung thành này. Bóng vào đây => đội đối phương ghi bàn.")]
        [SerializeField] private TeamSide _defendingTeam;
        [SerializeField] private MatchManager _matchManager;

        private void Reset()
        {
            BoxCollider box = GetComponent<BoxCollider>();
            box.isTrigger = true;
        }

        public void Configure(TeamSide defendingTeam, MatchManager matchManager)
        {
            _defendingTeam = defendingTeam;
            _matchManager = matchManager;
            GetComponent<BoxCollider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_matchManager == null) return;
            BallPhysics ball = other.GetComponent<BallPhysics>();
            if (ball == null) return;

            TeamSide scoringTeam = _defendingTeam == TeamSide.Home ? TeamSide.Away : TeamSide.Home;
            _matchManager.ReportGoalScored(scoringTeam);
        }
    }
}
```

#### Bước 4.2 — `Assets/_Project/Scripts/Core/BroadcastCameraTarget.cs`
> Điểm proxy mượt mà nằm giữa **quả bóng (75%)** và **cầu thủ đang điều khiển (25%)**, bị giới hạn trong sân để `CinemachineCamera` không bao giờ quay ra ngoài khoảng không.

```csharp
using StrikeEleven.Ball;
using StrikeEleven.Config;
using UnityEngine;

namespace StrikeEleven.Core
{
    public class BroadcastCameraTarget : MonoBehaviour
    {
        [SerializeField] private BallPhysics _ball;
        [SerializeField] private TeamManager _homeTeam;
        [SerializeField] private PitchConfigSO _pitch;
        [SerializeField, Range(0f, 1f)] private float _ballWeight = 0.78f;
        [SerializeField] private float _smoothSpeed = 8f;

        public void Configure(BallPhysics ball, TeamManager homeTeam, PitchConfigSO pitch)
        {
            _ball = ball;
            _homeTeam = homeTeam;
            _pitch = pitch;
        }

        private void LateUpdate()
        {
            if (_ball == null || _pitch == null) return;

            Vector3 focus = _ball.Position;
            if (_homeTeam != null && _homeTeam.ActivePlayer != null)
            {
                focus = Vector3.Lerp(_homeTeam.ActivePlayer.transform.position, _ball.Position, _ballWeight);
            }

            // Giữ camera tập trung quanh vùng sân chơi, không vọt ra quá xa khán đài
            focus.x = Mathf.Clamp(focus.x, -_pitch.HalfLength + 4f, _pitch.HalfLength - 4f);
            focus.z = Mathf.Clamp(focus.z, -_pitch.HalfWidth + 4.5f, _pitch.HalfWidth - 4.5f);
            focus.y = 0.5f;

            transform.position = Vector3.Lerp(transform.position, focus, Time.deltaTime * _smoothSpeed);
        }
    }
}
```

#### Bước 4.3 — `Assets/_Project/Scripts/Core/MatchManager.cs`
> FSM chặt chẽ `PreMatchCountdown → KickOff → Playing → GoalCelebration → ResetPositions → FullTime`. Tự đồng bộ Layer Collision Matrix phòng vệ, xử lý Hit-stop `45ms` bằng `unscaledDeltaTime`, phát `CinemachineImpulseSource` khi sút căng/dội cột/ghi bàn, và hỗ trợ `Rematch()`.

```csharp
using System;
using System.Collections;
using StrikeEleven.Ball;
using StrikeEleven.Config;
using StrikeEleven.UI;
using Unity.Cinemachine;
using UnityEngine;

namespace StrikeEleven.Core
{
    public class MatchManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PitchConfigSO _pitch;
        [SerializeField] private MatchRulesSO _rules;
        [SerializeField] private BallPhysics _ball;
        [SerializeField] private TeamManager _homeTeam;
        [SerializeField] private TeamManager _awayTeam;
        [SerializeField] private MatchHUD _hud;
        [SerializeField] private CinemachineImpulseSource _impulseSource;
        [SerializeField] private ParticleSystem _goalConfetti;
        [SerializeField] private AudioSource _sfxSource;
        [SerializeField] private AudioClip _whistleClip;
        [SerializeField] private AudioClip _kickClip;
        [SerializeField] private AudioClip _postClip;
        [SerializeField] private AudioClip _goalCheerClip;

        public MatchState State { get; private set; } = MatchState.PreMatchCountdown;
        public int HomeScore { get; private set; }
        public int AwayScore { get; private set; }
        public int HomeShots { get; private set; }
        public int AwayShots { get; private set; }
        public float TimeRemaining { get; private set; }

        private float _stateTimer;
        private bool _goalLocked;
        private Coroutine _hitStopRoutine;

        public event Action<MatchState> OnStateChanged;

        private void Awake()
        {
            EnforceGoalTriggerCollisionMatrix();
            if (_impulseSource == null) _impulseSource = GetComponent<CinemachineImpulseSource>();
        }

        public void Configure(
            PitchConfigSO pitch,
            MatchRulesSO rules,
            BallPhysics ball,
            TeamManager homeTeam,
            TeamManager awayTeam,
            MatchHUD hud,
            CinemachineImpulseSource impulseSource)
        {
            _pitch = pitch;
            _rules = rules;
            _ball = ball;
            _homeTeam = homeTeam;
            _awayTeam = awayTeam;
            _hud = hud;
            _impulseSource = impulseSource;
        }

        private void OnEnable()
        {
            if (_ball != null)
            {
                _ball.OnBallKicked += HandleBallKicked;
                _ball.OnPostHit += HandlePostHit;
            }
        }

        private void OnDisable()
        {
            if (_ball != null)
            {
                _ball.OnBallKicked -= HandleBallKicked;
                _ball.OnPostHit -= HandlePostHit;
            }
        }

        private void Start()
        {
            StartNewMatch();
        }

        public void StartNewMatch()
        {
            Time.timeScale = 1f;
            HomeScore = 0;
            AwayScore = 0;
            HomeShots = 0;
            AwayShots = 0;
            TimeRemaining = _rules != null ? _rules.MatchDurationSeconds : 180f;
            _goalLocked = false;

            ResetPositionsAndBall();
            SetState(MatchState.PreMatchCountdown, _rules != null ? _rules.CountdownSeconds : 2.5f);
            _hud?.HideFullTime();
            _hud?.HideGoalBanner();
            _hud?.UpdateScoreAndClock(HomeScore, AwayScore, TimeRemaining);
        }

        public void Rematch()
        {
            StartNewMatch();
        }

        public void ReportGoalScored(TeamSide scoringTeam)
        {
            if (_goalLocked || (State != MatchState.Playing && State != MatchState.KickOff)) return;

            _goalLocked = true;
            if (scoringTeam == TeamSide.Home) HomeScore++;
            else AwayScore++;

            PlayClip(_goalCheerClip, 1f);
            GenerateImpulse(_rules != null ? _rules.GoalImpulse : 0.85f);

            if (_goalConfetti != null)
            {
                _goalConfetti.transform.position = _ball.Position + Vector3.up * 1.2f;
                _goalConfetti.Play();
            }

            _hud?.UpdateScoreAndClock(HomeScore, AwayScore, TimeRemaining);
            _hud?.ShowGoalBanner(scoringTeam);
            SetState(MatchState.GoalCelebration, _rules != null ? _rules.GoalCelebrationSeconds : 2.8f);
        }

        private void Update()
        {
            float dt = Time.deltaTime;

            switch (State)
            {
                case MatchState.PreMatchCountdown:
                    _stateTimer -= dt;
                    _hud?.ShowCountdown(Mathf.CeilToInt(Mathf.Max(0f, _stateTimer)));
                    if (_stateTimer <= 0f)
                    {
                        _hud?.HideCountdown();
                        PlayClip(_whistleClip, 0.9f);
                        SetState(MatchState.KickOff, 0.25f);
                    }
                    break;

                case MatchState.KickOff:
                    _stateTimer -= dt;
                    if (_stateTimer <= 0f || (_ball != null && _ball.Velocity.sqrMagnitude > 0.5f))
                    {
                        SetState(MatchState.Playing, 0f);
                    }
                    break;

                case MatchState.Playing:
                    TimeRemaining = Mathf.Max(0f, TimeRemaining - dt);
                    _hud?.UpdateScoreAndClock(HomeScore, AwayScore, TimeRemaining);
                    _hud?.UpdateActivePlayerHud(_homeTeam != null ? _homeTeam.ActivePlayer : null, _homeTeam != null ? _homeTeam.InputBrain : null);

                    if (TimeRemaining <= 0f)
                    {
                        FinishMatch();
                    }
                    break;

                case MatchState.GoalCelebration:
                    _stateTimer -= dt;
                    if (_stateTimer <= 0f)
                    {
                        _hud?.HideGoalBanner();
                        if (TimeRemaining <= 0.1f)
                        {
                            FinishMatch();
                        }
                        else
                        {
                            SetState(MatchState.ResetPositions, 0.15f);
                        }
                    }
                    break;

                case MatchState.ResetPositions:
                    _stateTimer -= dt;
                    if (_stateTimer <= 0f)
                    {
                        ResetPositionsAndBall();
                        _goalLocked = false;
                        PlayClip(_whistleClip, 0.85f);
                        SetState(MatchState.KickOff, 0.25f);
                    }
                    break;

                case MatchState.FullTime:
                    break;
            }
        }

        private void SetState(MatchState next, float timer)
        {
            State = next;
            _stateTimer = timer;
            bool playable = next == MatchState.KickOff || next == MatchState.Playing;
            _homeTeam?.SetMatchPlayable(playable);
            _awayTeam?.SetMatchPlayable(playable);
            OnStateChanged?.Invoke(next);
        }

        private void FinishMatch()
        {
            PlayClip(_whistleClip, 1f);
            SetState(MatchState.FullTime, 0f);
            _hud?.ShowFullTime(HomeScore, AwayScore, HomeShots, AwayShots);
        }

        private void ResetPositionsAndBall()
        {
            _ball?.ResetTo(Vector3.zero);
            _homeTeam?.ResetFormation();
            _awayTeam?.ResetFormation();
        }

        private void HandleBallKicked(Vector3 pos, KickType type, float power01)
        {
            PlayClip(_kickClip, Mathf.Lerp(0.45f, 1f, power01));

            if (type == KickType.PowerShot || type == KickType.FinesseShot)
            {
                if (_ball.LastKicker != null)
                {
                    if (_ball.LastKicker.TeamSide == TeamSide.Home) HomeShots++;
                    else AwayShots++;
                }

                if (power01 >= 0.55f)
                {
                    GenerateImpulse((_rules != null ? _rules.HeavyShotImpulse : 0.35f) * power01);
                    TriggerHitStop(_rules != null ? _rules.HitStopSeconds : 0.045f);
                }
            }
        }

        private void HandlePostHit(Vector3 point, float intensity01)
        {
            PlayClip(_postClip, intensity01);
            GenerateImpulse((_rules != null ? _rules.PostHitImpulse : 0.45f) * intensity01);
        }

        private void GenerateImpulse(float amplitude)
        {
            if (_impulseSource != null)
            {
                _impulseSource.GenerateImpulse(amplitude);
            }
        }

        private void TriggerHitStop(float duration)
        {
            if (_hitStopRoutine != null) StopCoroutine(_hitStopRoutine);
            _hitStopRoutine = StartCoroutine(HitStopCoroutine(duration));
        }

        private IEnumerator HitStopCoroutine(float duration)
        {
            Time.timeScale = _rules != null ? _rules.HitStopTimeScale : 0.12f;
            yield return new WaitForSecondsRealtime(duration);
            Time.timeScale = 1f;
            _hitStopRoutine = null;
        }

        private void PlayClip(AudioClip clip, float volume)
        {
            if (_sfxSource != null && clip != null)
            {
                _sfxSource.PlayOneShot(clip, Mathf.Clamp01(volume));
            }
        }

        private void EnforceGoalTriggerCollisionMatrix()
        {
            int triggerLayer = LayerMask.NameToLayer("GoalTrigger");
            int ballLayer = LayerMask.NameToLayer("Ball");
            if (triggerLayer < 0 || ballLayer < 0) return;

            for (int layer = 0; layer < 32; layer++)
            {
                Physics.IgnoreLayerCollision(triggerLayer, layer, layer != ballLayer);
            }
        }
    }
}
```

#### Bước 4.4 — `Assets/_Project/Scripts/UI/MatchHUD.cs`
> Dùng **uGUI + TextMeshPro**. Mọi màu đều lấy từ `Palette.cs`. Banner **`GOAL!`** hoạt ảnh bằng `Time.unscaledDeltaTime` (đường cong `OutBack`) để không bị đơ nếu trùng thời điểm hit-stop/pause.

```csharp
using System.Collections;
using StrikeEleven.Core;
using StrikeEleven.Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StrikeEleven.UI
{
    public class MatchHUD : MonoBehaviour
    {
        [Header("Top Scoreboard")]
        [SerializeField] private TextMeshProUGUI _scoreText;
        [SerializeField] private TextMeshProUGUI _clockText;

        [Header("Active Player Power & Stamina")]
        [SerializeField] private Image _staminaFill;
        [SerializeField] private Image _powerFill;
        [SerializeField] private GameObject _powerBarRoot;
        [SerializeField] private TextMeshProUGUI _finesseBadge;

        [Header("Center Overlays")]
        [SerializeField] private TextMeshProUGUI _countdownText;
        [SerializeField] private RectTransform _goalBannerRoot;
        [SerializeField] private TextMeshProUGUI _goalBannerText;

        [Header("Full Time Modal")]
        [SerializeField] private GameObject _fullTimePanel;
        [SerializeField] private TextMeshProUGUI _fullTimeScoreText;
        [SerializeField] private TextMeshProUGUI _fullTimeStatsText;
        [SerializeField] private Button _rematchButton;

        private MatchManager _matchManager;
        private Coroutine _goalAnimRoutine;

        public void Wire(
            MatchManager matchManager,
            TextMeshProUGUI scoreText,
            TextMeshProUGUI clockText,
            Image staminaFill,
            Image powerFill,
            GameObject powerBarRoot,
            TextMeshProUGUI finesseBadge,
            TextMeshProUGUI countdownText,
            RectTransform goalBannerRoot,
            TextMeshProUGUI goalBannerText,
            GameObject fullTimePanel,
            TextMeshProUGUI fullTimeScoreText,
            TextMeshProUGUI fullTimeStatsText,
            Button rematchButton)
        {
            _matchManager = matchManager;
            _scoreText = scoreText;
            _clockText = clockText;
            _staminaFill = staminaFill;
            _powerFill = powerFill;
            _powerBarRoot = powerBarRoot;
            _finesseBadge = finesseBadge;
            _countdownText = countdownText;
            _goalBannerRoot = goalBannerRoot;
            _goalBannerText = goalBannerText;
            _fullTimePanel = fullTimePanel;
            _fullTimeScoreText = fullTimeScoreText;
            _fullTimeStatsText = fullTimeStatsText;
            _rematchButton = rematchButton;
        }

        private void Awake()
        {
            if (_matchManager == null) _matchManager = FindFirstObjectByType<MatchManager>();
            if (_rematchButton != null)
            {
                _rematchButton.onClick.RemoveAllListeners();
                _rematchButton.onClick.AddListener(OnRematchClicked);
            }
        }

        public void UpdateScoreAndClock(int homeScore, int awayScore, float timeRemaining)
        {
            if (_scoreText != null) _scoreText.text = $"XANH  {homeScore} - {awayScore}  ĐỎ";

            if (_clockText != null)
            {
                int sec = Mathf.CeilToInt(Mathf.Max(0f, timeRemaining));
                int m = sec / 60;
                int s = sec % 60;
                _clockText.text = $"{m:00}:{s:00}";
            }
        }

        public void UpdateActivePlayerHud(PlayerAgent activePlayer, PlayerInputBrain input)
        {
            if (_staminaFill != null && activePlayer != null)
            {
                _staminaFill.fillAmount = Mathf.Lerp(
                    _staminaFill.fillAmount,
                    activePlayer.Motor.StaminaNormalized,
                    Time.deltaTime * 10f);
            }

            bool charging = input != null && input.IsCharging;
            if (_powerBarRoot != null) _powerBarRoot.SetActive(charging);

            if (charging && _powerFill != null)
            {
                float p = input.ChargeNormalized;
                _powerFill.fillAmount = p;
                _powerFill.color = p < 0.5f
                    ? Color.Lerp(Palette.PowerLow, Palette.PowerMid, p * 2f)
                    : Color.Lerp(Palette.PowerMid, Palette.PowerHigh, (p - 0.5f) * 2f);
            }

            if (_finesseBadge != null)
            {
                _finesseBadge.gameObject.SetActive(input != null && input.IsFinesseModifierHeld);
            }
        }

        public void ShowCountdown(int number)
        {
            if (_countdownText == null) return;
            _countdownText.gameObject.SetActive(true);
            _countdownText.text = number > 0 ? number.ToString() : "KICK OFF!";
        }

        public void HideCountdown()
        {
            if (_countdownText != null) _countdownText.gameObject.SetActive(false);
        }

        public void ShowGoalBanner(TeamSide scoringTeam)
        {
            if (_goalBannerRoot == null || _goalBannerText == null) return;

            _goalBannerText.text = scoringTeam == TeamSide.Home ? "GOAL!  XANH GHI BÀN!" : "GOAL!  ĐỎ GHI BÀN!";
            _goalBannerText.color = scoringTeam == TeamSide.Home ? Palette.AccentGold : Palette.AwayPrimary;
            _goalBannerRoot.gameObject.SetActive(true);

            if (_goalAnimRoutine != null) StopCoroutine(_goalAnimRoutine);
            _goalAnimRoutine = StartCoroutine(AnimateGoalBanner());
        }

        public void HideGoalBanner()
        {
            if (_goalAnimRoutine != null)
            {
                StopCoroutine(_goalAnimRoutine);
                _goalAnimRoutine = null;
            }
            if (_goalBannerRoot != null) _goalBannerRoot.gameObject.SetActive(false);
        }

        public void ShowFullTime(int homeScore, int awayScore, int homeShots, int awayShots)
        {
            if (_fullTimePanel == null) return;
            _fullTimePanel.SetActive(true);

            string result = homeScore > awayScore ? "CHIẾN THẮNG!"
                : homeScore < awayScore ? "THẤT BẠI"
                : "HÒA";

            if (_fullTimeScoreText != null)
                _fullTimeScoreText.text = $"{result}\nXANH  {homeScore} - {awayScore}  ĐỎ";
            if (_fullTimeStatsText != null)
                _fullTimeStatsText.text = $"Cú sút:  {homeShots}  -  {awayShots}";
        }

        public void HideFullTime()
        {
            if (_fullTimePanel != null) _fullTimePanel.SetActive(false);
        }

        private void OnRematchClicked()
        {
            _matchManager?.Rematch();
        }

        private IEnumerator AnimateGoalBanner()
        {
            const float duration = 0.38f;
            float t = 0f;
            while (t < 1f)
            {
                t += Time.unscaledDeltaTime / duration;
                float s = EaseOutBack(Mathf.Clamp01(t));
                _goalBannerRoot.localScale = new Vector3(s, s, 1f);
                yield return null;
            }
            _goalBannerRoot.localScale = Vector3.one;
            _goalAnimRoutine = null;
        }

        private static float EaseOutBack(float x)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            return 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
        }
    }
}
```

#### Bước 4.5 — `Assets/_Project/Scripts/Editor/StrikeElevenSceneBuilder.cs`
> Công cụ **1-Click Builder** giải quyết triệt để lỗi kéo sót 40+ reference trong Inspector. Sau khi chép toàn bộ script ở trên vào đúng thư mục và Unity biên dịch xong, chọn menu **`StrikeEleven → Build 5v5 Vertical Slice Scene`** để sinh toàn bộ `ScriptableObjects`, `Materials`, `PhysicsMaterials`, Layers/Tags, Sân `48×30`, Khung thành dày chống xuyên, 10 Cầu thủ ghép primitive có visor chỉ hướng, Broadcast Camera CM3, HUD uGUI/TMP và lưu thẳng vào `Assets/_Project/Scenes/Match5v5.unity`.

```csharp
#if UNITY_EDITOR
using System.Collections.Generic;
using StrikeEleven.AI;
using StrikeEleven.Ball;
using StrikeEleven.Config;
using StrikeEleven.Core;
using StrikeEleven.Player;
using StrikeEleven.UI;
using TMPro;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace StrikeEleven.Editor
{
    public static class StrikeElevenSceneBuilder
    {
        private const string RootPath = "Assets/_Project";
        private const string ScenePath = RootPath + "/Scenes/Match5v5.unity";

        [MenuItem("StrikeEleven/Build 5v5 Vertical Slice Scene")]
        public static void BuildScene()
        {
            EnsureFolders();
            SetupTagsAndLayers();
            ConfigureCollisionMatrix();

            // 1. Tạo ScriptableObject Configs
            var pitch = CreateOrLoadAsset<PitchConfigSO>(RootPath + "/ScriptableObjects/PitchConfig.asset");
            var ballCfg = CreateOrLoadAsset<BallPhysicsConfigSO>(RootPath + "/ScriptableObjects/BallPhysicsConfig.asset");
            var stats = CreateOrLoadAsset<PlayerStatsSO>(RootPath + "/ScriptableObjects/PlayerStats.asset");
            var rules = CreateOrLoadAsset<MatchRulesSO>(RootPath + "/ScriptableObjects/MatchRules.asset");

            // 2. Tạo Materials URP & PhysicsMaterials
            var matTurfLight = CreateUrpMat("Mat_TurfLight", Palette.TurfLight, 0.08f);
            var matTurfDark = CreateUrpMat("Mat_TurfDark", Palette.TurfDark, 0.08f);
            var matSurround = CreateUrpMat("Mat_Surround", Palette.SurroundGrass, 0.05f);
            var matLine = CreateUrpMat("Mat_Line", Palette.ChalkWhite, 0.1f);
            var matPost = CreateUrpMat("Mat_GoalPost", Palette.GoalPost, 0.4f);
            var matNet = CreateUrpTransparentMat("Mat_GoalNet", Palette.GoalNet);
            var matBall = CreateUrpMat("Mat_Ball", Palette.BallWhite, 0.35f);
            var matShadow = CreateUrpTransparentMat("Mat_ShadowBlob", Palette.ShadowBlob);
            var matRing = CreateUrpMat("Mat_ActiveRing", Palette.ActiveRing, 0.25f, emission: true);
            var matRunBadge = CreateUrpMat("Mat_RunBadge", Palette.RunIndicator, 0.2f, emission: true);
            var matSkin = CreateUrpMat("Mat_Skin", Palette.SkinTone, 0.15f);
            var matVisor = CreateUrpMat("Mat_Visor", Palette.VisorGlow, 0.5f, emission: true);

            var pmBall = CreateOrLoadPhysicsMat("BallPhysics", 0.25f, 0.20f, 0.62f, PhysicsMaterialCombine.Maximum);
            var pmPitch = CreateOrLoadPhysicsMat("PitchPhysics", 0.45f, 0.40f, 0.15f, PhysicsMaterialCombine.Average);
            var pmNet = CreateOrLoadPhysicsMat("NetPhysics", 0.60f, 0.60f, 0.12f, PhysicsMaterialCombine.Minimum);

            // 3. Tạo Scene sạch
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "Match5v5";

            // 4. Ánh sáng chiều ấm + sương nhẹ
            BuildLightingAndSky();

            // 5. Sân cỏ, vạch vôi, tường Arcade & 2 Khung thành
            BuildPitch(pitch, matTurfLight, matTurfDark, matSurround, matLine, pmPitch);
            BuildArcadeWalls(pitch, pmNet);

            // 6. Core Systems
            var systemsRoot = new GameObject("--- SYSTEMS ---");
            var matchManager = new GameObject("MatchManager").AddComponent<MatchManager>();
            matchManager.transform.SetParent(systemsRoot.transform);
            var impulseSource = matchManager.gameObject.AddComponent<CinemachineImpulseSource>();
            var audioSource = matchManager.gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;

            BuildGoal(pitch, TeamSide.Home, matPost, matNet, pmNet, matchManager);
            BuildGoal(pitch, TeamSide.Away, matPost, matNet, pmNet, matchManager);

            // 7. Quả bóng + Shadow Blob + Trail
            BallPhysics ball = BuildBall(ballCfg, pitch, matBall, matShadow, pmBall);

            // 8. Hai đội bóng 5v5
            var inputBrain = new GameObject("PlayerInputBrain").AddComponent<PlayerInputBrain>();
            inputBrain.transform.SetParent(systemsRoot.transform);

            var homeTeam = new GameObject("Team_Home").AddComponent<TeamManager>();
            homeTeam.transform.SetParent(systemsRoot.transform);
            var awayTeam = new GameObject("Team_Away").AddComponent<TeamManager>();
            awayTeam.transform.SetParent(systemsRoot.transform);

            homeTeam.Initialize(TeamSide.Home, true, awayTeam, ball, pitch, stats, inputBrain);
            awayTeam.Initialize(TeamSide.Away, false, homeTeam, ball, pitch, stats, null);

            homeTeam.RegisterPlayers(SpawnSquad(TeamSide.Home, homeTeam, awayTeam, ball, pitch, ballCfg, stats, matSkin, matVisor, matRing, matRunBadge));
            awayTeam.RegisterPlayers(SpawnSquad(TeamSide.Away, awayTeam, homeTeam, ball, pitch, ballCfg, stats, matSkin, matVisor, matRing, matRunBadge));

            // 9. Broadcast Camera Rig (Cinemachine 3)
            BuildBroadcastCamera(ball, homeTeam, pitch);

            // 10. HUD uGUI + TextMeshPro + EventSystem (InputSystemUIInputModule)
            MatchHUD hud = BuildHud(matchManager);
            EnsureEventSystem();

            // 11. Wire MatchManager
            matchManager.Configure(pitch, rules, ball, homeTeam, awayTeam, hud, impulseSource);
            var mmSo = new SerializedObject(matchManager);
            mmSo.FindProperty("_sfxSource").objectReferenceValue = audioSource;
            mmSo.ApplyModifiedPropertiesWithoutUndo();

            AssetDatabase.SaveAssets();
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log($"[StrikeEleven] Đã dựng xong Scene 5v5 tại {ScenePath}. Nhấn Play để chơi ngay!");
        }

        private static void EnsureFolders()
        {
            string[] dirs =
            {
                RootPath + "/Scenes",
                RootPath + "/Materials",
                RootPath + "/ScriptableObjects",
                RootPath + "/Prefabs",
                RootPath + "/Audio"
            };
            foreach (string dir in dirs)
            {
                if (AssetDatabase.IsValidFolder(dir)) continue;
                string parent = System.IO.Path.GetDirectoryName(dir)?.Replace("\\", "/");
                string name = System.IO.Path.GetFileName(dir);
                if (!string.IsNullOrEmpty(parent) && !string.IsNullOrEmpty(name))
                    AssetDatabase.CreateFolder(parent, name);
            }
        }

        private static void SetupTagsAndLayers()
        {
            var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            var tagsProp = tagManager.FindProperty("tags");
            string[] neededTags = { "Ball", "PlayerHome", "PlayerAway", "GoalHome", "GoalAway" };
            foreach (string t in neededTags) AddTagIfMissing(tagsProp, t);

            var layersProp = tagManager.FindProperty("layers");
            SetLayer(layersProp, 6, "Pitch");
            SetLayer(layersProp, 7, "Ball");
            SetLayer(layersProp, 8, "Player");
            SetLayer(layersProp, 9, "GoalNet");
            SetLayer(layersProp, 10, "GoalTrigger");
            SetLayer(layersProp, 11, "Boundary");

            tagManager.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void AddTagIfMissing(SerializedProperty tagsProp, string tag)
        {
            for (int i = 0; i < tagsProp.arraySize; i++)
            {
                if (tagsProp.GetArrayElementAtIndex(i).stringValue == tag) return;
            }
            int idx = tagsProp.arraySize;
            tagsProp.InsertArrayElementAtIndex(idx);
            tagsProp.GetArrayElementAtIndex(idx).stringValue = tag;
        }

        private static void SetLayer(SerializedProperty layersProp, int index, string name)
        {
            if (index >= 0 && index < layersProp.arraySize)
                layersProp.GetArrayElementAtIndex(index).stringValue = name;
        }

        private static void ConfigureCollisionMatrix()
        {
            int triggerLayer = LayerMask.NameToLayer("GoalTrigger");
            int ballLayer = LayerMask.NameToLayer("Ball");
            if (triggerLayer < 0 || ballLayer < 0) return;

            for (int i = 0; i < 32; i++)
            {
                Physics.IgnoreLayerCollision(triggerLayer, i, i != ballLayer);
            }
        }

        private static T CreateOrLoadAsset<T>(string path) where T : ScriptableObject
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(asset, path);
            }
            return asset;
        }

        private static Material CreateUrpMat(string name, Color color, float smoothness, bool emission = false)
        {
            string path = $"{RootPath}/Materials/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.SetColor("_BaseColor", color);
            mat.SetFloat("_Smoothness", smoothness);
            if (emission)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", color * 1.6f);
            }
            return mat;
        }

        private static Material CreateUrpTransparentMat(string name, Color color)
        {
            var mat = CreateUrpMat(name, color, 0.1f, false);
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f);
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.renderQueue = 3000;
            return mat;
        }

        private static PhysicsMaterial CreateOrLoadPhysicsMat(
            string name, float dynFric, float statFric, float bounce, PhysicsMaterialCombine bounceCombine)
        {
            string path = $"{RootPath}/Materials/{name}.physicsMaterial";
            var pm = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(path);
            if (pm == null)
            {
                pm = new PhysicsMaterial(name);
                AssetDatabase.CreateAsset(pm, path);
            }
            pm.dynamicFriction = dynFric;
            pm.staticFriction = statFric;
            pm.bounciness = bounce;
            pm.frictionCombine = PhysicsMaterialCombine.Average;
            pm.bounceCombine = bounceCombine;
            return pm;
        }

        private static void BuildLightingAndSky()
        {
            var sunGo = new GameObject("SunLight");
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = Palette.SunWarm;
            sun.intensity = 1.25f;
            sun.shadows = LightShadows.Soft;
            sunGo.transform.rotation = Quaternion.Euler(46f, -32f, 0f);

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = Color.Lerp(Palette.FogCool, Palette.TurfLight, 0.25f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = Palette.FogCool;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 60f;
            RenderSettings.fogEndDistance = 135f;
        }

        private static void BuildPitch(
            PitchConfigSO pitch, Material turfLight, Material turfDark, Material surround, Material lineMat, PhysicsMaterial pmPitch)
        {
            var root = new GameObject("Pitch_Environment");

            // Mặt va chạm chính (mặt trên đúng Y = 0)
            var floorCol = new GameObject("PitchCollider");
            floorCol.transform.SetParent(root.transform);
            floorCol.layer = LayerMask.NameToLayer("Pitch");
            var box = floorCol.AddComponent<BoxCollider>();
            box.center = new Vector3(0f, -0.5f, 0f);
            box.size = new Vector3(pitch.HalfLength * 2f + 16f, 1f, pitch.HalfWidth * 2f + 16f);
            box.material = pmPitch;

            // Nền cỏ viền ngoài sân
            var outer = GameObject.CreatePrimitive(PrimitiveType.Cube);
            outer.name = "SurroundGrass";
            outer.transform.SetParent(root.transform);
            outer.transform.position = new Vector3(0f, -0.06f, 0f);
            outer.transform.localScale = new Vector3(pitch.HalfLength * 2f + 22f, 0.1f, pitch.HalfWidth * 2f + 22f);
            outer.GetComponent<Renderer>().sharedMaterial = surround;
            Object.DestroyImmediate(outer.GetComponent<Collider>());

            // Sọc cỏ sân đấu (12 sọc)
            int stripes = 12;
            float stripeWidth = (pitch.HalfLength * 2f) / stripes;
            for (int i = 0; i < stripes; i++)
            {
                var s = GameObject.CreatePrimitive(PrimitiveType.Cube);
                s.name = $"TurfStripe_{i}";
                s.transform.SetParent(root.transform);
                float x = -pitch.HalfLength + stripeWidth * (i + 0.5f);
                s.transform.position = new Vector3(x, -0.01f, 0f);
                s.transform.localScale = new Vector3(stripeWidth, 0.02f, pitch.HalfWidth * 2f);
                s.GetComponent<Renderer>().sharedMaterial = i % 2 == 0 ? turfLight : turfDark;
                Object.DestroyImmediate(s.GetComponent<Collider>());
            }

            // Vạch biên & vạch giữa sân
            float w = 0.16f;
            CreateLine(root.transform, "Line_Center", new Vector3(0f, 0.015f, 0f), new Vector3(w, 0.01f, pitch.HalfWidth * 2f), lineMat);
            CreateLine(root.transform, "Line_Top", new Vector3(0f, 0.015f, pitch.HalfWidth), new Vector3(pitch.HalfLength * 2f, 0.01f, w), lineMat);
            CreateLine(root.transform, "Line_Bottom", new Vector3(0f, 0.015f, -pitch.HalfWidth), new Vector3(pitch.HalfLength * 2f, 0.01f, w), lineMat);
            CreateLine(root.transform, "Line_Left", new Vector3(-pitch.HalfLength, 0.015f, 0f), new Vector3(w, 0.01f, pitch.HalfWidth * 2f), lineMat);
            CreateLine(root.transform, "Line_Right", new Vector3(pitch.HalfLength, 0.015f, 0f), new Vector3(w, 0.01f, pitch.HalfWidth * 2f), lineMat);

            // Vạch vòng cấm 2 bên
            BuildBoxLines(root.transform, pitch, -1f, w, lineMat);
            BuildBoxLines(root.transform, pitch, 1f, w, lineMat);
        }

        private static void BuildBoxLines(Transform parent, PitchConfigSO pitch, float sideSign, float w, Material mat)
        {
            float frontX = sideSign * (pitch.HalfLength - pitch.PenaltyBoxLength);
            float midX = sideSign * (pitch.HalfLength - pitch.PenaltyBoxLength * 0.5f);
            float halfZ = pitch.PenaltyBoxWidth * 0.5f;
            CreateLine(parent, $"BoxFront_{sideSign}", new Vector3(frontX, 0.015f, 0f), new Vector3(w, 0.01f, pitch.PenaltyBoxWidth), mat);
            CreateLine(parent, $"BoxTop_{sideSign}", new Vector3(midX, 0.015f, halfZ), new Vector3(pitch.PenaltyBoxLength, 0.01f, w), mat);
            CreateLine(parent, $"BoxBot_{sideSign}", new Vector3(midX, 0.015f, -halfZ), new Vector3(pitch.PenaltyBoxLength, 0.01f, w), mat);
        }

        private static void CreateLine(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent);
            go.transform.position = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            Object.DestroyImmediate(go.GetComponent<Collider>());
        }

        private static void BuildArcadeWalls(PitchConfigSO pitch, PhysicsMaterial pmWall)
        {
            var root = new GameObject("ArcadeWalls");
            int layer = LayerMask.NameToLayer("Boundary");
            float wallH = 6f;
            float sideLen = pitch.HalfWidth - pitch.GoalWidth * 0.5f;

            CreateWall(root.transform, "Wall_TopZ", new Vector3(0f, wallH * 0.5f, pitch.HalfWidth + 0.35f), new Vector3(pitch.HalfLength * 2f + 2f, wallH, 0.7f), layer, pmWall);
            CreateWall(root.transform, "Wall_BotZ", new Vector3(0f, wallH * 0.5f, -pitch.HalfWidth - 0.35f), new Vector3(pitch.HalfLength * 2f + 2f, wallH, 0.7f), layer, pmWall);

            // Chừa khoảng trống ngay miệng khung thành
            foreach (float xSign in new[] { -1f, 1f })
            {
                float wx = xSign * (pitch.HalfLength + 0.35f);
                CreateWall(root.transform, $"Wall_End_{xSign}_Top", new Vector3(wx, wallH * 0.5f, pitch.GoalWidth * 0.5f + sideLen * 0.5f), new Vector3(0.7f, wallH, sideLen), layer, pmWall);
                CreateWall(root.transform, $"Wall_End_{xSign}_Bot", new Vector3(wx, wallH * 0.5f, -pitch.GoalWidth * 0.5f - sideLen * 0.5f), new Vector3(0.7f, wallH, sideLen), layer, pmWall);
                CreateWall(root.transform, $"Wall_End_{xSign}_AboveGoal", new Vector3(wx, pitch.GoalHeight + (wallH - pitch.GoalHeight) * 0.5f, 0f), new Vector3(0.7f, wallH - pitch.GoalHeight, pitch.GoalWidth), layer, pmWall);
            }
        }

        private static void CreateWall(Transform parent, string name, Vector3 pos, Vector3 size, int layer, PhysicsMaterial pm)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent);
            go.transform.position = pos;
            go.layer = layer;
            var col = go.AddComponent<BoxCollider>();
            col.size = size;
            col.material = pm;
        }

        private static void BuildGoal(PitchConfigSO pitch, TeamSide defendingTeam, Material postMat, Material netMat, PhysicsMaterial pmNet, MatchManager mm)
        {
            float outSign = defendingTeam == TeamSide.Home ? -1f : 1f;
            float goalX = outSign * pitch.HalfLength;
            var root = new GameObject(defendingTeam == TeamSide.Home ? "Goal_Home_Blue" : "Goal_Away_Red");
            root.tag = defendingTeam == TeamSide.Home ? "GoalHome" : "GoalAway";
            int netLayer = LayerMask.NameToLayer("GoalNet");

            float hw = pitch.GoalWidth * 0.5f;
            float t = pitch.PostThickness;
            float d = pitch.GoalDepth;
            float nt = pitch.NetWallThickness;

            CreateSolidPart(root.transform, "Post_L", new Vector3(goalX, pitch.GoalHeight * 0.5f, -hw), new Vector3(t, pitch.GoalHeight, t), postMat, netLayer, pmNet);
            CreateSolidPart(root.transform, "Post_R", new Vector3(goalX, pitch.GoalHeight * 0.5f, hw), new Vector3(t, pitch.GoalHeight, t), postMat, netLayer, pmNet);
            CreateSolidPart(root.transform, "Crossbar", new Vector3(goalX, pitch.GoalHeight, 0f), new Vector3(t, t, pitch.GoalWidth + t), postMat, netLayer, pmNet);

            // Lưới dày 0.35m chặn bóng xuyên lưới
            CreateSolidPart(root.transform, "Net_Back", new Vector3(goalX + outSign * (d + nt * 0.5f), pitch.GoalHeight * 0.5f, 0f), new Vector3(nt, pitch.GoalHeight, pitch.GoalWidth + nt), netMat, netLayer, pmNet);
            CreateSolidPart(root.transform, "Net_Top", new Vector3(goalX + outSign * d * 0.5f, pitch.GoalHeight + nt * 0.5f, 0f), new Vector3(d, nt, pitch.GoalWidth), netMat, netLayer, pmNet);
            CreateSolidPart(root.transform, "Net_SideL", new Vector3(goalX + outSign * d * 0.5f, pitch.GoalHeight * 0.5f, -hw - nt * 0.5f), new Vector3(d, pitch.GoalHeight, nt), netMat, netLayer, pmNet);
            CreateSolidPart(root.transform, "Net_SideR", new Vector3(goalX + outSign * d * 0.5f, pitch.GoalHeight * 0.5f, hw + nt * 0.5f), new Vector3(d, pitch.GoalHeight, nt), netMat, netLayer, pmNet);

            // Trigger ghi bàn lùi sâu sau vạch vôi
            var trigGo = new GameObject("GoalTrigger");
            trigGo.transform.SetParent(root.transform);
            trigGo.transform.position = new Vector3(goalX + outSign * (0.22f + d * 0.45f), pitch.GoalHeight * 0.5f, 0f);
            trigGo.layer = LayerMask.NameToLayer("GoalTrigger");
            var trigBox = trigGo.AddComponent<BoxCollider>();
            trigBox.size = new Vector3(d * 0.85f, pitch.GoalHeight * 0.92f, pitch.GoalWidth - 0.3f);
            trigBox.isTrigger = true;
            trigGo.AddComponent<GoalTrigger>().Configure(defendingTeam, mm);
        }

        private static void CreateSolidPart(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat, int layer, PhysicsMaterial pm)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent);
            go.transform.position = pos;
            go.transform.localScale = scale;
            go.layer = layer;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            go.GetComponent<BoxCollider>().material = pm;
        }

        private static BallPhysics BuildBall(BallPhysicsConfigSO cfg, PitchConfigSO pitch, Material ballMat, Material shadowMat, PhysicsMaterial pmBall)
        {
            var ballGo = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ballGo.name = "Ball";
            ballGo.tag = "Ball";
            ballGo.layer = LayerMask.NameToLayer("Ball");
            ballGo.transform.position = new Vector3(0f, cfg.Radius + 0.05f, 0f);
            ballGo.transform.localScale = Vector3.one * (cfg.Radius * 2f);
            ballGo.GetComponent<Renderer>().sharedMaterial = ballMat;
            ballGo.GetComponent<SphereCollider>().material = pmBall;

            var trail = ballGo.AddComponent<TrailRenderer>();
            trail.time = 0.28f;
            trail.startWidth = 0.22f;
            trail.endWidth = 0.02f;
            trail.emitting = false;
            trail.material = ballMat;

            var shadowGo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            shadowGo.name = "Ball_ShadowBlob";
            shadowGo.transform.position = new Vector3(0f, 0.02f, 0f);
            shadowGo.transform.localScale = new Vector3(0.75f, 0.01f, 0.75f);
            shadowGo.GetComponent<Renderer>().sharedMaterial = shadowMat;
            Object.DestroyImmediate(shadowGo.GetComponent<Collider>());

            var bp = ballGo.AddComponent<BallPhysics>();
            bp.Configure(cfg, pitch, shadowGo.transform, trail);
            return bp;
        }

        private static List<PlayerAgent> SpawnSquad(
            TeamSide side, TeamManager team, TeamManager opp, BallPhysics ball, PitchConfigSO pitch,
            BallPhysicsConfigSO ballCfg, PlayerStatsSO stats, Material skinMat, Material visorMat, Material ringMat, Material runMat)
        {
            var root = new GameObject(side == TeamSide.Home ? "Squad_Home" : "Squad_Away");
            var shirtMat = CreateUrpMat(side == TeamSide.Home ? "Mat_HomeJersey" : "Mat_AwayJersey", side == TeamSide.Home ? Palette.HomePrimary : Palette.AwayPrimary, 0.25f);
            var gkMat = CreateUrpMat(side == TeamSide.Home ? "Mat_HomeGk" : "Mat_AwayGk", side == TeamSide.Home ? Palette.HomeGk : Palette.AwayGk, 0.25f);
            var shortsMat = CreateUrpMat(side == TeamSide.Home ? "Mat_HomeShorts" : "Mat_AwayShorts", side == TeamSide.Home ? Palette.HomeSecondary : Palette.AwaySecondary, 0.2f);

            var roles = new[] { PlayerRole.Goalkeeper, PlayerRole.Defender, PlayerRole.MidfielderLeft, PlayerRole.MidfielderRight, PlayerRole.Forward };
            var list = new List<PlayerAgent>(5);

            foreach (var role in roles)
            {
                var go = new GameObject($"{side}_{role}");
                go.transform.SetParent(root.transform);
                go.tag = side == TeamSide.Home ? "PlayerHome" : "PlayerAway";
                go.layer = LayerMask.NameToLayer("Player");

                var cap = go.AddComponent<CapsuleCollider>();
                cap.center = new Vector3(0f, 0.9f, 0f);
                cap.height = 1.8f;
                cap.radius = 0.42f;

                var motor = go.AddComponent<PlayerMotor>();
                go.AddComponent<BallActions>();
                var agent = go.AddComponent<PlayerAgent>();

                IPlayerBrain aiBrain = role == PlayerRole.Goalkeeper
                    ? go.AddComponent<GoalkeeperAI>()
                    : go.AddComponent<OutfieldAIBrain>();

                // Visual Root (composite primitive dễ nhận diện hướng mặt)
                var visualRoot = new GameObject("VisualRoot").transform;
                visualRoot.SetParent(go.transform, false);

                CreateVisualPart(visualRoot, "Torso", PrimitiveType.Capsule, new Vector3(0f, 1.05f, 0f), new Vector3(0.68f, 0.55f, 0.52f), role == PlayerRole.Goalkeeper ? gkMat : shirtMat);
                CreateVisualPart(visualRoot, "Shorts", PrimitiveType.Cylinder, new Vector3(0f, 0.52f, 0f), new Vector3(0.58f, 0.28f, 0.46f), shortsMat);
                CreateVisualPart(visualRoot, "Head", PrimitiveType.Sphere, new Vector3(0f, 1.72f, 0f), Vector3.one * 0.46f, skinMat);
                CreateVisualPart(visualRoot, "VisorFacing", PrimitiveType.Cube, new Vector3(0f, 1.74f, 0.21f), new Vector3(0.32f, 0.11f, 0.12f), visorMat);

                var ring = CreateVisualPart(go.transform, "ActiveRing", PrimitiveType.Cylinder, new Vector3(0f, 0.03f, 0f), new Vector3(1.55f, 0.02f, 1.55f), ringMat);
                ring.SetActive(false);

                var runBadge = CreateVisualPart(go.transform, "RunBadge", PrimitiveType.Sphere, new Vector3(0f, 2.3f, 0f), Vector3.one * 0.22f, runMat);
                runBadge.SetActive(false);

                agent.Initialize(side, role, team, opp, ball, pitch, ballCfg, stats, ring, runBadge, visualRoot, aiBrain);
                agent.ResetToKickoff();
                list.Add(agent);
            }
            return list;
        }

        private static GameObject CreateVisualPart(Transform parent, string name, PrimitiveType type, Vector3 localPos, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            return go;
        }

        private static void BuildBroadcastCamera(BallPhysics ball, TeamManager homeTeam, PitchConfigSO pitch)
        {
            var mainCamGo = new GameObject("Main Camera");
            mainCamGo.tag = "MainCamera";
            var cam = mainCamGo.AddComponent<Camera>();
            cam.fieldOfView = 34f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Palette.SkyHorizon;
            mainCamGo.AddComponent<AudioListener>();
            mainCamGo.AddComponent<CinemachineBrain>();

            var proxy = new GameObject("CameraTargetProxy").AddComponent<BroadcastCameraTarget>();
            proxy.Configure(ball, homeTeam, pitch);

            var vcamGo = new GameObject("CM_BroadcastCamera");
            var vcam = vcamGo.AddComponent<CinemachineCamera>();
            vcam.Lens.FieldOfView = 34f;
            vcam.Target.TrackingTarget = proxy.transform;
            vcam.Target.LookAtTarget = proxy.transform;

            var follow = vcamGo.AddComponent<CinemachineFollow>();
            follow.FollowOffset = new Vector3(0f, 18f, -22f);
            follow.TrackerSettings.BindingMode = Unity.Cinemachine.TargetTracking.BindingMode.WorldSpace;
            follow.TrackerSettings.PositionDamping = new Vector3(0.6f, 0.4f, 0.8f);

            var composer = vcamGo.AddComponent<CinemachineRotationComposer>();
            composer.Damping = new Vector2(0.5f, 0.5f);

            vcamGo.AddComponent<CinemachineImpulseListener>();
        }

        private static MatchHUD BuildHud(MatchManager mm)
        {
            var canvasGo = new GameObject("MatchHUD_Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasGo.AddComponent<GraphicRaycaster>();
            var hud = canvasGo.AddComponent<MatchHUD>();

            // 1x1 white sprite bắt buộc để Image.Type.Filled hiển thị chính xác trong uGUI
            var whiteTex = new Texture2D(1, 1);
            whiteTex.SetPixel(0, 0, Color.white);
            whiteTex.Apply();
            Sprite fillSprite = Sprite.Create(whiteTex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));

            var topBar = CreatePanel(canvasGo.transform, "TopScoreboard", new Vector2(0.5f, 1f), new Vector2(0f, -52f), new Vector2(460f, 76f), Palette.HudPanel);
            var scoreTxt = CreateText(topBar.transform, "ScoreText", "XANH  0 - 0  ĐỎ", 30, Palette.HudText, new Vector2(0f, 10f), new Vector2(420f, 40f));
            var clockTxt = CreateText(topBar.transform, "ClockText", "03:00", 22, Palette.AccentGold, new Vector2(0f, -20f), new Vector2(200f, 30f));

            var stBg = CreatePanel(canvasGo.transform, "StaminaBarBg", new Vector2(0f, 0f), new Vector2(180f, 44f), new Vector2(280f, 22f), Palette.HudPanel);
            var stFill = CreateFillBar(stBg.transform, "StaminaFill", fillSprite, Palette.ActiveRing);

            var pwBg = CreatePanel(canvasGo.transform, "PowerBarBg", new Vector2(0.5f, 0f), new Vector2(0f, 92f), new Vector2(340f, 26f), Palette.HudPanel);
            var pwFill = CreateFillBar(pwBg.transform, "PowerFill", fillSprite, Palette.PowerLow);
            pwBg.SetActive(false);

            var finesse = CreateText(canvasGo.transform, "FinesseBadge", "FINESSE [Z]", 20, Palette.AccentGold, new Vector2(0f, -380f), new Vector2(240f, 32f));
            finesse.gameObject.SetActive(false);

            var countdown = CreateText(canvasGo.transform, "CountdownText", "3", 88, Palette.AccentGold, Vector2.zero, new Vector2(520f, 130f));
            countdown.gameObject.SetActive(false);

            var goalRoot = CreatePanel(canvasGo.transform, "GoalBanner", new Vector2(0.5f, 0.5f), new Vector2(0f, 120f), new Vector2(760f, 120f), Palette.HudPanel).GetComponent<RectTransform>();
            var goalTxt = CreateText(goalRoot, "GoalText", "GOAL!", 56, Palette.AccentGold, Vector2.zero, new Vector2(720f, 100f));
            goalRoot.gameObject.SetActive(false);

            var ftPanel = CreatePanel(canvasGo.transform, "FullTimePanel", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(620f, 360f), Palette.HudPanel);
            var ftScore = CreateText(ftPanel.transform, "FullTimeScore", "KẾT THÚC", 42, Palette.HudText, new Vector2(0f, 75f), new Vector2(560f, 110f));
            var ftStats = CreateText(ftPanel.transform, "FullTimeStats", "Cú sút: 0 - 0", 24, Palette.ActiveRing, new Vector2(0f, -8f), new Vector2(460f, 40f));

            var btnGo = CreatePanel(ftPanel.transform, "RematchButton", new Vector2(0.5f, 0.5f), new Vector2(0f, -95f), new Vector2(260f, 64f), Palette.HomePrimary);
            var btn = btnGo.AddComponent<Button>();
            CreateText(btnGo.transform, "Label", "CHƠI LẠI", 28, Palette.HudText, Vector2.zero, new Vector2(240f, 54f));
            ftPanel.SetActive(false);

            hud.Wire(mm, scoreTxt, clockTxt, stFill, pwFill, pwBg, finesse, countdown, goalRoot, goalTxt, ftPanel, ftScore, ftStats, btn);
            return hud;
        }

        private static GameObject CreatePanel(Transform parent, string name, Vector2 anchor, Vector2 anchoredPos, Vector2 size, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
            go.GetComponent<Image>().color = color;
            return go;
        }

        private static Image CreateFillBar(Transform parent, string name, Sprite sprite, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(3f, 3f);
            rt.offsetMax = new Vector2(-3f, -3f);
            var img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.type = Image.Type.Filled;
            img.fillMethod = Image.FillMethod.Horizontal;
            img.fillAmount = 1f;
            img.color = color;
            return img;
        }

        private static TextMeshProUGUI CreateText(Transform parent, string name, string text, int fontSize, Color color, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.fontStyle = FontStyles.Bold;
            return tmp;
        }

        private static void EnsureEventSystem()
        {
            var es = Object.FindFirstObjectByType<EventSystem>();
            if (es == null)
            {
                var go = new GameObject("EventSystem");
                es = go.AddComponent<EventSystem>();
                go.AddComponent<InputSystemUIInputModule>();
            }
        }
    }
}
#endif
```

#### Checklist kiểm tra nhanh sau khi chạy `StrikeElevenSceneBuilder` (hoặc gắn tay)
1. **Console sạch lỗi?** Nếu báo thiếu `TMP Essential Resources`, mở `Window → TextMeshPro → Import TMP Essential Resources` rồi chạy lại menu.
2. **Layers & Matrix:** Vào `Edit → Project Settings → Physics`, xác nhận hàng `GoalTrigger` chỉ tick duy nhất cột `Ball`.
3. **Ball:** `Rigidbody` có `Collision Detection = Continuous Dynamic`, `Interpolate = Interpolate`, `SphereCollider.material = BallPhysics.physicsMaterial`.
4. **Cinemachine 3:** `Main Camera` có `CinemachineBrain`; `CM_BroadcastCamera` trỏ `TrackingTarget` & `LookAtTarget` vào `CameraTargetProxy`.
5. **EventSystem:** Có `InputSystemUIInputModule` (KHÔNG phải `StandaloneInputModule`).
6. **Chơi thử:** Nhấn **Play**, chờ đếm ngược `3..2..1`, dùng `Arrow Keys` dẫn bóng, `E/Shift` tăng tốc, `Q` đổi người / gọi đồng đội chạy chỗ, `S` chuyền, `W` chọc khe, `D` sút thường / xoạc đứng, `Z+D` cứa lòng góc xa!

---
## [x] Chương 6 — Nâng chất Game Feel, Hình ảnh & Âm thanh (Chuẩn `craft-game-floors`)

### 6.1. Art Bible 3 dòng của StrikeEleven Online
1. **Style:** Stylized Broadcast 3D sạch sẽ, khối cầu thủ sắc nét có visor chỉ hướng mặt, dễ đọc ngay cả khi thu nhỏ trên góc máy truyền hình.
2. **Palette:** Đọc duy nhất từ `Palette.cs` — mặt sân ngọc bích (`#2D7A3E` / `#246632`), Đội Xanh Royal (`#1E6BFF`) vs Đỏ Crimson (`#E83B3B`), GK Vàng Gold / Xanh Mint, vòng chân Active Cyan (`#29F0FF`), điểm nhấn UI Gold (`#FFC83D`).
3. **Mood:** Nắng chiều ấm (`#FFF1D6`, góc `46°/-32°`, Soft Shadows) kết hợp sương xa xanh dịu (`#A9CBE8`) tạo chiều sâu nổi bật cầu thủ khỏi nền cỏ.

### 6.2. Thiết lập URP Post-Processing (skill `urp-postprocessing`)
1. Chọn `Main Camera` → tích **Post Processing** trên component `Universal Additional Camera Data`.
2. Tạo `GameObject → Volume → Global Volume` → tạo `Volume Profile` mới (`Assets/_Project/Materials/MatchPostProfile.asset`).
3. Thêm 3 Override vừa đủ cho sân vận động sáng rõ:
   - **Tonemapping:** `Mode = ACES` (giữ màu áo Xanh/Đỏ không bị cháy sáng dưới nắng).
   - **Bloom:** `Threshold = 1.15`, `Intensity = 0.22` (làm vòng chân Cyan, Power Bar & tia bóng nổi nhẹ).
   - **Color Adjustments:** `Contrast = 12`, `Saturation = 10` (màu sân tươi, rực rỡ phong cách FC Online).

### 6.3. Checklist Game Feel (tất cả phản hồi trong `< 100ms`)
- **Rung máy (`CinemachineImpulseSource` + `Listener`):** Gắn sẵn trên `MatchManager` & `CM_BroadcastCamera` (sút căng `> 55%`, dội cột dọc/xà ngang, ghi bàn).
- **Hit-stop:** Đã tích hợp `Time.timeScale = 0.12f` trong `0.045s` (`WaitForSecondsRealtime`) khi tung cú sút uy lực hoặc cứa lòng `> 55%`.
- **Ground Shadow Blob:** Luôn dán xuống mặt cỏ `Y = 0.02f` và thu nhỏ dần khi bóng bay cao — giúp người chơi đọc chính xác độ cao bóng từ góc Broadcast.
- **Ball Trail:** `TrailRenderer` tự bật khi bóng rời chân ở tốc độ `>= 13.5 m/s` (cứa lòng và sút xa trông rất "đã mắt").
- **Goal Confetti (`ParticleSystem`):** Tạo 1 `ParticleSystem` hình nón hướng lên, màu `Palette.AccentGold` + `Palette.HomePrimary`, tắt `Play On Awake`, kéo vào ô `_goalConfetti` của `MatchManager`.
- **Chuyển động Procedural:** `PlayerMotor` tự nhún thân theo vận tốc, nghiêng người khi tăng tốc và cúi thấp khi xoạc bóng.

### 6.4. Thiết lập Âm thanh & `AudioMixer` (skill `audio-setup-mixers` & `optimize-audio`)
Tạo `Assets/_Project/Audio/MainAudioMixer.mixer` gồm các nhóm:
- `Master` (0 dB, thêm Limiter nhẹ chống vỡ tiếng)
  - `SFX` (gắn cho `_sfxSource` của `MatchManager`) — expose param `SFXVol`
  - `Crowd` (nền khán đài loop nhẹ) — expose param `CrowdVol`
  - `UI` (click nút Rematch, đếm ngược `3-2-1`) — expose param `UIVol`

**6 clip SFX tối thiểu nên tải (Freesound.org, chuẩn hóa trong Audacity):**
1. `whistle_kickoff.wav` (còi khai cuộc / hết giờ — `Force To Mono`, `Decompress On Load`)
2. `ball_kick_power.wav` (tiếng sút bóng chắc nịch)
3. `ball_finesse_whoosh.wav` (tiếng bóng xoáy gió cho `Z+D`)
4. `tackle_slide.wav` (tiếng trượt cỏ tranh chấp)
5. `goalpost_clang.wav` (tiếng bóng dội cột dọc/xà ngang)
6. `crowd_goal_roar.wav` (tiếng hò reo khi ghi bàn — `Streaming` hoặc `Compressed In Memory`)

---

## [x] Chương 7 — Kiểm thử Tự động, Visual Scorecard & Troubleshooting (Giai đoạn 5)

### 7.1. Danh sách Test Case nên viết trong `Assets/_Project/Tests/`

#### EditMode Tests (`Tests/EditMode/` — chạy không cần Play Mode)
1. **`MagnusForce_CurlsInward_FromBothWings`:** Xác nhận khi cầu thủ Đội Xanh ở cánh trái (`Z > 0`) lẫn cánh phải (`Z < 0`) tung cú `Z+D`, thành phần lực $\vec{F}_z = k (\vec{\omega} \times \vec{v})_z$ đều **hướng về tâm khung thành** (`Z = 0`), không bao giờ xoáy ngược ra biên.
2. **`PassScoring_PrefersAlignedUnblockedTeammate`:** Đặt 2 đồng đội cùng khoảng cách — 1 bị đối thủ chắn ngay giữa đường chuyền, 1 thoáng góc. Xác nhận `FindBestPassTarget` chọn đồng đội thoáng.
3. **`PitchConfig_ClampPenaltyBox_StaysInsideBounds`:** Xác nhận `ClampToPenaltyBox` giữ thủ môn Home trong `[-23.45, -17.05]` và Away trong `[+17.05, +23.45]`.

#### PlayMode Tests (`Tests/PlayMode/`)
1. **`GoalTrigger_DoubleBounce_ScoresExactlyOnce`:** Đẩy bóng vào `GoalTrigger` 2 lần liên tiếp trong `0.2s` → `HomeScore` chỉ tăng đúng **`1`**.
2. **`BallPhysics_KickImmunity_PreventsSelfRegrab`:** Cho tiền đạo sút bóng đi ngay cạnh chân → trong `0.20s` đầu bóng không bị chính tiền đạo đó hút ngược lại.
3. **`Goalkeeper_Catch_DistributesWithinTwoSeconds`:** Chuyền nhẹ bóng tốc độ `8 m/s` vào chân GK → sau `<= 2.0s`, GK tự động nhả/phát bóng ra ngoài chứ không đứng kẹt.

**Chạy kiểm thử & build qua `unity` CLI (nếu đã cài `unity-pipeline`):**
```powershell
unity command console status
unity command test run --mode editor
unity command test run --mode playmode
unity build --target StandaloneWindows64 --output-path "Builds/StrikeEleven.exe"
```

### 7.2. Cổng Nghiệm Thu — Visual Scorecard 6 trục (chuẩn `craft-game-floors`)

| Trục chấm điểm | Câu hỏi kiểm tra | Lỗi trượt ngay (Instant Fail) | Ngưỡng đạt |
|---|---|---|---:|
| **Palette discipline** | Mọi màu sân, áo, HUD, particle có truy về `Palette.cs`? | Xuất hiện `Default-Material` xám hoặc UI default Unity | **≥ 3/5** |
| **Style uniformity** | Cầu thủ, sân, khung thành, HUD cùng một phong cách? | Quả bóng/cầu thủ lệch phong cách với mặt cỏ | **≥ 3/5** |
| **Lighting depth** | Có phân tách nắng ấm / bóng lạnh? | Ánh sáng trắng phẳng, không đọc được bóng đổ | **≥ 3/5** |
| **Silhouette** | Tô đen toàn bộ cầu thủ từ góc Broadcast vẫn rõ đầu/vai/hướng nhìn? | Đọc ra như viên thuốc Capsule trơn không biết mặt quay đâu | **≥ 3/5** |
| **UI intentionality** | Scoreboard, Power Bar, Banner `GOAL!` đúng màu, chữ TMP rõ nét? | Dùng skin uGUI xám mặc định hoặc chữ vỡ dấu tiếng Việt | **≥ 3/5** |
| **Feedback visibility** | Có ảnh/rung/vệt bóng/banner khi sút căng hoặc ghi bàn? | Ghi bàn mà màn hình đứng yên không phản hồi gì | **≥ 3/5** |

*Tiêu chuẩn "Done":* **6/6 trục ≥ 3/5**, **0 Console Error**, toàn bộ PlayMode/EditMode test Pass, và file build `.exe` tồn tại với dung lượng `> 0 MB`.

**Kết quả Nghiệm thu Thực tế (Phase 7 — Verified):**
| Hạng mục kiểm chứng | Trạng thái | Chi tiết |
|---|---|---|
| **EditMode Tests** | PASS | **`22/22 passed, 0 failed`** (`Logs/phase7_editmode.xml`) |
| **PlayMode Tests** | PASS | **`10/10 passed, 0 failed`** (`Logs/phase8_playmode.xml` — gồm kiểm chứng 11 mesh Blender FBX) |
| **Windows x64 Build** | PASS | `Result=Succeeded`, `Errors=0`, `Warnings=0`, `SizeBytes=103344391` (~103.3 MB) |
| **CI Guard (`ci_unity_guard.py`)** | PASS | Toàn bộ C#, `.meta`, `manifest.json`, code fences & hygiene sạch |
| **6 Trục Visual & Audio** | ĐẠT | 0 `Default-Material`, 10 cầu thủ khớp nối + visor, ACES/Bloom/Fog, 8 SFX procedural + Crowd loop, Power Bar đáy + trên đầu, Radar/Title/Pause/Online shell |
| **Online 1v1 (NGO `2.14.0`)** | ĐẠT | `GlobalObjectIdHash` hợp lệ (`4280375971`), `runInBackground = true`, Host spawn & đồng bộ tỷ số/HUD/Camera/Radar |

### 7.3. Bảng Xử lý 10 Lỗi Kinh điển của Game Bóng Đá Unity 3D

| # | Triệu chứng / Lỗi | Nguyên nhân gốc | Cách khắc phục triệt để |
|---:|---|---|---|
| **1** | Sân/cầu thủ **màu hồng tím (magenta)** | Dùng `Shader.Find("Standard")` trên project URP 17 | Đổi toàn bộ material sang `Universal Render Pipeline/Lit` (có sẵn trong `StrikeElevenSceneBuilder`) |
| **2** | `InvalidOperationException: You are trying to read Input using UnityEngine.Input` | Unity 6 URP tắt Legacy Input | Giữ nguyên `PlayerInputBrain.cs` dùng `UnityEngine.InputSystem` và `InputSystemUIInputModule` trên `EventSystem` |
| **3** | Lỗi compile `CinemachineVirtualCamera` hoặc `using Cinemachine;` | Code/tutorial cũ của Cinemachine 2.x | Đổi sang `using Unity.Cinemachine;`, `CinemachineCamera`, `CinemachineFollow`, `CinemachineRotationComposer` |
| **4** | Bóng sút mạnh **xuyên qua lưới / cột dọc** | Collision Detection đang ở `Discrete` hoặc lưới quá mỏng | Đặt bóng `ContinuousDynamic` + `Interpolate`; làm lưới/tường dày `≥ 0.35m` |
| **5** | Vừa nhấn `S/W/D` bóng **dính ngược lại chân** người đá | Chưa tách khoảng cách ban đầu và thiếu khóa nhặt lại bóng | Kiểm tra `kickImmunityTimer = 0.25f` + `LastKicker` trong `BallPhysics.CanBeClaimedBy()` |
| **6** | Ghi 1 bàn nhưng bảng tỷ số **cộng +2 hoặc +3** | Bóng nảy qua lại kích hoạt `OnTriggerEnter` nhiều lần | Dùng cờ `_goalLocked` + FSM `GoalCelebration` trong `MatchManager.ReportGoalScored()` |
| **7** | **4 AI bu kín 1 cục** quanh quả bóng (Beehive bug) | Mọi AI đều tự chạy lệnh đuổi bóng | Để `TeamManager.UpdateDefensiveAssignments()` chỉ gán **1 `PrimaryPresser`** |
| **8** | `AddForce` không ăn sau khi bóng dừng lâu | `Rigidbody` đã rơi vào trạng thái **Sleep** | Luôn gọi `_rb.WakeUp()` trước `AddForce` / đổi `linearVelocity` |
| **9** | Cầu thủ xuyên đất hoặc rung giật khi va chạm | Gắn chung `CharacterController` và `Rigidbody` | Chỉ dùng **1 `Rigidbody` + `CapsuleCollider`** trên root (`FreezePositionY | FreezeRotationX | FreezeRotationZ`) |
| **10** | Thủ môn bắt bóng xong **đứng yên mãi mãi** | Thiếu timer tự phát bóng khi `HasBall == true` | Giữ nguyên `HandleDistribution` (`GkHoldDuration = 1.2s`) trong `GoalkeeperAI.cs` |

---

## [x] Chương 8 — Lộ trình Mở rộng Sau MVP (Giai đoạn 6)

### 8.1. Nâng cấp Đồ họa & Animation 3D thật
1. **Model cầu thủ Low-Poly / Stylized:** Dùng plugin **Blender** (chỉnh lưới sân, khán đài, biển quảng cáo, lưới vải uốn sóng) kết hợp model low-poly **CC0 miễn phí** từ **Kenney.nl** / **Quaternius** (import vào Blender chỉnh áo đấu Xanh/Đỏ theo `Palette.cs`).
2. **Rig & Animation (skill `unity-animation`):** Upload model lên **Mixamo** → tải các clip `Idle`, `Jog`, `Sprint`, `Dribble`, `Pass/Shoot`, `Slide Tackle`, `GK Dive`, `Celebrate` → dựng **Animator Blend Tree** theo tham số `SpeedNormalized` từ `PlayerMotor.HorizontalVelocity.magnitude`.
3. **Nâng cấp chiều sâu gameplay FC Online:** Bổ sung `A` (Tạt cánh / Lob Pass có quỹ đạo parabol cao), `C` (Che bóng / Jockey), `Q+W` (Chọc khe bổng), Minimap Radar góc dưới giữa màn hình và Replay 4 giây khi ghi bàn.

### 8.2. Nâng cấp lên **Online Multiplayer thật** (theo skill `build-multiplayer-game` & `build-live-game`)

> Vì bóng đá cần **phản hồi bấm ngay tức thì, va chạm giữa 10 cầu thủ và quỹ đạo xoáy Magnus đồng nhất trên 2 máy**, việc chọn đúng stack mạng quyết định toàn bộ chất lượng game:

| Phương án | Phù hợp khi | Ưu điểm | Hạn chế |
|---|---|---|---|
| **NGO (`com.unity.netcode.gameobjects`)** | Chơi vui 1v1 với bạn bè (tạo phòng nhập mã qua Relay), ping `< 60ms` | Dễ tích hợp với GameObject hiện tại, ít phải viết lại code | **Không có rollback-and-replay prediction**, có thể thấy bóng hơi trễ khi mạng lag |
| **Unity Netcode (`com.unity.netcode` / GhostObject)** | Chơi **Ranked / Đấu giải / Lag cao** cần cảm giác phản hồi tức thì như FC Online | Có **prediction, rollback & reconciliation** thực thụ cho bóng và cầu thủ | Cần thiết kế lại quyền sở hữu state chặt hơn + Dedicated Server nếu chống cheat |

**Lộ trình chuyển đổi chuẩn (theo `build-multiplayer-game`):**
1. **Session Layer:** Dùng **Unity Multiplayer Services** (`CreateSessionAsync`, `JoinSessionByCodeAsync`, `MatchmakeSessionAsync` + `WithRelayNetwork`) — không tự code socket UDP thô.
2. **One Writer Per Value:** Client chỉ gửi `InputFrame` (`Move`, `Sprint`, `Actions`, `ChargeTime`); **Server/Host** giữ toàn quyền tính `BallPhysics`, `GoalTrigger`, `MatchManager`.
3. **Tách Presentation:** Chỉ đồng bộ vị trí, hướng mặt, vận tốc bóng, `ownerId`, tỷ số, đồng hồ; các hiệu ứng (Trail, Confetti, Audio, Hit-stop, HUD) tự suy diễn cục bộ ở mỗi máy.
4. **Kiểm chứng chéo tiến trình:** Dùng **Multiplayer Play Mode (MPPM)** (Main Editor Host + Virtual Player Clone) và giả lập latency (`netcode.simulator set`) trước khi build.
5. **Backend Live Services (`build-live-game`):** Tích hợp UGS **Authentication** (đăng nhập ẩn danh/tài khoản), **Cloud Save** (đội hình 5v5, áo đấu) và **Leaderboards** (bảng xếp hạng Elo).

---

## [x] Chương 9 — Kiểm toán Kiến trúc Chuẩn Kỹ sư Game (Senior Engineering Audit)

Sau khi hoàn tất tích hợp 5 model `.fbx` Blender 5.3.1 ở Giai đoạn 8, dự án được rà soát theo chuẩn kỹ sư game chuyên nghiệp kết hợp các skill chính chủ Unity (`craft-game-floors`: `game-shell.md` & `game-audio.md`, `audio-setup-mixers`, `optimize-text-mesh-pro`) và bộ quy tắc cộng đồng đã kiểm chứng qua `/find-skills`.

### 9.1. Dọn dẹp Starter Template URP & Chuẩn hóa Cấu trúc `Assets/`
- **Đã xóa rác mẫu không dùng (kèm toàn bộ `.meta`):** `Assets/TutorialInfo/`, `Assets/Scenes/` (`SampleScene.unity`), `Assets/Readme.asset`, `Assets/Settings/SampleSceneProfile.asset`.
- **Giữ nguyên tài nguyên có tham chiếu hệ thống:** `Assets/InputSystem_Actions.inputactions` (được tham chiếu bởi GUID `052faaac586de48259a63d0c4782560b` trong `ProjectSettings/EditorBuildSettings.asset`).
- **Scene mặc định:** Cập nhật `templateDefaultScene: Assets/_Project/Scenes/Match5v5.unity` trong `ProjectSettings/ProjectSettings.asset`.

### 9.2. Tối ưu Zero-GC cho Hot Loops (`Update` / `FixedUpdate` / 30 Hz)
- **`TeamManager.cs`:** Tái sử dụng list `_defenseCandidates` và sắp xếp chèn (insertion sort) không cấp phát theo `sqrMagnitude` thay vì LINQ/sort cấp phát heap.
- **`GoalReplayRecorder.cs`:** Thay bộ đệm động bằng **circular ring buffer cố định** `ReplayFrame[MaxFrames]` (`MaxTrackedPlayers = 10`), đảm bảo zero-allocation khi ghi ở tần suất 30 Hz.
- **`MatchHUD.cs`:** Cache `_lastHomeScore`, `_lastAwayScore`, `_lastClockSec` (chỉ format/cập nhật TextMeshPro khi giá trị thay đổi) và cache `_mainCam`.

### 9.3. Nâng cấp Audio Floor (Mix, Gain & Ducking)
- **`ProceduralSfxFactory.cs`:** Bổ sung clip thứ 9 `CreateUiClickClip()` (~24 ms burst có lọc + fade 5 ms) cho phản hồi bấm nút UI.
- **`LocalCareerProfile.cs`:** Thêm `SettingsVersion = 1`, `SfxVolume = 1f`, `CrowdVolume = 1f` kèm logic migration JSON cũ ngay trong `Deserialize()`.
- **`MatchManager.cs`:** Thêm `SetSfxVolume`, `SetCrowdVolume`, `PlayUiClick`, property `CrowdSource`, biến thiên cao độ sút bóng (`0.92f..1.08f`), và **Pause Ducking `-6 dB` (`* 0.5f`)** áp dụng ngay khi bật/tắt Pause qua `SetPaused()` & `GetDesiredCrowdVolume()`.

### 9.4. Clean Game Shell & Tối ưu uGUI Raycast
- **`MatchHUD.cs`:** Bổ sung `WireAuditShell`, nhóm toàn bộ HUD trận đấu vào `GameplayHudRoot` (ẩn sạch ở Title Menu, chỉ bật khi `StartNewMatch`), thêm `FullTimeMainMenuButton`, `PauseSfxSlider` & `PauseCrowdSlider` (`SetValueWithoutNotify`), `ScreenFadeOverlay` (`CanvasGroup` fade `0.24s` unscaled time) và gắn tiếng click UI trong `BindButton`.
- **`StrikeElevenSceneBuilder.cs`:** Đưa toàn bộ HUD trong trận vào `GameplayHudRoot`, đặt cặp nút `REMATCH` / `MAIN MENU` cạnh nhau trên `FullTimePanel`, mở rộng `PausePanel` (`480×540`) chứa 2 thanh trượt `SFX VOLUME` & `CROWD VOLUME` đồng bộ bảng màu, thêm `ScreenFadeOverlay`, và đặt `raycastTarget = false` trên mọi panel nền, thanh fill và TextMeshPro không tương tác (chỉ giữ `true` cho `Button`, `InputField`, nền/handle `Slider`).

### 9.5. Nâng cấp Cổng CI Tự động (`scripts/ci_unity_guard.py`)
- Bổ sung hàm `check_senior_architecture()` tự động chặn hồi quy:
  - Cấm tái xuất hiện rác starter (`TutorialInfo`, `SampleScene.unity`, `Readme.asset`).
  - Kiểm tra `4` file `.asmdef` JSON hợp lệ.
  - Xác nhận đủ `5` model `.fbx` Blender và `3` Prefab tái sử dụng (`Ball.prefab`, `Player_Home.prefab`, `Player_Away.prefab`).

### 9.6. Kết quả Kiểm chứng Phase 9

| Hạng mục kiểm chứng | Kết quả | Ghi chú |
|---|---|---|
| Rebuild Scene (`Logs/phase9_scene.log`) | **PASS (Exit 0)** | `GlobalObjectIdHash: 4274343671`, Blender 3D + NGO `2.14.0` |
| EditMode Tests (`Logs/phase9_editmode.xml`) | **`24/24` passed (`0` failed)** | Gồm test 9 clip SFX, ring buffer `GoalReplayRecorder`, migration JSON audio |
| PlayMode Tests (`Logs/phase9_playmode2.xml`) | **`11/11` passed (`0` failed)** | Gồm test Clean Shell, gain layer, `-6 dB` pause ducking & zero raycast waste |
| Windows x64 Build (`Logs/phase9_build.log`) | **`Result=Succeeded`** | `Errors=0`, `Warnings=0`, `SizeBytes=103321038` (~`103.3 MB`) |
| `python scripts/ci_unity_guard.py` | **`PASSED`** | Clean `Assets/`, `4` asmdefs, `5` FBX models, `3` prefabs, `31` scripts |

### 9.7. Hướng nâng cấp tùy chọn tiếp theo
- Tạo asset `.mixer` (`AudioMixer`) thật trong Unity Editor UI để định tuyến bus `Master / SFX / Crowd` nâng cao.
- Rig lại nhân vật theo chuẩn **Humanoid** trên Mixamo và nối `Animator Blend Tree` (`Idle / Jog / Sprint / Kick / Dive / Celebrate`).
- Nâng cấp Online 1v1 từ LAN/localhost NGO sang **Unity Gaming Services (Sessions + Relay + Cloud Save + Leaderboards Elo)**.

---

## [x] Chương 10 — Kế hoạch Nâng cấp Thế hệ 2: Bóng Tách Rời, Skill FD/ZD, Người Thật, Khán Giả 3D, Tiếng Việt & Lễ Nâng Cúp (Giai đoạn 10)

> **Bối cảnh:** Sau khi người chơi trực tiếp chạy thử bản Vertical Slice Phase 9 (`StrikeElevenOnline.exe`), tài liệu này tổng hợp chẩn đoán kỹ thuật từ mã nguồn thực tế và thiết kế lộ trình **6 giai đoạn nâng cấp (`10A → 10F`)** sử dụng **100% tài nguyên miễn phí / CC0 / mã nguồn mở** nhằm đưa cảm giác đá bóng, đồ họa nhân vật/khán giả, tiếng Việt và cao trào trao cúp lên tiệm cận trải nghiệm FC Online.

### 10.1. Chẩn đoán 7 vấn đề thực tế sau khi chơi thử bản Phase 9

| # | Trải nghiệm người chơi phản ánh | Nguyên nhân gốc trong mã nguồn hiện tại | Hướng xử lý dứt điểm |
|---|---|---|---|
| 1 | Trái bóng dính chặt trước chân như nam châm, khó tách rời | `BallPhysics.ApplySoftSpringDribble()` kéo bóng bằng lò xo cứng (`DribbleSpringStiffness = 58f`, `DribbleOffsetForward = 0.85f`, ép cả trục `Y`); `PlayerAgent.TryClaimLooseOrInterceptionBall()` gọi `SetOwner()` xóa `angularVelocity = Vector3.zero` | **Giai đoạn 10A:** Bỏ lò xo nam châm cứng, chuyển sang *Touch-Based Dribbling* (đẩy nhịp theo bước chân, bóng tự lăn độc lập) |
| 2 | Chuyền qua lại & sút 1 chạm bị khựng/mất nút | `PlayerInputBrain.Tick()` (dòng 227) lập tức gọi `CancelCharge()` và chuyển sang `HandleDefenseInputs()` (nút `D` thành xoạc) mỗi khi `!hasBall`, dù bóng đang lăn sát chân `0.5–2.2m` | **Giai đoạn 10A:** Thêm *One-Touch Input Buffer* (`0.35s`) & vùng nhận bóng ưu tiên khi `Ball.IntendedReceiver == _agent` |
| 3 | Thiếu skill sút mạnh **`FD`**, cú **`ZD`** chưa theo hướng bấm | `PlayerInputBrain.cs` chưa có binding phím `F` cho `FD`; `BallActions.ExecuteFinesseShot(float power01)` chưa nhận tham số `aimDirection` | **Giai đoạn 10B:** Bổ sung `F+D` (`PowerDriveFD`), nâng cấp `Z+D` (`FinesseShot`), tùy chọn `D+D` (`LowDrivenDD`), Trail & HUD màu theo skill |
| 4 | Nhân vật chuyển động cứng, chân chưa gập khớp giống người chạy | `ArticulatedPlayerAnimator.cs` chỉ xoay 6 Transform cứng (`_torsoPivot`, `_headPivot`, `_leftArmPivot`, `_rightArmPivot`, `_leftLegPivot`, `_rightLegPivot`); thiếu khớp gối (`Knee`), cổ chân (`Ankle`), khuỷu tay (`Elbow`), xoay hông–vai và Banking khi cua trong `PlayerMotor.cs` | **Giai đoạn 10C:** Nâng lên model 14 khớp phân cấp (Blender 5.3.1) + quy trình Rig **Humanoid / Mixamo** Blend Tree + Banking Roll `±14°` |
| 5 | Khán giả trên khán đài trông giống khối hộp đơn giản | `CrowdCelebrator.cs` hiện chỉ dao động trục `Y` đơn điệu cho danh sách Transform thô | **Giai đoạn 10D:** Dựng 3 mẫu khán giả hình người 3D low-poly, render `400–800` người bằng **GPU Instancing** + **Mexican Wave** + cỏ/HDRI PBR |
| 6 | Giao diện tiếng Anh, thiếu hướng dẫn trực quan, font có thể lỗi dấu tiếng Việt | `MatchHUD.cs` đang hiển thị nhãn tiếng Anh và dùng `LiberationSans SDF` mặc định (không đủ glyph dấu kép tiếng Việt) | **Giai đoạn 10E:** Tích hợp Google Font OFL **Be Vietnam Pro** (đủ dải Unicode tiếng Việt), `VietnameseStrings.cs` & bảng hướng dẫn 3 cột |
| 7 | Hết giờ chỉ hiện bảng tỷ số khô khan, thiếu cao trào chiến thắng | `MatchManager.cs` chuyển thẳng sang `MatchState.FullTime`, chưa có lễ nâng cúp, pháo hoa hay giải quyết trận hòa | **Giai đoạn 10F:** Dựng Cúp & Bục 3D, thêm `MatchState.TrophyCeremony` (Bàn thắng Vàng/Luân lưu khi hòa), camera quỹ đạo 360°, nâng cúp & pháo hoa |

---

### 10.2. Giai đoạn 10A — Vật lý Bóng Tách Rời (Decoupled Touch-Based Ball Physics & 1-Touch Buffering)

**Mục tiêu:** Biến trái bóng thành một **thực thể vật lý `Rigidbody` độc lập thực sự**, luôn có quán tính, ma sát cỏ, độ nảy và độ xoáy riêng; cầu thủ tương tác với bóng bằng **từng nhịp chạm chân** thay vì "hút dính".

#### Kiến trúc 3 trạng thái tiếp xúc bóng (thay thế khóa sở hữu cứng)
```text
FreeBall    ──(vào tầm chân <= 0.95m & đủ điều kiện)──► SoftControl
SoftControl ──(vượt tầm / va chạm / chuyền / sút)─────► FreeBall
FreeBall    ──(Thủ môn bắt dính trong vòng cấm)───────► GkHands
GkHands     ──(GK phát bóng / ném bóng)───────────────► FreeBall
```

#### Cơ chế cốt lõi
1. **Touch-Driven Dribbling (Rê bóng theo nhịp bước chân):**
   - Gỡ bỏ lực kéo lò xo liên tục `DribbleSpringStiffness = 58f` đang ghim chặt bóng (kể cả trục `Y`).
   - Mỗi chu kỳ bước chân (`StrideTouchInterval = 0.28s–0.42s` tùy tốc độ), nếu bóng nằm trong vùng kiểm soát `SoftControl` (`<= 0.95m`, độ cao `<= 0.55m`), cầu thủ thực hiện 1 **xung đẩy nhẹ (`DribbleTouchImpulse`)** theo hướng di chuyển đặt bóng lăn trước chân:
     - Rê bóng chậm / giữ `C` (Jockey): khoảng cách mục tiêu **`0.65m`** (bám sát chân).
     - Chạy thường: **`1.15m`**.
     - Chạy nước rút (`E` / `Shift`): **`1.65m`** (bóng tách ra rõ, hậu vệ có cơ hội chọc cắt bóng).
     - **Knock-On (đẩy bóng dài bứt tốc):** nhấp đúp `E` hoặc giữ `E` khi đổi hướng mạnh đẩy bóng xa **`2.6m`** để tiền đạo bứt tốc qua người.
   - Giữa 2 nhịp chạm, bóng **tự lăn hoàn toàn tự do** theo ma sát sân (`GroundDamping`) và mô-men quay vật lý (không bị ép `angularVelocity = Vector3.zero`).
2. **First-Touch Cushioning (Đỡ bước 1):**
   - Khi nhận đường chuyền mạnh (`speed >= 12 m/s`), bóng không dính cứng ngay mà giữ `25–35%` động lượng để lăn nhẹ theo hướng di chuyển người nhận. Giữ `C` (Jockey) giúp hãm bóng gọn hơn sát chân.
3. **One-Touch Input Buffer (`0.35s`) & Auto-Receive:**
   - Trong `PlayerInputBrain.cs`, khi bóng đang tiến về cầu thủ đang điều khiển (khoảng cách `< 2.6m` **hoặc** `_ball.IntendedReceiver == _agent`), người chơi được phép **bấm giữ nạp lực trước** (`S`, `W`, `A`, `D`, `F+D`, `Z+D`).
   - Hệ thống đệm lệnh trong `0.35s` và tự động tung chân thực thi ngay khung hình bóng vào tầm `<= 1.15m` thay vì hủy nạp lực hay chuyển nhầm sang động tác xoạc.
4. **Va chạm sạch, không dịch chuyển tức thời (`teleport`):**
   - Giảm thiểu thao tác gán cứng `_rb.position` khi sút/chuyền; chỉ khởi tạo xung lực thực tế kèm `_kickImmunityTimer` đủ ngắn (`0.18s–0.22s`) để tránh tự va lại vào người sút nhưng vẫn cho phép hậu vệ đứng sát chặn bóng.

**Các file cần chỉnh sửa:** `BallPhysicsConfigSO.cs`, `BallPhysics.cs`, `PlayerAgent.cs`, `PlayerInputBrain.cs`, `BallActions.cs`.

---

### 10.3. Giai đoạn 10B — Bộ Kỹ năng Sút FC Online (`D`, `FD`, `ZD`, `DD`)

| Kỹ năng | Phím (Mũi tên) | Phím (WASD) | Vận tốc mục tiêu | Hiệu ứng vật lý & cảm giác tay | Phản hồi hình ảnh & âm thanh |
|---|---|---|---:|---|---|
| **Sút Thường** | `D` | `K` | `18–30 m/s` | Ra chân nhanh, hướng theo mũi tên, độ võng tự nhiên | Power Bar trắng/vàng, tiếng sút chuẩn |
| **Sút Mạnh Uy Lực (`FD`)** | **`F + D`** | **`H + K`** | **`28–42 m/s`** *(nâng `MaxSpeed = 44f`)* | Thời gian lấy đà `+0.18s`, đường bóng căng ít võng; lực `> 80%` kích hoạt **Knuckleball** rung quỹ đạo nhẹ | Cinemachine zoom FOV `-4°` (`0.28s`), **Hit-Stop `0.065s`**, Impulse mạnh, **Trail cam–đỏ rực**, nhãn `SÚT MẠNH (FD)`, SFX `CreatePowerShotBoomClip()` |
| **Sút Cứa Lòng (`ZD`)** | **`Z + D`** | **`L + K`** | `21–31 m/s` | Nâng cấp `ExecuteFinesseShot(aimDirection, power01)` chọn góc xa/gần theo hướng bấm; xoáy **Magnus** rõ rệt ($\vec{F} = k \cdot (\vec{\omega} \times \vec{v})$) | **Trail xanh ngọc / vàng**, nhãn `CỨA LÒNG (ZD)`, SFX rít gió mạnh, hoạt ảnh mở hông đặt lòng |
| **Sút Sệt Căng (`DD`)** *(tùy chọn)* | `D + D` | `K + K` | `20–32 m/s` | Nhấp `D` lần 2 khi đang nạp lực để ghim quỹ đạo thấp sát mặt cỏ (`y <= 0.45m`) qua nách thủ môn | Trail vàng mảnh, nhãn `SÚT SỆT (DD)`, tiếng miết bóng gắt |

- **Nâng cấp UI Power Bar (`OverheadPowerBar` & HUD):** Đổi màu thanh lực theo đúng kỹ năng đang nạp (`Trắng/Vàng` = `D`, `Cam Đỏ` = `FD`, `Xanh Ngọc` = `ZD`) và hiển thị tên skill tiếng Việt ngắn gọn ngay trên thanh lực.
- **Các file cần chỉnh sửa:** `GameTypes.cs` (thêm `KickType.PowerDriveFD`, `KickType.LowDrivenDD`), `BallPhysicsConfigSO.cs`, `PlayerInputBrain.cs`, `BallActions.cs`, `BallPhysics.cs`, `MatchManager.cs`, `MatchHUD.cs`, `ProceduralSfxFactory.cs`.

---

### 10.4. Giai đoạn 10C — Đồ họa Nhân vật Giống Người Thật & Chuyển động Khớp Chân Mượt Mà

Triển khai theo **2 tầng nâng cấp** (đều 100% miễn phí):

#### Tầng 1 — Nâng cấp ngay trên Blender 5.3.1 (Cầu thủ giải phẫu 14 khớp phân cấp)
- Tái dựng `StylizedPlayer_3D.fbx` theo tỷ lệ người thật (`1.78m`): vai rộng, eo thon, khối cơ đùi & bắp chân rõ ràng, khuôn mặt có mũi/mắt/tóc nhiều kiểu biến thể, áo đấu cổ tim có số lưng, quần đùi, tất dài, giày đinh 3D tách màu.
- Tách **14 khớp phân cấp** (thay cho 6 khối cứng cũ):
  - Trục thân: `Pelvis → Spine → Chest → Neck/Head`
  - Tay (Trái/Phải): `UpperArm → Elbow/Forearm`
  - Chân (Trái/Phải): `Thigh → Knee/Shin → Ankle/Foot`
- Nâng cấp `ArticulatedPlayerAnimator.cs`:
  - **Chu kỳ chạy 2 đoạn:** Chân lăng gập đầu gối `65°–85°` ở pha co, chân trụ gập nhẹ `12°` khi chạm đất, cổ chân nhấc gót đẩy đà.
  - **Xoay ngược chiều hông–vai (Counter-Rotation):** Hông xoay `±8°`, vai xoay ngược `-±10°` tạo dáng chạy VĐV tự nhiên.
  - **Động tác đặc trưng:** Mở hông đặt lòng khi sút `ZD`, vung chân sau rộng + gập gối dứt khoát khi tung cú `FD`, chồm người đón bóng khi đỡ bước 1.

#### Tầng 2 — Chuẩn Người Thật **Humanoid Rig + Mixamo Animator Blend Tree**
1. Tạo/tải base mesh người thật **100% miễn phí** từ **MPFB2 (MakeHuman Plugin for Blender)** hoặc **Quaternius Universal Base Characters (CC0)**.
2. Nếu dùng **MPFB2**: chỉnh hình thể vận động viên thể thao → chọn rig `Mixamo-Unity` → chạy **`Operations → Animation → Reduced Doll`** → xuất `.fbx` sạch.
3. Tải lên **Mixamo** (tài khoản Adobe miễn phí) để Auto-Rig và tải bộ clip bóng đá (`Idle`, `Jog`, `Run`, `Sprint`, `Strafe`, `Soccer Pass`, `Soccer Kick`, `Slide Tackle`, `Goalkeeper Dive`, `Victory / Trophy Lift`).
4. Trong Unity: đổi Tab **Rig** sang **`Humanoid`** (tạo Avatar chuẩn Mecanim), gán **Animator Controller** gồm **2D Freeform Blend Tree (`VelX`, `VelZ`, `Speed`)** + **Upper-Body Layer Mask** + bật **Foot IK** để bàn chân bám cỏ.
5. **Làm mượt `PlayerMotor.cs`:** Dùng `AnimationCurve` cho gia tốc/phanh, nghiêng thân vào tâm cua (**Angular Banking Roll `±14°`**), xoay hướng bằng `SmoothDampAngle`, và phát hạt bụi cỏ nhẹ dưới gót giày khi bứt tốc hoặc phanh gấp.

---

### 10.5. Giai đoạn 10D — Khán giả Hình Người 3D (GPU Instancing) & Sân Vận Động PBR

1. **Khán giả hình người 3D (`3` biến thể low-poly từ Blender 5.3.1):**
   - `Spectator_Sit.fbx` (ngồi vỗ tay), `Spectator_StandCheer.fbx` (đứng giơ 2 tay), `Spectator_Scarf.fbx` (cầm khăn cổ vũ đội nhà/khách).
   - Mục tiêu ~`150–250` triangles/người, có đầu, tóc/mũ, thân áo cổ vũ rõ dáng người.
2. **Tối ưu `60+ FPS` cho `400–800` khán giả bằng GPU Instancing:**
   - Nâng cấp `CrowdCelebrator.cs` dùng **`Graphics.DrawMeshInstanced`** theo lô (batch ≤ `1023` instance/lần gọi) kết hợp `MaterialPropertyBlock` đổi ngẫu nhiên màu áo (Xanh Đội Nhà / Đỏ Đội Khách / Trung Lập).
   - Hỗ trợ 3 chế độ hoạt ảnh: **`Ambient`** (đung đưa tự nhiên theo nhịp trận), **`GoalWave`** (bật nhảy + **Làn sóng Mexico — Mexican Wave** chạy dọc 4 khán đài theo góc phương vị), **`Championship`** (đứng dậy vẫy khăn/pháo giấy ăn mừng vô địch).
3. **Đồ họa mặt sân & ánh sáng PBR chân thực:**
   - Thay texture procedural cũ bằng bộ **PBR Grass CC0** (`Albedo`, `Normal`, `Roughness`, `AO`) pha sọc cắt cỏ sân vận động tương phản nhẹ.
   - Gắn **HDRI Skybox sân vận động CC0** vào Lighting/Environment, bật **URP ACES Tonemapping**, Soft PCF Shadows và nhẹ nhàng Bloom trên đèn pha & pháo hoa.

---

### 10.6. Kho Tài nguyên 3D, Mẫu Blender, Texture, Animation & Font 100% Miễn phí (Đã kiểm chứng)

| Loại tài nguyên | Nguồn miễn phí uy tín | Giấy phép | Tài sản đề xuất tải cho `StrikeEleven` | Đường dẫn chính thức |
|---|---|---|---|---|
| **Auto-Rig & Animation bóng đá** | **Mixamo** | Miễn phí *(cần TK Adobe free)* | `Idle`, `Run`, `Sprint`, `Soccer Kick`, `Pass`, `Tackle`, `GK Dive`, `Victory/Lift` | https://www.mixamo.com |
| **Tạo người thật trong Blender** | **MPFB2 (MakeHuman Plugin for Blender)** | Mã nguồn mở (GPL/CC0 base) | Base mesh giải phẫu người thật, xuất `Mixamo-Unity` / `Reduced Doll` FBX | https://static.makehumancommunity.org/mpfb.html |
| **Nhân vật Low-Poly Rig sẵn** | **Quaternius** *(Universal Base Characters / Animation Library)* | **CC0** (miễn phí thương mại) | Base mesh nam/nữ modular, rig humanoid tương thích Unity/Mixamo | https://quaternius.com |
| **HDRI Sân vận động & Texture cỏ** | **Poly Haven** | **CC0** | HDRI *Orlando Stadium*, *Suburban Soccer Park* + texture cỏ PBR | https://polyhaven.com |
| **Texture PBR cỏ / da bóng / kim loại cúp** | **ambientCG** | **CC0** | `Grass001`, `Grass004` (1K–4K: Albedo/Normal/Roughness), PBR kim loại vàng cúp | https://ambientcg.com |
| **Add-on model Blender (Cúp, Khán đài, Bóng)** | **BlenderKit** *(Free Tier)* | Free / RF | Tìm kiếm trực tiếp trong Blender: *trophy*, *stadium*, *soccer ball* | https://www.blenderkit.com |
| **Mẫu 3D cầu thủ / khán giả / cúp** | **Sketchfab** & **Poly Pizza** | Lọc **CC0 / Free Download** | Khán giả low-poly, cúp vô địch, sân vận động *(kiểm tra license trước khi dùng)* | https://sketchfab.com · https://poly.pizza |
| **Font tiếng Việt chuẩn UI game** | **Google Fonts — Be Vietnam Pro** | **SIL OFL 1.1** | `Regular`, `SemiBold`, `Bold` thiết kế riêng cho dấu tiếng Việt sắc nét | https://fonts.google.com/specimen/Be+Vietnam+Pro |
| **Âm thanh sân vận động & Fanfare** | **Freesound.org** | Lọc **CC0** | Tiếng hò reo sân bóng, còi trọng tài, kèn ăn mừng vô địch (nếu muốn thay SFX procedural) | https://freesound.org |

> [!TIP]
> **Nguyên tắc bản quyền an toàn:** Ưu tiên tuyệt đối **`CC0`**, **`OFL 1.1`**, và mã nguồn mở. Nếu tải bất kỳ model nào gắn nhãn **`CC-BY`** trên Sketchfab, hãy ghi tên tác giả và đường dẫn vào file `CREDITS.md` ở thư mục gốc repo để đảm bảo sạch bản quyền khi chia sẻ hoặc phát hành.

---

### 10.7. Giai đoạn 10E — Việt hóa 100% Giao diện & Hệ thống Hướng dẫn Trực quan Tiếng Việt

1. **Tích hợp Font Tiếng Việt cho TextMeshPro (tránh ô vuông `[?]`):**
   - Tải **Be Vietnam Pro** (`.ttf` từ Google Fonts) → `Assets/_Project/Fonts/`.
   - Mở **Window → TextMeshPro → Font Asset Creator**:
     - Atlas Resolution: **`2048 × 2048`**
     - Character Set: **`Unicode Range (Hex)`**
     - Dải mã bắt buộc (đã gồm **`01A0-01B0`** cho **`Ơ, ơ, Ư, ư`** và **`1EA0-1EF9`** cho toàn bộ dấu thanh kép):
       ```text
       0020-007E,00A0-017F,01A0-01B0,1EA0-1EF9,2013-2014,201C-201D,2026
       ```
   - Đặt Font Asset vừa tạo làm **Default/Fallback Font** trong `TMP Settings.asset`.
2. **Tập trung chuỗi tiếng Việt (`VietnameseStrings.cs`):**
   - Toàn bộ Title Menu (`CHƠI VỚI MÁY (5v5)`, `ĐẤU ONLINE 1v1`, `HƯỚNG DẪN`, `CÀI ĐẶT`), Online (`TẠO PHÒNG`, `VÀO PHÒNG`, `ĐỊA CHỈ IP CHỦ PHÒNG`), Pause (`TIẾP TỤC`, `ÂM LƯỢNG SFX`, `ÂM LƯỢNG KHÁN ĐÀI`, `BỘ PHÍM: MŨI TÊN ↔ WASD`), thông báo trận (`VÀO!!!`, `SIÊU PHẨM CỨA LÒNG ZD!`, `ĐẠI BÁC FD!`, `XEM LẠI BÀN THẮNG — BẤM SPACE ĐỂ BỎ QUA`), và màn hình tổng kết (`CHÚC MỪNG NHÀ VÔ ĐỊCH!`, `ĐÁ LẠI`, `VỀ MÀN HÌNH CHÍNH`).
3. **Màn hình `HƯỚNG DẪN & PHÍM TẮT` 3 cột (`ControlsGuidePanel`) + Gợi ý Ngữ cảnh Động:**
   - Mở nhanh từ cả Title Menu và Pause Menu (tự đổi phím hiển thị theo cấu hình `Mũi tên` hay `WASD`).
   - Chia 3 cột rõ ràng: **Tấn công có bóng** (`S`, `W`, `A`, `D`, `Q`, `E`, `C`), **Phòng ngự không bóng** (`Q`, `D`, `S`, `C`), **Kỹ năng nâng cao** (`F+D`, `Z+D`, `Q+W`, `D+D`, `Knock-On`).
   - Thanh gợi ý nhỏ ở cạnh dưới màn hình (bật/tắt được trong Pause) hiển thị thao tác gợi ý ngay theo tình huống (vd: đang cầm bóng trước vòng cấm → *"Giữ Z+D cứa lòng | F+D sút mạnh"*).

---

### 10.8. Giai đoạn 10F — Phần kết Lễ Trao Cúp Vô Địch & Ăn Mừng Đăng Quang

1. **Đảm bảo luôn có nhà vô địch (`MatchRulesSO`):**
   - Bổ sung tùy chọn `EnableGoldenGoalOrPenalties` khi hết 3 phút mà tỷ số hòa: đá **Bàn thắng Vàng (45s)** hoặc **3 lượt Sút Luân Lưu nhanh** để phân định đội thắng nâng cúp.
2. **Tài sản 3D mới trên Blender 5.3.1:**
   - `ChampionshipTrophy_3D.fbx` — Cúp vàng kim PBR (`Metallic 0.95 / Smoothness 0.88`), thân bầu chạm nổi, 2 quai cong, đế đá cẩm thạch đen có bảng tên `STRIKE ELEVEN CUP`.
   - `ChampionPodium_3D.fbx` — Bục đăng quang đặt tại vòng tròn giữa sân với viền đèn LED vàng ấm và phông nền `"NHÀ VÔ ĐỊCH"`.
3. **Timeline diễn hoạt `TrophyCeremonyController.cs` (`MatchState.TrophyCeremony`, ~`7.5s`, bấm `Space` để bỏ qua):**
   - **`0.0s – 1.5s` (Mãn cuộc & Tụ quân):** 3 hồi còi kết thúc trận, bục đăng quang trồi lên/hiện giữa sân, 5 cầu thủ đội thắng chạy lên bục (Đội trưởng đứng trung tâm cầm cúp), 5 cầu thủ đội thua đứng vòng ngoài vỗ tay / cúi đầu.
   - **`1.5s – 5.5s` (Cảnh quay nâng cúp):** **Cinemachine Ceremony Camera** hạ góc thấp cận cảnh và xoay quỹ đạo 360° (Orbital Crane); Đội trưởng **nâng bổng Cúp Vô Địch qua đầu**, 4 đồng đội nhảy reo vỗ tay xung quanh.
   - **`2.6s` (Cao trào đăng quang):** Kích hoạt đồng loạt **4 trụ Pháo hoa sân khấu**, **Mưa Pháo giấy Vàng Kim**, nháy ánh sáng dàn đèn pha, toàn bộ khán giả 3D nhảy **Mexican Wave**, phát **Nhạc kèn đăng quang (`CreateVictoryFanfareClip` hoặc CC0 Fanfare)** + tiếng hò reo cực đại.
   - **`6.5s+` (Tổng kết & Lưu kỷ lục):** Hiện panel **"CHÚC MỪNG NHÀ VÔ ĐỊCH!"** (hoặc **"ĐỘI KHÁCH VÔ ĐỊCH"**), cộng `TrophiesWon++` vào `LocalCareerProfile.json`, kèm nút **ĐÁ LẠI** và **VỀ MÀN HÌNH CHÍNH**.

---

### 10.9. Lộ trình Triển khai Đề xuất & Tiêu chí Nghiệm thu (`10A → 10F`)

> **Thứ tự khuyến nghị:** Làm **cảm giác bóng + skill `FD`/`ZD` + tiếng Việt** trước (`10A → 10B → 10E`) để đá thử sướng tay ngay lập tức, sau đó nâng **đồ họa nhân vật/khán giả PBR** (`10C → 10D`), và chốt bằng **Lễ Nâng Cúp** (`10F`).

| Thứ tự | Giai đoạn & Nhánh Git | Đầu ra chính | Kiểm thử bắt buộc (EditMode / PlayMode) | Cổng nghiệm thu |
|---:|---|---|---|---|
| 1 | **10A** `feat/phase-10a-ball-feel` | Touch-Based Dribbling, Knock-On, First-Touch Cushioning, Buffer `0.35s` | Test bóng tự lăn không bị khóa cứng khi mất tầm; test nạp lực 1 chạm khi bóng đang bay tới | `CI Guard` + Tests + Đá thử cảm nhận rõ bóng tách rời |
| 2 | **10B** `feat/phase-10b-shooting-skills` | `F+D` (`FD`), `Z+D` (`ZD` theo hướng), `D+D` (`DD`), Trail & Power Bar màu | Test vận tốc `FD > D`, test độ cong `ZD` đổi dấu theo `aimDirection` trái/phải | `CI Guard` + Tests + Quay/cảm nhận đường bóng rõ rệt |
| 3 | **10E** `feat/phase-10e-vietnamese-ui` | Font `Be Vietnam Pro` TMP SDF, `VietnameseStrings`, Bảng Hướng Dẫn 3 cột | Test atlas chứa đủ dấu tiếng Việt (`Ă Â Đ Ê Ô Ơ Ư Ắ Ệ Ộ Ợ Ự`); test không tràn chữ UI | `CI Guard` + `1280×720` hiển thị tiếng Việt sắc nét |
| 4 | **10C** `feat/phase-10c-realistic-players` | Model 14 khớp Blender 5.3.1 (và/hoặc Mixamo Humanoid Blend Tree) + Banking Roll | Test đủ 14 pivot/Avatar Humanoid hợp lệ, gập gối đúng pha chạy/sút | `CI Guard` + Tests + Dáng chạy & sút mượt |
| 5 | **10D** `feat/phase-10d-crowd-pbr` | 3 mẫu khán giả 3D GPU-Instanced (`400–800` người), cỏ & HDRI PBR CC0 | Test batch `DrawMeshInstanced` zero-GC, Mexican Wave chạy đúng khi ghi bàn | `CI Guard` + Giữ mượt `60+ FPS` |
| 6 | **10F** `feat/phase-10f-trophy-ceremony` | Cúp & Bục 3D, `MatchState.TrophyCeremony`, pháo hoa, nhạc kèn, `TrophiesWon` | Test kết thúc trận chuyển đúng `TrophyCeremony`, bấm `Space` skip được, `TrophiesWon` lưu JSON | `CI Guard` + Build Win64 `0 Errors/0 Warnings` |

### 10.10. Kết quả Kiểm chứng Phase 10 (Nhánh `feat/phase-10-gen2-football`)

| Hạng mục kiểm chứng | Kết quả | Chi tiết |
|---|---|---|
| Blender 5.3.1 `.fbx` Assets | **`8` model hoàn chỉnh** | Nâng `StylizedPlayer_3D` (10 mesh, 14 khớp), thêm `SpectatorHumanoid_3D` (3 biến thể), `ChampionshipTrophy_3D`, `ChampionPodium_3D` |
| Tài nguyên miễn phí CC0/OFL | **Đã tích hợp & ghi nhận** | `BeVietnamPro-Bold/Regular.ttf` (OFL 1.1), `Grass_Diff_1k/Normal_1k.jpg` & `StadiumSky_1k.hdr` (Poly Haven CC0) → `CREDITS.md` |
| Rebuild Scene (`Logs/phase10_scene2.log`) | **PASS (Exit 0)** | `BeVietnamPro_VI_SDF.asset` nướng đủ 100% ký tự tiếng Việt (chỉ thiếu ký tự trang trí `↔` không dùng runtime) |
| EditMode Tests (`Logs/phase10_editmode.xml`) | **`30/30` passed (`0` failed)** | `0.156s` — gồm test Knock-On, `FD`/`ZD`/`DD`, 1-Touch buffer, 11 clip SFX, `VietnameseStrings`, `TrophiesWon`, NGO `PowerDriveFlag` |
| PlayMode Tests (`Logs/phase10_playmode.xml`) | **`15/15` passed (`0` failed)** | `6.445s` — gồm test 14 khớp gối/khuỷu tay, GPU crowd `>= 200` người, font tiếng Việt & bảng hướng dẫn, Lễ trao cúp `TrophyCeremony` |
| Windows x64 Build (`Logs/phase10_build.log`) | **`Result=Succeeded`** | `Errors=0`, `Warnings=0`, `SizeBytes=107546126` (~`107.5 MB`, tổng thư mục `Builds/` `108,066,766` bytes) |

> *(Ghi chú mở rộng tùy chọn tiếp theo: nối rig **MPFB2 / Quaternius + Mixamo Humanoid Blend Tree** trong Unity Editor để thay hoạt ảnh procedural 14 khớp bằng mocap thật, và kết nối **UGS Sessions + Relay** để đá Online 1v1 qua Internet).*

---

## Chương 11 — Tổng Kiểm Duyệt Toàn Dự Án (Phase 0 → 11), Khắc Phục Lỗi Tỷ Lệ FBX `0.01x` & Visual Scorecard

Sau khi chơi thử bản Phase 10 (`StrikeElevenOnline.exe`), ảnh chụp thực tế cho thấy **mất toàn bộ 10 cầu thủ và khán giả** (*"bị mất người rồi"*). Phase 11 (`feat/phase-11-full-audit-fix`) đã thực hiện tổng kiểm duyệt từ Phase 0 → Phase 11 theo chuẩn `craft-game-floors` (`visual-scorecard.md`, `character-motion.md`, `game-feel.md`, `art-direction.md`, `scene-lighting.md`), sửa triệt để nguyên nhân gốc và toàn bộ lỗi vặt, đồng thời chụp & chấm điểm trực tiếp trên 3 khung hình render thật từ Unity URP (`1280×720`).

### 11.1. Bảng Tổng Kiểm Duyệt Tiến Độ (Phase 0 → Phase 11)

| Giai đoạn | Nhánh Git | Hạng mục chính | Trạng thái |
|---|---|---|---|
| **Phase 0** | `main` | Khởi tạo repo GitHub, CI Guard (`scripts/ci_unity_guard.py`), `huongdanlamgame_fco.md`, tài nguyên 100% miễn phí | `[x]` Hoàn tất |
| **Phase 1** | `feat/phase-1-pitch` | Sân `48×30`, Broadcast Camera Cinemachine 3, Config ScriptableObjects, Layer/Tag/PhysicsMatrix | `[x]` Hoàn tất |
| **Phase 2** | `feat/phase-2-physics` | `BallPhysics` (lực xoáy Magnus), `PlayerMotor`, `BallActions` | `[x]` Hoàn tất |
| **Phase 3** | `feat/phase-3-ai` | `PlayerInputBrain`, `TeamManager`, `OutfieldAIBrain`, `GoalkeeperAI` | `[x]` Hoàn tất |
| **Phase 4** | `feat/phase-4-match-loop` | `MatchManager`, `MatchHUD`, `StrikeElevenSceneBuilder` | `[x]` Hoàn tất |
| **Phase 5** | `feat/phase-5-tests-build` | Sửa serialization, TMP Essentials, EditMode/PlayMode tests & build Win64 | `[x]` Hoàn tất |
| **Phase 6A** | `feat/phase-6a-stadium-gameplay` | Sân vận động 4 phía, Lob/`Q+W`/Jockey, Minimap Radar, Replay, Title/Pause shell | `[x]` Hoàn tất |
| **Phase 6B** | `feat/phase-6b-online-ngo` | Đấu Online 1v1 (Unity NGO `2.14.0` Listen Server) + `NETWORKING.md` | `[x]` Hoàn tất |
| **Phase 7** | `feat/phase-7-final-polish` | SFX procedural + âm nền khán đài, Overhead Power Bar, đổi phím `MŨI TÊN ↔ WASD`, Prefabs | `[x]` Hoàn tất |
| **Phase 8** | `feat/phase-8-blender-3d-assets` | 5 model `.fbx` Blender 5.3.1 (bóng 32 múi, khung thành, cầu thủ, khán đài, đèn pha) | `[x]` Hoàn tất |
| **Phase 9** | `feat/phase-9-senior-eng-audit` | Dọn starter template URP, Zero-GC hot loops, Audio Floor (sliders `SFX`/`Crowd`, ducking `-6 dB`), Clean Game Shell, git-index `.meta` check | `[x]` Hoàn tất |
| **Phase 10** | `feat/phase-10-gen2-football` | Bóng tách rời (Touch-Based Dribbling, Knock-On, 1-Touch Buffer `0.38s`), `FD`/`ZD`/`DD`, cầu thủ 14 khớp + Banking, khán giả 3D + Mexican Wave, Việt hóa `BeVietnamPro_VI_SDF`, Hướng dẫn 3 cột, Bàn thắng Vàng & Lễ trao cúp | `[x]` Hoàn tất |
| **Phase 11** | `feat/phase-11-full-audit-fix` | Khắc phục lỗi tỷ lệ FBX `0.01x` (`useFileScale = false`), chuẩn hóa submesh order toàn bộ 8 FBX, khán giả 16 khu vực `MeshRenderer`, bục vô địch `180°` & `y=0.52m`, cỏ xanh ngọc `Turf_MicroGrass.png`, `ActiveRing` `URP/Unlit`, biển quảng cáo kín góc, ánh sáng `Trilight`/`80m`/Vignette, idle breathing, Việt hóa `OnlineSessionController` + gợi ý 2 dòng, test bounds mét thực tế & Visual Scorecard `>= 4/5` | `[x]` Hoàn tất |

### 11.2. Nguyên nhân gốc & Các bản vá Phase 11

| # | Vấn đề phát hiện | Nguyên nhân gốc | Giải pháp triệt để |
|---:|---|---|---|
| 1 | **Mất toàn bộ cầu thủ, khán giả, cúp & bục** (`0.01×`) | 4 FBX Phase 10 xuất từ Blender có `UnitScaleFactor = 1.0` (`Lcl Scaling = [100,100,100]`) trong khi đỉnh raw đã là mét `1:1`; Unity `ModelImporter.useFileScale = true` nhân `0.01` khi lấy raw `Mesh` sub-asset (`1.81m` → `1.8cm`) | Bật `useFileUnits = true`, **`useFileScale = false`**, `globalScale = 1f` trong `StrikeElevenSceneBuilder.ConfigureFbxImportSettings()` → toàn bộ 8 FBX nhập chuẩn `1:1` mét |
| 2 | **Lệch thứ tự vật liệu submesh trên 6 model FBX** | Unity `ModelImporter` đánh chỉ số submesh theo thứ tự *first-seen polygon* trong FBX, khác với thứ tự `Connections` → áo bị trắng ngực, cổ động viên đứng bị mất áo (màu da), cúp đen đế vàng | Đọc trực tiếp binary FBX và gán đúng thứ tự: `Mesh_Torso` `[shorts, body, stripe]`, `Mesh_Head` `[skin, eyes, hair]`, `Mesh_ShinL/R` `[stripe, body, boot]`, `Spectator_Cheer/Scarf` `[accent, jersey, skin]`, `Mesh_Trophy` `[marble, gold]`, `SoccerBall_32Panel` `[black, white]`, `FloodlightTower_3D` `[concrete, pole, lamp]`, `StadiumStand_Canopy` `[concrete, roof, royalBlue]` |
| 3 | **Rủi ro strip shader `INSTANCING_ON` ở `.exe` standalone** | `Graphics.DrawMeshInstanced` có thể mất khán giả nếu vật liệu không gắn trên `MeshRenderer` đang hoạt động trong scene | Chuyển `CrowdCelebrator` sang **16 nhóm `CrowdSection_0..15`** chứa `MeshRenderer` thật (`>= 200` khán giả 3D), animate zero-GC cho `Ambient` / `GoalWave` (Mexican Wave) / `Championship` |
| 4 | **Vòm bục vô địch chắn camera & chân hàng sau xuyên bục** | Vòm cao `3.62m` của `ChampionPodium_3D.fbx` nằm ở `Z = -1.28..-0.82`; 2 slot sau đặt ở `y = 0.26f` trong bậc cao `0.52m` | Xoay `PodiumVisual` `180°` trục `Y`, nâng toàn bộ 5 slot vô địch lên `y = 0.52f`, xếp đội Á quân thành 2 hàng vỗ tay hai bên phía trước bục |
| 5 | **Vòng chân `ActiveRing` đặc xanh & viền bóng vuông** | Dùng `Cylinder` đặc `Mat_ActiveRing` (`URP/Lit`), che mất cỏ và để lại viền phản sáng hình vuông | Tạo texture `ActiveRing_Halo.png` rỗng tâm kèm mũi tên hướng chạy, gắn lên `Quad` xoay `(90,0,0)` với shader **`URP/Unlit`** trong suốt |
| 6 | **Mặt cỏ nâu tối, bóng cắt sớm, hở góc biển quảng cáo** | `Grass_Diff_1k.jpg` thiên nâu khô; `shadowDistance = 50m` thiếu góc xa; `AdBoard` emission quá sáng và thiếu độ dài góc | Tạo `Turf_MicroGrass.png` xanh ngọc pha sọc sáng/tối + giữ normal map CC0, `Trilight` ambient, `shadowDistance = 80m`, `Vignette = 0.18f`, texture `AdBoard_Banner.png` kín 4 góc |
| 7 | **10 cầu thủ lưu đè tại `(0,0,0)` trong EditMode** | `agent.ResetToKickoff()` gọi qua `PlayerMotor` trong EditMode để lại vị trí `(0,0,0)` trước khi lưu scene | Sửa `PlayerMotor.ResetMotor()` gán `transform.SetPositionAndRotation` trước và chặn ghi `_rb` ngoài PlayMode, kèm đặt `go.transform.SetPositionAndRotation(kickoffPos, kickoffRot)` trong `SpawnSquad()` |
| 8 | **Hoạt ảnh đứng yên, Việt hóa 100% & ngắt dòng gợi ý** | Thiếu idle breathing; `OnlineSessionController.cs` còn chuỗi tiếng Anh; dòng gợi ý `"Gọi chạy chỗ"` bị gãy | Thêm `_smoothedSpeedN` + idle breathing (`~0.57 Hz`) trong `ArticulatedPlayerAnimator.cs`; Việt hóa toàn bộ `OnlineSessionController.cs` qua `VietnameseStrings.cs`; bỏ ký tự thừa `↔`; chuẩn hóa gợi ý 2 dòng (`680×62`, `fontSize = 15`) |

### 11.3. Visual Scorecard (`craft-game-floors/references/visual-scorecard.md`)

| Trục đánh giá | Điểm | Bằng chứng trên 3 ảnh render Unity URP (`1280×720`) |
|---|---:|---|
| **Palette & Value** | **4/5** | Cỏ xanh ngọc sọc rõ nét, vạch vôi trắng sắc, áo Xanh Royal vs Đỏ Crimson nổi bật, biển quảng cáo navy–vàng–cyan và cúp vàng tương phản cao |
| **Material & Light** | **4/5** | Đúng 100% thứ tự submesh trên 8 FBX, cúp vàng bóng trên đế đá đen, `ActiveRing` `URP/Unlit` không viền vuông, `Trilight` ambient + bóng mềm `80m` + ACES + Vignette |
| **Silhouette & Motion** | **4/5** | Dáng cầu thủ 14 khớp `~1.81m` rõ đầu/tóc/mắt/áo/quần/tất/giày, gập gối & khuỷu tay rõ ràng ở ảnh close-up, có idle breathing & smooth settle |
| **Composition & Depth** | **5/5** | Góc Broadcast thấy đủ đội hình 5v5, vòng sáng cyan, biển quảng cáo kín góc và 3 tầng khán đài; cảnh trao cúp cân đối cả 2 đội, vòm bục phía sau, bóng không xuyên bục |
| **Effect Economy** | **4/5** | Glow vừa phải ở `ActiveRing`, đèn pha và bloom nhẹ, không lóa hoặc rối mắt |
| **UI Integration** | **4/5** | 100% tiếng Việt (`BeVietnamPro_VI_SDF`, không thiếu glyph), `OnlineSessionController` đã Việt hóa, gợi ý đáy màn hình chia 2 dòng cân đối |

### 11.4. Kết quả Kiểm chứng Tự động & Build Win64 (Phase 11)

| Hạng mục kiểm chứng | Kết quả | Chi tiết |
|---|---|---|
| Rebuild Scene (`Logs/phase11_scene3.log`) | **PASS (`EXIT_CODE=0`)** | 10 cầu thủ lưu đúng tọa độ giao bóng (`Home_Forward=(-1.60, 0, 0)`, `Away_GK=(22.20, 0, 0)`), không lỗi/cảnh báo |
| Chụp 3 ảnh kiểm duyệt (`Logs/phase11_capture3.log`) | **PASS (`EXIT_CODE=0`)** | `unity_verify_broadcast_5v5.png`, `unity_verify_player_closeup.png`, `unity_verify_trophy_ceremony.png` (`1280×720`) |
| EditMode Tests (`Logs/phase11_editmode.xml`) | **`31/31` passed (`0` failed)** | `0.30s` — thêm test chuỗi tiếng Việt Online & gợi ý 2 dòng |
| PlayMode Tests (`Logs/phase11_playmode.xml`) | **`17/17` passed (`0` failed)** | `8.23s` — thêm assert `bounds` mét thực tế cho cả 10 cầu thủ (`1.55m–2.15m`), `>= 200` khán giả 3D, `ChampionPodium`, `ChampionshipTrophy` |
| Windows x64 Build (`Logs/phase11_build.log`) | **`Result=Succeeded`** | `Errors=0`, `Warnings=0`, `SizeBytes=107079742` (tổng thư mục `Builds/` `107,600,382` bytes) |

---

## Chương 12 — Bóng Tự Do Thuần Vật Lý, Chuyền 360° Không Dính Chân & Hiệu Ứng Sút FC Online

Phản hồi sau khi chơi thử Phase 11: *"tôi vẫn ko chuyển được bóng vẫn dính vào người hãy tách biệt quả bóng là 1 thực thể chuyển động tự do theo tác động của người chơi, các hiệu ứng sút"*. Nhánh `feat/phase-12-free-ball-and-shot-fx` xử lý dứt điểm 4 nguyên nhân gốc:

| # | Nguyên nhân gốc | Bản vá Phase 12 |
|---:|---|---|
| 1 | **Bóng sút/chuyền tự va vào capsule chính người đá** (`Kick` thiếu `Physics.IgnoreCollision`, khoảng đẩy `0.62m < 0.22m + 0.42m`) | Bật `Physics.IgnoreCollision` giữa bóng và capsule người sút/chuyền trong `0.32s` (`0.22s` với `Knock-On`), giảm `BallPhysicsMat` `bounceCombine` sang `Average`, thêm `PlayerPhysicsMat` (`bounciness = 0.05f`, `Minimum`) |
| 2 | **Lực hút servo giữ bóng ở chân & ma sát quá nặng** (`desiredBallPos` kéo bóng trong `2.15m`, dừng chân ép tốc độ về `0`, `GroundDamping = 1.35f`) | Viết lại `ApplyTouchBasedDribble()` thuần xung đẩy chân về phía trước (bỏ hoàn toàn position servo), đi lùi ngược hướng bóng tự tách khỏi bóng (`FreeBall`), đứng yên bóng lăn tự nhiên theo ma sát cỏ `GroundDamping = 0.72f`, siết bán kính nhặt bóng chân xuống `0.95m` kèm chặn hút khi chạy rời bóng |
| 3 | **Mất nút chuyền khi đổi người & kẹt giao bóng** (`_switchGraceTimer` chặn cả nút tấn công, `FindBestPassTarget` từ chối đồng đội phía sau khi không giữ phím hướng) | Gỡ khóa `_switchGraceTimer` khỏi `HandleOffenseInputs` (chỉ giữ trên xoạc bóng phòng ngự), mở tầm `CanStrikeBall = 1.85m`, buffer `0.55s` kèm tự bước vào đón bóng khi thả phím hướng, thêm `allowAnyDirectionFallback` cho cú bấm `S`/`W`/`A` lúc giao bóng |
| 4 | **Hiệu ứng sút nghèo nàn** (chỉ có dải trail mảnh) | Thêm `KickImpactBurst` (`KickSpark_Soft.png` tia sáng tròn mềm + co kích thước), `KickShockwaveRing` (`Ring_WhiteMask.png` trắng tinh khiết nhân màu cam lửa `FD` / cyan `ZD` / vàng `DD`), `PassTargetRing` vàng gold dưới chân đồng đội nhận bóng, giật `FOV -5.5°` / `HitStop 0.075s` / `Impulse 0.78f` cho `FD`, `FOV -2.2°` cho `ZD`, xoáy `MagnusCoefficient = 0.155f`, và dòng thông báo tiếng Việt (`ĐẠI BÁC FD!`, `CỨA LÒNG ZD!`, `SÚT SỆT DD!`, `CHỌC KHE BỔNG!`, `BỨT TỐC KNOCK-ON!`) |

### 12.1. Kết quả Kiểm chứng Tự động & Build Win64 (Phase 12)

| Hạng mục | Kết quả | Chi tiết |
|---|---|---|
| Rebuild Scene (`Logs/phase12_scene2.log`) | **PASS (`EXIT_CODE=0`)** | Đồng bộ `BallPhysicsConfig.asset`, `Ring_WhiteMask.png`, `KickSpark_Soft.png`, `PlayerPhysicsMat`, `ShotCalloutText` |
| Chụp ảnh VFX (`Logs/phase12_capture2.log`) | **PASS (`EXIT_CODE=0`)** | `unity_verify_shot_fx_fd.png`: vòng xung kích cam lửa, tia lửa tròn mềm, vòng `ActiveRing` cyan & `PassTargetRing` vàng |
| EditMode Tests (`Logs/phase12_editmode.xml`) | **`32/32` passed (`0` failed)** | `0.16s` — thêm `NeutralKickoffPass_FindsTeammateBehindForward_AndLaunchesBallFreely` |
| PlayMode Tests (`Logs/phase12_playmode.xml`) | **`20/20` passed (`0` failed)** | `8.49s` — thêm test PhysX thật `FreeBall_SeparatesFromPlayer_WhenRunningAway_AndNeverSticks`, `BackwardPass_ClearsKickerOwnCapsule_AndTravelsCleanly`, và `ShotVfx_BurstShockwavePassRingAndCallout_AreWiredAndTriggerOnFD` |
| Windows x64 Build (`Logs/phase12_build.log`) | **`Result=Succeeded`** | `Errors=0`, `Warnings=0`, `SizeBytes=107140686` (tổng thư mục `Builds/` `107,661,326` bytes) |

---

## Chương 13 — Sửa lỗi xoay tròn, chuyền/đổi người phím S & Chế độ 2 Người trên 1 bàn phím

Nhánh `feat/phase-13-no-spin-pass-2p-local` giải quyết triệt để phản hồi: *"sửa lỗi cầu thủ bị xoay tròn, chỉ quay mặt về hướng mũi tên của người chơi, thêm chế độ 2 người dùng trên 1 bàn phím như di chuyển bằng ASWD, bấm phím s là đổi người, s là chuyền thường bóng rời khỏi người chơi hiện tại và chuyển bóng lăn sang hướng cầu thủ quân ta theo hướng mũi tên"*.

| # | Hạng mục | Giải pháp kỹ thuật Phase 13 |
|---:|---|---|
| 1 | **Cầu thủ bị xoay tròn khi va chạm / đứng yên** | Khóa toàn bộ 3 trục xoay (`RigidbodyConstraints.FreezeRotation`) trong `PlayerMotor.EnsureBodyConfigured()`, ép `angularVelocity = Vector3.zero` mỗi tick `FixedUpdate`, thay `SmoothDampAngle` bằng `_currentYawDeg = Mathf.MoveTowardsAngle(...)` và chỉ cập nhật hướng khi `_updateFacingRequested == true` (tắt auto-face của Jockey & bước đón bóng trung lập) |
| 2 | **Chuyền sệt rời chân lăn thấp theo hướng mũi tên & đỡ bóng gọn** | Hạ `FirstTouchDamping` về `0.22f` (chống bóng đập người nhận bật văng), giới hạn tốc độ sau đỡ bóng của người đứng yên `<= 3.4 m/s`, nâng `KickImmunitySeconds = 0.35f`, xuất phát hướng chuyền từ vị trí bóng thật với `Vector3.up * 0.08f`, siết nón chọn đồng đội theo hướng mũi tên (`align >= 0.22f`, không tự chuyền ngược khi người chơi đã giữ phím hướng) |
| 3 | **Phím `S` vừa chuyền vừa đổi người & chặn double-switch** | Khi không cầm bóng và không đứng trong tầm sút/đón bóng, bấm `S` (hoặc `Q`) đổi sang đồng đội gần bóng nhất; gỡ cơ chế tự hút chạy về bóng khi giữ `S` để không kéo lệch hướng mũi tên; khóa `_lastSwitchFrame` chống đổi người 2 lần trong cùng frame |
| 4 | **Chế độ Đấu 2 Người (1 Bàn phím)** | Mở rộng `PlayerInputBrain.InputProfile` 4 chế độ (`SingleArrowsFcOnline`, `SingleWasd`, `LocalP1Wasd`, `LocalP2Arrows`) không trùng bất kỳ phím gameplay nào; thêm `Player2InputBrain`, nút **`ĐẤU 2 NGƯỜI (1 BÀN PHÍM)`**, vòng active P2 đỏ san hô (`Mat_ActiveRingAway`), `PassTargetRingP2`, thanh thể lực P2, overhead power bar P2, camera trung tâm giữa 2 người chơi, chấm radar P2 và hướng dẫn tiếng Việt 3 cột riêng cho chế độ 2P |

### 13.1. Kết quả Kiểm chứng Tự động & Build Win64 (Phase 13)

| Hạng mục | Kết quả | Chi tiết |
|---|---|---|
| Rebuild Scene (`Logs/phase13_scene2.log`) | **PASS (`EXIT_CODE=0`)** | 0 error CS, 0 warning CS; thêm `Mat_ActiveRingAway`, `Player2InputBrain`, `PassTargetRingP2`, nút/HUD 2 người |
| Chụp ảnh kiểm duyệt (`Logs/phase13_capture.log`) | **PASS (`EXIT_CODE=0`)** | `unity_verify_broadcast_5v5.png` & `unity_verify_shot_fx_fd.png`: vòng `ActiveRing` mask trắng nhuộm cyan sắc nét, mũi tên hướng rõ, sóng xung kích cam + tia lửa mềm + vòng vàng mục tiêu chuyền |
| EditMode Tests (`Logs/phase13_editmode2.xml`) | **`35/35` passed (`0` failed)** | `0.22s` — thêm kiểm tra 0 trùng phím P1/P2, chuyền sệt theo hướng mũi tên, và chuỗi tiếng Việt 2P |
| PlayMode Tests (`Logs/phase13_playmode3.xml`) | **`24/24` passed (`0` failed)** | `16.08s` — thêm test khóa xoay khi va chạm mạnh, chuyền sệt lăn thấp & đỡ bước một gọn, `S`/`Q` đổi người không double-switch, và vòng đời chế độ 2P |
| Windows x64 Build (`Logs/phase13_build.log`) | **`Result=Succeeded`** | `Errors=0`, `Warnings=0`, `SizeBytes=107194910` (tổng thư mục `Builds/` `107,715,550` bytes) |

> **Sửa lỗi phát hiện trong kiểm thử Phase 13:** `TeamManager.ResetFormation()` trước đây gọi `RestoreDefaultAIBrain()` nhưng quên xóa `ActivePlayer = null`, khiến khi giao bóng/đá lại `Home_Forward` bị giữ nguyên AI và ẩn `ActiveRing`; đồng thời `BallPhysics.SetOwner()` được bổ sung hãm tốc bước một (`0.55 m/s` khi bóng lao vào thân người đứng yên, `1.25 m/s` hướng khác) chống bật ngược ống chân.

---

*Tài liệu được thiết kế & kiểm chứng tương thích với **Unity `6000.1.8f1` (URP 17)**, **Cinemachine `3.x`**, **New Input System** và **uGUI + TextMeshPro** tại `d:\game\antiCodeGame`.*
