## Giai đoạn / Phạm vi
- [ ] Phase 0 — Repo / Docs / CI
- [ ] Phase 1 — Pitch, Configs, Camera CM3
- [ ] Phase 2 — BallPhysics (Magnus), PlayerMotor, BallActions
- [ ] Phase 3 — Input, TeamManager, OutfieldAI, GoalkeeperAI
- [ ] Phase 4 — MatchManager, HUD, SceneBuilder, Feel/SFX
- [ ] Phase 5 — Tests, Visual Scorecard, Build
- [ ] Phase 6 — 3D Assets (Blender/CC0) / Online

## Mô tả thay đổi
- 

## Checklist trước khi merge
- [ ] Đã commit đủ file `.meta` đi kèm mọi file/thư mục mới trong `Assets/` (nếu có)
- [ ] Không commit `Library/`, `Temp/`, `obj/`, `Logs/`, `Build/`, `Builds/`, `UserSettings/`
- [ ] Đã chạy local: `python scripts/ci_unity_guard.py` → **PASS**
- [ ] `Fast Repo & Unity 6 Guard CI` xanh
- [ ] *(Khi đã bật Unity CI)* 0 Console Error, EditMode/PlayMode tests xanh
