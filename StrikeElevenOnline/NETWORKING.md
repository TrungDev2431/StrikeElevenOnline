# StrikeEleven Online — Networking Decision Record

## Stack Chosen
- **Netcode:** `com.unity.netcode.gameobjects` **`2.14.0`** (latest 2.x release compatible with Unity `6000.1.8f1`; NGO `3.x` targets Unity `6000.7`).
- **Transport:** `com.unity.transport` **`2.6.0`** (`Unity.Netcode.Transports.UTP.UnityTransport`) over UDP port **`7777`**.
- **Topology:** **Listen Server 1v1** (Host = Home Blue squad + authoritative simulation; Client = Away Red squad sending compressed FC Online inputs; AI controls the remaining 4 teammates on each side plus Away if Player 2 disconnects).
- **Cost:** **100% Free** (zero paid relay, backend, or third-party licenses).

## Architecture & Authority Boundaries
- **One writer per value:**
  - Server owns `BallPhysics`, `PlayerMotor`, `OutfieldAIBrain`, `GoalkeeperAI`, `GoalTrigger`, and `MatchManager` state.
  - Client sets `BallPhysics.SetKinematicProxy(true)` and `PlayerMotor.SetKinematicProxy(true)` for all 10 players and interpolates smoothly toward the latest `MatchPoseSnapshot`.
- **Input Parity:** `NetworkInputBrain` receives `NetworkPlayerInput` packets (`Move`, `Sprint`, `Jockey`, `Contain`, `Q Switch/Forward Run`, `D Tackle`, and charged `S/W/Q+W/A/D/Z+D` releases) with one-shot trigger latching so no press is dropped between network ticks.
- **Presentation Split:** Goals, kicks, confetti, camera impulse, crowd jumps, and procedural audio run locally via lightweight `[Rpc(SendTo.NotServer)]` signals rather than streaming VFX state.

## Four Budgets
1. **Player Count:** 2 human players (controlling 5v5 squads; 10 synchronized avatars + 1 ball).
2. **Tick / Send Rates:** `50 Hz` Unity physics · `25 Hz` Server→Client `MatchPoseSnapshot` · `30 Hz` (plus immediate on release/press) Client→Server `NetworkPlayerInput`.
3. **Bandwidth Target:** ~`5 KB/s` downstream snapshots + ~`1 KB/s` upstream inputs per match.
4. **Latency Target:** Casual 1v1 / LAN `< 60 ms` RTT (no client-side rollback prediction).

## Tradeoff & Rewrite Cost Note
Because NGO `2.14.0` is **not** a rollback-and-replay physics netcode, high-latency competitive play (`> 100 ms`) will show slight input-to-motion delay for the joining Client. Migrating later to competitive ranked play with rollback/prediction (e.g., **Unity Netcode for Entities / GhostObject** on dedicated servers) would require refactoring player/ball ownership and replacing `Rigidbody` simulation with deterministic tick-buffered state.

## Free UGS Cloud Upgrade Path (Optional)
Once the project is linked to a free Unity Cloud Project ID, swap `OnlineSessionController`'s direct `SetConnectionData(ip, port)` call with **Unity Multiplayer Services (Sessions + Relay)** join codes (`CreateSessionAsync` / `JoinSessionByCodeAsync` with `.WithRelayNetwork()`), keeping `NetworkMatchBridge`, `NetworkInputBrain`, and `NetworkPlayerInput` unchanged.

## Local 2-Window Testing (`127.0.0.1:7777`)
1. Launch two instances of `Builds/StrikeElevenOnline.exe` on the same machine (or two PCs on LAN).
2. Window 1 (Host / Blue): **ONLINE 1v1 (HOST / JOIN)** → **HOST MATCH (PORT 7777)**.
3. Window 2 (Client / Red): **ONLINE 1v1 (HOST / JOIN)** → keep `127.0.0.1` (or enter Host's LAN IP) → **JOIN MATCH**.
4. Window 1 controls Home (Blue) and Window 2 controls Away (Red) using standard FC Online controls (`Arrows`, `E`, `C`, `Q`, `Q+W`, `A`, `S`, `W`, `D`, `Z+D`).
