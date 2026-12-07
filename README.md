# Drone vs. Enemy Combat Simulation (Unity 3D)

A 3D tactical drone combat prototype built in Unity (C#) featuring physics-based drone flight, a modular Finite State Machine (FSM) enemy AI with NavMesh pathfinding, generic object pooling, and ScriptableObject-driven audio/UI systems.

---

## 🎮 Controls

| Key / Input | Action |
| :--- | :--- |
| **`W` / `S`** | Move Forward / Backward |
| **`A` / `D`** | Rotate Drone Left / Right |
| **`E` / `Q`** | Ascend / Descend Altitude |
| **`Spacebar`** | Fire Missile (Hold for rapid fire) |

---

## ✨ Features Implemented

* **Physics-Based Player Drone & Smooth Camera:** Responsive `Rigidbody` acceleration, horizontal speed clamping, rotor spin & pitch/roll visual tilt, altitude thruster audio/particles, ground-clipping protection, and `LateUpdate` third-person camera follow.

* **Generic Object Pooling (`ObjectPool<T>`):** Reusable generic pool shared across player missiles, enemy projectiles, pooled `AudioSource` instances, and hit particle effects (`PooledParticle`) to eliminate runtime garbage collection spikes.

* **Finite State Machine (FSM) Enemy AI:** 3D soldier character with `NavMeshAgent` waypoint patrol, line-of-sight obstacle raycasting, long-range damage aggro alerts, 3D barrel aiming at airborne targets, and Animator state transitions (`Walk` → `Run` → `Aim/Shoot`).

* **Decoupled Event-Driven Architecture:**
  * `IDamageable` interface & reusable `Health` component shared across the Player Drone, Enemy Soldier, and `"Target"`-tagged Dummy Targets.
  * `ScriptableObject` Audio Channel (`AudioEventChannelSO` + `SoundSO`) supporting both 2D UI sounds and 3D spatial sound effects.
  * `ScriptableObject` End Screen Themes (`EndScreenThemeSO`) dynamically styling Victory and Defeat states with full pause (`Time.timeScale = 0`) and scene restart.

---

## Gameplay Screenshots

| Drone Flight & Arena | Target Practice & VFX |
| :---: | :---: |
| ![Drone Flight](ScreenShots/drone_flight.png) | ![Target Practice](ScreenShots/target_vfx.png) |

| Enemy Combat & HUD | Victory / Defeat End Screen |
| :---: | :---: |
| ![Enemy Combat](ScreenShots/enemy_combat.png) | ![End Screen](ScreenShots/end_screen.png) |


---

## ⚠️ Known Bugs & Limitations

* **Single-Enemy Focus:** Currently tuned for single-squad encounters; multi-enemy coordination (flanking or cover-seeking) is not yet implemented.
* **Prototype Environment:** Uses a clean greybox/tactical test arena focused on core mechanics, AI logic, and code architecture rather than high-end environment art.
