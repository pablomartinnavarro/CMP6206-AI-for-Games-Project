# CMP6206 – Artificial Intelligence for Games
## 3D Warehouse Stealth AI Simulation

**Student ID:** 26174134  
**Module:** CMP6206 – Artificial Intelligence for Games (Birmingham City University)  
**Engine:** Unity 6 (`6000.6.3f1`, Built-in 3D Render Pipeline)  
**Language:** C#  
**Navigation Paradigm:** Custom Grid-Based Spatial Graph + Octile A* Pathfinding (zero `NavMesh` dependency)
**Kanban Board:** [CMP6206 Stealth AI Development](https://github.com/users/pablomartinnavarro/projects/1)

---

## 1. Project Overview & User Guide

This 3D tactical stealth simulation takes place inside a closed 30 x 30 m industrial warehouse patrolled by two autonomous security agents governed by distinct AI architectures: a **Finite State Machine (FSM)** and a **Behaviour Tree (BT)**. The player infiltrates the facility in first-person perspective, relying on line-of-sight cover, crouching to suppress acoustic footprints, and predicting patrol paths to complete the mission.

### Mission Objectives
* **Win Condition:** Locate and collect all **4 Security Keycards** distributed across the warehouse, unlocking the **Extraction Zone** (which transitions visually from red to green), and enter the zone to escape.
* **Loss Condition:** Entering the lethal capture radius of either guard triggers an immediate **Game Over** screen, locking player input until the mission is restarted.

### Controls
| Input | Action |
| :--- | :--- |
| **`W` `A` `S` `D`** | Move infiltrator |
| **Mouse** | Look / rotate camera |
| **`Left Ctrl`** | Crouch (reduces player noise radius to evade acoustic detection) |
| **`V`** | Toggle real-time AI visualization (3D vision cones & floating state labels) |
| **`R`** | Restart simulation (on Victory / Game Over screen) |

---

## 2. How to Run the Application

### Option A: Windows Executable (`bin/`)
1. Navigate to the `bin/` directory in the submission archive.
2. Ensure all accompanying folders (`CMP6206_StealthAI_Data/`, `MonoBleedingEdge/`, and Unity DLLs) remain in the same directory as the executable.
3. Double-click **`CMP6206_StealthAI.exe`** to launch the Release build.

### Option B: Unity Editor (`code/`)
1. Open **Unity Hub** and add the `code/CMP6206_StealthAI/` project folder using **Unity 6 (`6000.6.3f1`)**.
2. Open `Assets/Scenes/SampleScene.unity`.
3. Press **Play** to run the simulation (switch between **Game** and **Scene** views to inspect both runtime AI visuals and Editor raycast/path Gizmos).

---

## 3. PEAS Framework Specification

Following Russell and Norvig's (2021) rational agent model, the security agents operate under the following PEAS formulation:

| Component | Description |
| :--- | :--- |
| **Performance Measure** | Rapid detection and interception of the infiltrator; uninterrupted coverage of assigned patrol routes; minimal pathfinding oscillation around obstacles. |
| **Environment** | Closed 30 x 30 m 3D industrial warehouse discretized into a 30 x 30 spatial grid (900 cells) with static crate/wall obstacles, 4 keycard pickups, and 1 extraction zone. Partially observable and dynamic due to player movement. |
| **Actuators** | Continuous 3D locomotion (`Vector3.MoveTowards`), smooth yaw rotation (`Quaternion.Slerp`), humanoid skeletal animation controller (`Idle`, `Walk`, `Run`), runtime vision/state indicators, and procedural audio cues. |
| **Sensors** | Conical visual perception (90 deg FOV, 12 m range) validated with `Physics.Raycast` occlusion against the `Obstacle` layer; acoustic hearing radius (FSM guard) reacting to player movement posture. |

---

## 4. AI Architecture Comparison

To evaluate deterministic state-driven logic against modular hierarchical decision-making (Millington, 2019), both guards share the same custom A* navigation solver while differing in decision architecture, sensory profile, and visual identity:

| Feature | `Enemy_FSM` (`Guard_Swat`) | `Enemy_BT` (`Guard_Vanguard`) |
| :--- | :--- | :--- |
| **Architecture** | Finite State Machine (`enum` + `switch-case`) | Modular Behaviour Tree (`BTNode`, `Selector`, `Sequence`) |
| **States / Branches** | `Patrol` -> `Investigate` -> `Chase` | Priority `Selector` -> `Sequence(CheckVision, TaskChase)` / `TaskPatrol` |
| **Sensory Perception** | Vision cone (90 deg, 12 m) **+ Acoustic hearing** | Vision cone (90 deg, 12 m) with occlusion raycasting |
| **Memory Model** | Internal state fields (`lastKnownPosition`, `searchTimer`) | Shared Blackboard dictionary (`SetData` / `GetData`) |
| **Movement Speeds** | Patrol: `2.5 m/s` / Chase: `4.0 m/s` | Patrol: `2.5 m/s` / Chase: `4.2 m/s` |
| **Re-pathing Interval** | `0.35 s` during Chase | `0.25 s` during Chase (direct pursuit below `1.2 m`) |

### Behaviour Tree Hierarchy (`EnemyBT.cs`)
Implemented from scratch in C# without third-party plugins, following the standard composite tick model returning `SUCCESS`, `FAILURE`, or `RUNNING` (Colledanchise and Ögren, 2018):

                      [ ROOT: Selector ]
                        /            \
                       /              \
          [ Sequence: Chase ]      [ TaskPatrol ]
             /            \
    [ CheckPlayerInVision ] [ TaskChase ]

* **`Selector` (Priority OR):** Evaluates the high-priority pursuit branch first and falls back seamlessly to `TaskPatrol` when the player breaks line of sight.
* **`Sequence` (AND):** Runs `CheckPlayerInVision` (angle, range, and obstacle raycast check) and stores the player transform in the shared Blackboard before ticking `TaskChase`.
* **`TaskChase`:** Queries the custom A* solver every `0.25 s`, switching to direct continuous pursuit within `1.2 m` to prevent grid-cell edge hesitation during close-quarters capture.

---

## 5. Spatial Discretization & Custom A* Pathfinding

All navigation is implemented from first principles without Unity's `NavMesh` black-box:

* **Grid Discretization (`GridSystem.cs`):** Partitions the 30 x 30 m floor into 900 discrete `PathNode` cells (1.0 m node diameter). Walkability is baked at startup via `Physics.CheckSphere` against the `Obstacle` layer, enabling O(1) world-to-grid index conversion.
* **Informed Heuristic Search (`Pathfinding.cs`):** Computes optimal 8-directional paths using Open/Closed sets and the standard A* evaluation function `f(n) = g(n) + h(n)` (Hart, Nilsson and Raphael, 1968), paired with an Octile distance heuristic weighted at 10 (cardinal) and 14 (diagonal):
  `h(n) = 14 * min(dx, dy) + 10 * |dx - dy|`

---

## 6. Runtime Visualization, Animation & Procedural Audio

* **Runtime AI Visualization:** Toggleable via **`V`**, displaying real-time 3D vision cones and floating world-space state labels above both guards so AI transitions (`Patrol`, `Investigate`, `Chase`) can be observed directly in the compiled executable.
* **Character Animation (`GuardAnimator`):** Integrates rigged humanoid guard models (`Guard_Swat` and `Guard_Vanguard`) sourced from Mixamo (Adobe, 2026) driven by a shared `Speed` float parameter (`Idle` <-> `Walk` <-> `Run`) synchronized directly with AI state speeds.
* **Event-Driven Procedural Audio (`SoundManager.cs`):** Synthesizes 6 distinct sound effects at startup via `AudioClip.Create` and enveloped sine-wave sequences (keycard pickup, extraction unlock, FSM investigate ping, chase alert with cooldown, victory, and game over). Subscribes to C# events on `GameManager` to keep audio completely decoupled from gameplay logic.

---

## 7. Project Architecture (`Assets/Scripts/`)

    Assets/Scripts/
    ├── Enemy_BT/       # BTNode, Selector, Sequence, CheckPlayerInVision, TaskPatrol, TaskChase, EnemyBT
    ├── Enemy_FSM/      # EnemyFSM (Patrol, Investigate, Chase, vision + acoustic sensing)
    ├── Gameplay/       # Keycard, ExtractionZone, HUD, Capture, and Runtime AI visualization scripts
    ├── Managers/       # GameManager (event hub & mission state), SoundManager (procedural SFX)
    ├── Pathfinding/    # GridSystem, PathNode, Pathfinding (custom Octile A*)
    └── Player/         # PlayerController (first-person locomotion, crouching & dynamic noise radius)

---

## 8. Development Log & Agile Progression

Development followed an iterative, milestone-driven Agile workflow tracked through Git version control and task-based progression across the module's monitoring points:

| Date | Milestone / Focus | Key Deliverables & Technical Refinements |
| :--- | :--- | :--- |
| **2026-10-20 – 2026-10-24** | **MP1: Foundations & PEAS** | Repository initialization, formal PEAS framework definition, greybox stealth arena, initial navigation grid, UCS pathfinding prototype, and baseline Patrol/Chase FSM. |
| **2026-11-09 – 2026-11-10** | **MP2: Core AI & Custom A*** | Clean architectural rebuild in Unity 6; 30 x 30 `GridSystem` with Octile A* (`Pathfinding.cs`); full `EnemyFSM` with FOV raycast fan and acoustic investigation; modular Behaviour Tree (`EnemyBT`) with Blackboard; fixed close-quarters target loss within `1.2 m`. |
| **2026-11-29 – 2026-12-12** | **MP3: Gameplay Loop & HUD** | Implemented `GameManager` event architecture, rotating `Keycard` prefabs (4 placements), `ExtractionZone` state feedback, enemy capture triggers, HUD counters, and Victory / Game Over screens. |
| **2026-12-13** | **Runtime AI Visualization & QA** | Added runtime 3D vision cones, floating AI state labels, on-screen controls legend, input locking on end screens, and full English code/comment standardization. |
| **2026-12-14 – 2026-12-15** | **Polish, Animations, Audio & Build** | Integrated Mixamo rigged models (`Swat` & `Vanguard`) with `GuardAnimator`; resolved BT `Run` animation damping lag and crate grounding offsets; added event-driven procedural `SoundManager`; reorganized `Managers/` folder; compiled Windows `Intel 64-bit` Release executable. |

### Critical Reflection Summary (Gibbs' Reflective Cycle)
A full critical evaluation using Gibbs' (1988) Reflective Cycle is presented in `video.mp4`, examining key engineering decisions including replacing Unity's NavMesh with a custom A* grid, resolving close-quarters BT chase stuttering, and overcoming animation speed-damping latency caused by periodic A* re-pathing.

---

## 9. Declaration of Artificial Intelligence Use

In accordance with Birmingham City University's *AI Use Allowed with Conditions* policy for CMP6206:

* **Which AI tool was used:** Google Gemini.
* **Why generative AI was used:** To support independent learning, milestone planning, conceptual comprehension of game AI design patterns, and troubleshooting Unity 6 editor and cross-platform build workflows (e.g., Mixamo rig import configuration, Animator transition thresholds, and Windows release builds on macOS).
* **What it was used for:** Breaking down development milestones, reviewing theoretical trade-offs between Finite State Machines and Behaviour Trees, diagnosing runtime bugs (such as animation speed smoothing lag and collider grounding offsets), and verifying documentation structure and BCU Harvard referencing compliance.
* **Direct use of generated content:** No AI-generated source code or academic analysis was copied directly into this submission. All code, Unity scene setups, testing, and reflective analysis were implemented, verified, and authored by the student.
* **Intellectual ownership:** I confirm that this submission remains my own original work, I retain full intellectual ownership of all artefacts, and I can independently explain and defend every architectural and implementation decision during assessment or informal discussion.

---

## 10. References (BCU Harvard)

* Adobe (2026) *Mixamo 3D Characters and Animations*. Available at: https://www.mixamo.com/ (Accessed: 14 December 2026).
* Colledanchise, M. and Ögren, P. (2018) *Behavior Trees in Robotics and AI: An Introduction*. Boca Raton, FL: CRC Press.
* Gibbs, G. (1988) *Learning by Doing: A Guide to Teaching and Learning Methods*. Oxford: Further Education Unit, Oxford Polytechnic.
* Hart, P.E., Nilsson, N.J. and Raphael, B. (1968) 'A formal basis for the heuristic determination of minimum cost paths', *IEEE Transactions on Systems Science and Cybernetics*, 4(2), pp. 100–107.
* Millington, I. (2019) *AI for Games*. 3rd edn. Boca Raton, FL: CRC Press.
* Russell, S. and Norvig, P. (2021) *Artificial Intelligence: A Modern Approach*. 4th edn. Harlow: Pearson.
* Unity Technologies (2026) *Unity 6 Documentation*. Available at: https://docs.unity3d.com/Manual/index.html (Accessed: 15 December 2026).
