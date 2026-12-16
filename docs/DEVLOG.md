# VR-ConTrain Development Log

## 2026-11-05 — Forklift ride test (early Sprint 2/3 prototype)

### Built
- Ride test in `Assets/Scenes/SampleScene.unity`, built by the menu item `VRConTrain > Setup Ride Test Scene` (`RideTestSceneBuilder`): 200 m ground plane with a 2 m checker, one directional light, and the XR rig seated in the cab.
- `ForkliftController`: WheelCollider physics with front-wheel drive and rear-wheel steering. Top speed is 8 km/h forward and 5 km/h in reverse. The front wheels never steer.
- `SteeringWheelInteractable`: an XRI interactable that one or two hands can grab and turn, with a lock of ±360° (one full turn each way). Full lock gives 60° at the rear wheels.
- `ForkliftControls.inputactions` and `ControllerButtonInput`: right trigger accelerates, left trigger brakes, A shifts towards Forward, B shifts towards Reverse, right stick click recenters. Keyboard bindings (W/S, A/D, E/Q, R) are for Editor testing.
- `SeatedRigRecenter`: places the camera at the cab's eye point (0, 1.93, -0.30), measured from side and rear renders of the model.
- `ForkliftGearReadout`: a dashboard letter showing F, N or R, added so the driver can see the gear.
- `ForkliftDriveMath`: pure drive and steering calculations, with EditMode tests.

### Problems and fixes
| Problem | Cause | Fix |
|---|---|---|
| Steering wheel axis unknown | The wheel is tilted but its local axes follow the body | Fitted the axis from the mesh vertices with PCA: tilted exactly 22° from horizontal. Stored as a serialized axis |
| Rear wheels need to both steer and spin, but prefab children can't be reparented | The model is a prefab instance, so steering parents can't be inserted without unpacking it | The controller composes steer, rest rotation and spin into one local rotation |
| Scene builder stopped partway with `MissingReferenceException` | Adding `TextMeshPro` replaces the `Transform` with a `RectTransform`, destroying the saved reference | Add the component first and use its `rectTransform` |
| Hands could not hover the steering wheel | The near caster ignores triggers by default, and XRI removes trigger colliders when it collects an interactable's colliders automatically | Set the casters to `Collide` and register the grab collider in the wheel's `Awake` |
| Pushing the stick would re-enable teleport while seated | `ControllerInputActionManager` turns the teleport interactor back on | Disabled that component, `Locomotion`, the teleport interactors, far casting and the rig's `CharacterController` |

### Test results (Editor Play mode, no headset)
- EditMode: 20/20 passed (`ForkliftDriveMathTests`). Scripts compile with 0 errors and 0 warnings.
- Settling: all four wheels grounded, forklift level at y≈0.001, tyre meshes within 1 mm of the wheel colliders.
- Straight: exactly 8.0 km/h forward and 5.0 km/h in reverse.
- Full right lock, forward: rear wheels at -60°, yaw rate about +45°/s, root sliding sideways at about 1 m/s (tail swing), speed about 4.5 km/h, no tipping.
- Reverse with left lock: yaw rate +30°/s, correct for reversing.
- Brake: stopped from 8 km/h within 2 s. Accelerator in Neutral does not move the forklift.
- Wheel grab, simulated through XRI's real hover and select flow: no hover or grab from far away, hover on the rim, no jump on grab, 1:1 tracking past 180°, stops at the lock, turns back correctly, holds steer 0.250 with the hand still while driving, keeps its angle on release, two hands work together.
- Bindings: resolve on simulated Oculus Touch controllers (trigger 0.75 read as accelerator 0.75, A and B shift gears, readout updates).

### Not yet tested
- **Not yet run on a Quest 3 or through Quest Link.** Real controller tracking, seat position, reach, comfort and frame rate are unverified, so this feature does not yet meet the Definition of Done.

## 2026-11-09 — Mast levers (early Sprint 2/3 prototype)

### Built
- `CabLeverInteractable`: an XRI interactable for the three cab levers. Grab the knob (grip), then pull or push; each lever moves ±15° and springs back to center when released. Partial travel moves the mast proportionally, like a hydraulic valve, with a 10% dead zone.
- `MastController`: moves the mast and forks as kinematic transforms relative to their rest pose.
  - Lift: -0.55 m to +0.90 m from the modelled height, at 0.35 m/s (forks bottom out about 2 cm above the ground).
  - Tilt: 6° forward to 10° back, at 4°/s, hinged at front axle height under the mast.
  - Side-shift: ±0.10 m, at 0.10 m/s.
- Lever mapping:
  - Green (`Elevetor Raise`): pull lifts, push lowers.
  - Blue (`Elevator Tilt`): pull tilts back, push tilts forward.
  - Red (`Elevator Left/Right`): pull shifts the forks left, push shifts them right.
- `ForkliftMastMath` (pure: lever dead zone, rate integration with limits) with 15 EditMode test cases, plus `IForkliftLever`. `ForkliftInputRouter` passes the levers to the mast. `Setup Ride Test Scene` builds all of it.

### Problems and fixes
| Problem | Cause | Fix |
|---|---|---|
| Lever and mast pivots are at the model origin, not at the hinges | Pivots not set in Blender | Hinge and knob found from each lever's mesh (bottom and top vertices). The mast hinge is at front axle height under the mast. Rotation is applied around those points in code, so the model needs no change |
| A hand on the green knob grabbed the steering wheel, and a hand on the blue knob grabbed the red lever | XRI's default near sorting compares pivot positions. All three lever pivots are at the origin (a tie), and the wheel's pivot was nearest | The rig's near casters use `InteractableBased` sorting. Each lever reports its distance to its knob, and the wheel its distance to the nearest point on its rim (0.21 m, measured from the mesh) |
| The test runner froze the Editor | Running EditMode tests with a modified scene opens a modal save dialog | Saved the scene first, then ran the test methods directly |

### Test results (Editor Play mode, simulated hand through XRI hover and select, no headset)
- EditMode: 35/35 passed. Scripts compile with 0 errors and 0 warnings.
- Targeting: each knob is hovered by its own lever, and five points around the rim (including the side next to the levers) are all hovered by the wheel.
- Green: pull raised the forks 0.90 m and stopped at the limit; push lowered them to -0.55 m and stopped. Tilt and side-shift were unchanged.
- Blue: pull tilted the mast back to 10° (mast top towards the driver, fork tips up); push tilted it to -6° forward and stopped.
- Red: pull moved the forks 0.10 m to the driver's left; push moved them 0.10 m right.
- All levers: no jump on grab, the knob followed the hand and stopped at ±15°, the lever returned to center within 0.4 s of release, and the mast held still afterwards.
- Steering wheel after the change: a grab next to the levers took the wheel, a 90° turn gave steer 0.250, and the green lever did not move.

### Not yet tested
- **Not yet run on a Quest 3.** Reach to the knobs, grab feel and the lever speeds are unverified.

## 2026-11-09 — Warehouse environment (early Sprint 2/5 prototype)

### Built
- `WarehouseSceneBuilder` (menu `VRConTrain > Setup Warehouse Environment`, safe to rerun) builds the warehouse in `SampleScene` from Noy's `Warehouse Environment.blend` and `Warehouse Stuff.blend`.
- Prefabs in `Assets/_Project/Prefabs/Warehouse`:
  - `Rack`: static, with a mesh collider so boxes sit on the shelves.
  - `Box`: 30 kg rigidbody.
  - `Cone`: 3 kg rigidbody with a convex hull collider, so it tips over when hit.
  - `Floating Marker`: pivots on the arrow tip.
- Layout in the 46 × 46 m hall:
  - Storage half: 5 rows × 5 racks (one wall row and two back-to-back double rows) with 4.5 m aisles. 196 boxes fill about 60% of the shelf slots (fixed seed), with one drop-off slot left empty.
  - Staging area: 6 floor boxes plus one stacked box.
  - Driving half: the forklift spawns in a corner facing a straight cone lane (10 cones, 3.5 m wide), with a 5-cone slalom (5 m spacing) across the hall.
- Floating markers (Noy's choice for the arrows): bob and spin, pointing down at the end of the cone lane, a pick-up box in the staging area, and the empty rack slot (half size, to fit between the shelves). Script: `FloatingMarker` (new `VRConTrain.Training` assembly).
- Forklift: box colliders on the mast and the fork carriage (plate and 4 tines), so the forks no longer pass through walls, racks and loads. The ride builder no longer resets the forklift to the origin, and skips the test ground plane when the warehouse exists.

### Problems and fixes
| Problem | Cause | Fix |
|---|---|---|
| Unmodified copies of both models were already at the scene root, the building 10 cm off the floor and with no collision | Dragged in for reference | The builder removes loose instances of these two models and builds its own copies |
| A cone hit by the forks was launched 54 m, through the floor and out of the building | The model's floor and walls are single surfaces with no thickness. The tines pinned the cone against the floor, and the push-out correction shot it through | Solid 1 m blocks behind the floor and walls. Cones use continuous collision detection and a 2 m/s push-out cap |
| Racks and props have their pivots at the model origin | Laid out side by side in Blender | Each prefab offsets its mesh child so the pivot is at the base center (at the tip for the arrow), measured from the mesh |

### Test results (Editor Play mode, driver input set from script, no headset)
- Compiles with 0 errors and 0 warnings.
- Spawn: all 4 wheels grounded on the warehouse floor. All 196 shelf boxes are asleep after 8 s; the largest movement was under 2 mm and none fell.
- Cone lane: straight through at 8.0 km/h with 0 cones touched.
- Back wall at full throttle: the fork tips stopped at the wall face (z 22.97) and held for 2 s, with the forklift level.
- Cones hit at 8 km/h by the middle of the forks and by an outer tine: both knocked onto their side and pushed along. None left the hall or went below the floor.
- Forks driven into a rack: the tines entered the bottom bay and pushed 5 boxes back, then the forklift stopped with the mast at the rack face. No box fell.
- Scene totals: 282 renderers, about 57k triangles, 219 rigidbodies.

### Not yet tested
- **Not yet run on a Quest 3.** Frame rate with 219 rigidbodies and 282 renderers is unverified.
- The scene has exponential-squared fog (density 0.05) from before this work. It hides most of the hall beyond about 20 m. Left unchanged pending Noy's decision.

## 2026-11-10 — Walking, teleport, getting in and out (early Sprint 3 prototype)

### Built
- The player now starts **on foot** beside the driver's side of the forklift instead of in the seat. `Setup Ride Test Scene` moves the XR rig out of the seat and sets everything below up.
- On-foot controls (Noy's choices):
  - Room-scale walking with the headset, plus the left stick to walk at 2 m/s (head-relative, with strafe), using the starter rig's move provider.
  - Right stick: 45° snap turn; pull back for 180°.
  - Hold the right trigger to aim a teleport and release it to go. A cyan arc runs from the right hand and Noy's Floating Marker (0.6 scale) bobs over the landing spot. The arc turns red, and no marker shows, on slopes over 30°, surfaces more than 0.5 m above or below the feet (shelves, the forklift roof), or anywhere a 0.25 m × 1.8 m body doesn't fit. The player keeps their heading.
  - A gets in when the head is within 2.5 m of the seat. A billboard "Press A to get in" prompt shows over the cab while in range.
  - Left stick click gets out, only below 0.3 m/s. The driver is placed on the left side of the cab, or on the right or behind it if that side is blocked. "Stop the forklift before getting out" and "No room to get out here" show on a cab hint, as does "Click the left stick to get out" for 4 s after getting in.
- `ForkliftBoarding` switches modes. On foot, the body capsule, locomotion and teleporter are on, and the driver input and seat recenter are off. Seated, it's the other way round, and the rig rides on the seat anchor.
- `ForkliftInputRouter.DriverPresent`: with no driver, the forklift holds full brake and ignores the accelerator and mast levers, so the right trigger (teleport on foot) can't drive it.
- `TriggerTeleporter` (custom arc, XRI `TeleportationProvider` for the move) and `LocomotionMath` (pure: arc points, slope, step height, horizontal distance, exit speed), with 20 new EditMode test cases.
- New `Player` action map in `ForkliftControls.inputactions`: Teleport (right trigger, keyboard T), EnterForklift (A, keyboard F), ExitForklift (left stick click, keyboard F).
- Starter rig items turned off so no control has two jobs: Jump (bound to A), Climb, Grab Move, continuous turn, right-stick move, left-stick snap turn, the stick-forward teleport interactor and `ControllerInputActionManager`.

### Problems and fixes
| Problem | Cause | Fix |
|---|---|---|
| Trigger held but no teleport arc; A did nothing | `InputAction.WasPressedThisFrame()` was always false for the XR controller, while `IsPressed()` read correctly. The Input System processed the controller's events outside the frame's main input update | Both components find presses themselves by comparing `IsPressed()` with the previous frame. A trigger already held when the teleporter turns on must be released first |
| Getting out with a box beside the cab put the player on top of the box | The floor raycast hit the box top, and there was room to stand there | An exit spot must be walkable and within 0.3 m of the forklift's ground level |
| The seat recenter could pull an on-foot player into the cab | `SeatedRigRecenter` recentered at start, and disabling a component doesn't stop its coroutine | It starts disabled and is enabled only while seated, and the coroutine checks `enabled` before recentering |
| A or the trigger could do two things | The starter rig binds Jump to A, and the forklift uses A for shift-up and the trigger for the accelerator | Jump is off. The forklift map is enabled only while seated, and the teleporter only on foot. Pressing A to get in doesn't also shift gear |

### Test results (Editor Play mode, simulated XR controllers through the real Input System bindings, no headset)
- EditMode: 55/55 passed. Scripts compile with 0 errors and 0 new warnings.
- Start: on foot at forklift-space (-2.2, 0, -0.6) facing the cab, grounded, prompt showing, forklift braked.
- Left stick: back for 1 s moved exactly 2.00 m; strafe for 0.5 s moved 1.00 m, with height unchanged. Walking into the cab stopped at the chassis side (x = -0.98).
- Right stick: 90° → 135° → 90°.
- Teleport: aimed at the forklift, the arc was red with no marker, and releasing didn't move the player. Aimed at the floor, it was cyan with the marker, and the player landed 0.000 m from the target with the same heading. Spots under the chassis were rejected.
- A out of range did nothing. A in range: seated, eye error 0.000 m, locomotion and teleporter off, gear unchanged (Neutral), exit hint showing. A again while seated: Neutral → Forward.
- Driving at 2.14 m/s: no arc, and the camera stayed on the seat. An exit attempt was refused with the stop hint. After braking to 0, the exit put the player at (-1.30, 0, -0.60) on the floor.
- Left side blocked: got out at (1.30, 0, -0.60). Left, right and back blocked: stayed seated with "No room to get out here".
- On foot, holding the trigger for 1.5 s moved the forklift 0.000 m. Getting back in worked.

### Not yet tested
- **Not yet run on a Quest 3.** Room-scale walking, the real tracking-origin height, how far the arc reaches, comfort, and whether `IsPressed` presses feel right on device are unverified.
- Physical walking with the headset can still pass through walls and the forklift; only stick movement and teleport respect the body capsule.

## 2026-11-24 — Pallet (early Sprint 5 prototype)

### Built
- Noy's pallet model (`Assets/Art/Pallete.fbx`), made into `Assets/_Project/Prefabs/Warehouse/Pallet.prefab` by `WarehouseSceneBuilder`: a 60 kg rigidbody with its pivot at the bottom center.
- Collision is five box colliders measured from the mesh: the bottom boards, the top boards and three stringers. The two fork pockets stay open (0.86 m wide, 0.117 m high, 0.037 m off the floor). A moving rigidbody can't use the pallet's concave mesh.
- New menu `VRConTrain > Add Pallet Load` adds a pallet with one box on it at (-14, 2), straight ahead of the forklift past the end of the cone lane, with the pockets facing the forklift. It changes nothing else in the scene. Running it again puts the load back where it started. `Setup Warehouse Environment` also builds it.
- `MastController._minLift` changed from -0.55 to -0.51 m, so the fully lowered tines line up with the pockets of a pallet on the floor.

### Problems and fixes
| Problem | Cause | Fix |
|---|---|---|
| The FBX's only object became the model's root, so the prefab helper couldn't treat it as a part | Unity makes a single-object FBX its own root | The builder wraps the model in an empty parent first, keeping its import scale, rotation and offset |
| Loads looked like they shook on the forks while driving (found by Noy in testing) | Only visual: the forklift's rigidbody is interpolated and the loads' weren't, so they were drawn in 50 Hz steps against it. In physics the pallet moved less than 1 mm on the forks while driving | Boxes and the pallet now use `RigidbodyInterpolation.Interpolate` |
| Forks lowered all the way hit the pallet's bottom boards and pushed it away | The lowest tine position (2 cm off the floor) was below the pockets | Lowest lift is now -0.51 m, so the tines stop about 6 cm off the floor (Noy's decision) |

### Test results
Noy checked in the Editor that the forks enter the pockets and that the pallet can be lifted and carried using physics alone (commit "Dah boleh guna pallete").

Measured in Editor Play mode, with driver input set from script, no headset, at about 900 fps. The load is the 60 kg pallet with the 30 kg box on it.

| Test | Result |
|---|---|
| Lift, centered | Tines went in without moving the pallet. Pallet and box rose 0.47 m together, at most 0.13° off level, and held still for 5 s |
| Full height | Held with the pallet's base at 1.36 m. Over the full lift and lower, the pallet crept about 3 cm forward on the forks |
| Tilt back 5°, reverse 4 m at 1 m/s, level, set down, back out | The box didn't move on the pallet, and backing out dragged the pallet 0.000 m |
| Full reverse (5 km/h), then full brake, load low, no tilt | Neither the pallet nor the box moved |
| Forward at 8 km/h, then hard brake, tilted back 4° | The pallet slid 1 mm |
| Forks fully lowered, old limit (-0.55 m) | Failed: the tines hit the bottom boards and pushed the pallet about 1.4 m |
| Forks fully lowered, new limit (-0.51 m) | The tines went in without moving the pallet, and the full lift, carry, set down and back out cycle worked |
| 3 cm off center | Failed: an inner tine hit the center stringer and pushed the pallet about 1.4 m. Lifting then tipped it up to 10° and it dropped back |

Largest frame-to-frame shake of the pallet against the forks, as drawn:

| Phase | Before interpolation | After |
|---|---|---|
| Driving and gentle weaving, up to 8 km/h | 48 mm | 0.04 mm |
| Lifting while parked | 7.3 mm | 0.9 mm |

EditMode: 55/55 passed.

### Not yet tested
- **Not yet run on a Quest 3**, and the measured runs didn't use the real cab levers or steering wheel.
- Tight turns with the load (only gentle weaving was tested) and stacking on racks.
- `LoadAttachment` (attach the load to the carriage, flag a dropped load, §6.4) is on hold for now.

## 2026-12-09 — Start-up main menu (early Sprint 1, work in progress)

### Built
- `SampleScene` (the warehouse with the forklift) is now treated as the **Assessment** module for the time being.
- `SceneLoadButton` (new `VRConTrain.UI` assembly): loads a scene by name in place of the current one, ignoring repeat clicks while it loads. It's a stopgap until `SceneLoader` (additive loading with a fade, §6.1) and the Bootstrap scene exist.
- `MainMenuSceneBuilder`, menu `VRConTrain > Create Main Menu Scene`: creates `Assets/_Project/Scenes/MainMenu.unity` with:
  - the starter XR rig, a floor, a directional light, and an EventSystem with `XRUIInputModule`;
  - a world-space canvas (`TrackedDeviceGraphicRaycaster`, 0.8 × 0.9 m, 1.5 m ahead at a height of 1.5 m) with the title "VR-ConTrain" and four buttons: Profile, Training Modules, Pre-Inspection Module and Assessment.
- **Assessment** loads `SampleScene`. The other three buttons have no OnClick yet, so their features can be added later.
- The builder makes MainMenu the first scene in the build (so the Quest app starts on it), with SampleScene second. It asks before replacing an existing MainMenu scene.
- `VRConTrain.Editor.asmdef` now references `VRConTrain.UI` and `UnityEngine.UI`.

### Not yet tested
- Compiles with 0 errors and 0 warnings: `VRConTrain.UI.dll` and `VRConTrain.Editor.dll` were rebuilt with nothing in Editor.log. **The menu item hasn't been run, so the scene doesn't exist yet.**
- Next on the desktop:
  1. Run the menu item.
  2. In Play mode through Quest Link, point at Assessment and pull the trigger; SampleScene should load.
  3. Build to the Quest and check that the app starts on the menu.

### Known limits
- No way back to the menu from SampleScene yet.
- No fade, so the view freezes briefly while the scene changes.
- The Trainee Profile features (§3.1) aren't started: `SessionManager`, `IDataService` and trainee CRUD.

## 2026-12-10 — Main menu scene created (early Sprint 1, work in progress)

### Built
- Ran `VRConTrain > Create Main Menu Scene`: `Assets/_Project/Scenes/MainMenu.unity` now exists and is the first scene in the build, with `SampleScene` second.

### Test results (Editor Play mode, no headset)
- A ray from hand height to the middle of each of the four buttons hits that button.
- Clicking Assessment (click sent from script) loads `SampleScene`, with the forklift and one XR rig. No console errors.
- Both controllers' pointers have far casting and UI interaction turned on.
- Noy tested the menu on the Quest 3 and it works.

## 2026-12-10 — Trainee profile and restyled menu (Sprint 1)

### Built
- `MainMenuUI.prefab` (`Assets/_Project/Prefabs/UI/`), made from Noy's Figma pictures in `Reference Pics/`: the main menu, trainee picker, new-trainee form and profile page. It's 1294 × 992 px, twice the Figma size, and 1 px = 1 mm in VR. Text is Inter (a Google font), already in the project from the VR template.
- Not in the Figma pictures, so added to make it usable: the new-trainee form, and the Back, New Trainee and Create buttons.
- The blueprint background (`Blueprint.png`) was rebuilt from the uncovered parts of the pictures. About 14% was hidden behind buttons and text in all of them, so it's filled in from its surroundings.
- `IDataService` and `JsonDataService` (new `VRConTrain.Data` assembly): trainees are saved in `trainees.json` on the device. A damaged file is kept as a copy instead of being overwritten.
- `SessionManager.CurrentTrainee` (new `VRConTrain.Core` assembly): the trainee who is logged in, kept across scenes.
- `TraineeProfileUI` and `TraineeCard` (new `VRConTrain.Profile` assembly): switch screens, list, create and open trainees. `ButtonHighlight` does the blue/yellow hover look.
- Imported XRI's Spatial Keyboard sample for typing.
- `MainMenuSceneBuilder` now just places the prefab, so hand edits to the prefab are kept when the scene is rebuilt.
- `Trainee` has three fields beyond §5, taken from the design: date of birth, site and role.

### Problems and fixes
- The first Play mode test failed with null references. Cause: a script changed just beforehand, so Unity reloaded scripts during Play. Recompiling first fixed it.

### Test results (Editor Play mode, no headset)
- Rays from hand height hit every menu button; hover turns the button blue with yellow text.
- Full flow passed: Profile → New Trainee → typed an ID and a name on the VR keyboard with rays → Create → profile shows both → Back → the card is listed. Create without a name shows "Enter a name first."
- With 7 trainees the list scrolls, and the last card opens the right profile. All 7 were still there after restarting Play mode.
- Assessment still loads `SampleScene`, and the trainee stays logged in.
- EditMode tests: 59/59 passed, 4 of them new (`JsonDataServiceTests`).
- **Not tested on the Quest 3.** Android Build Support isn't installed on this PC, so an Android build wasn't tried.

### Known limits
- The profile's results panel is fixed text ("None yet") until report cards exist. Photos are grey placeholders.
- Not built yet: history, deleting a profile, settings (§3.1), and a PIN (planned for later).
- Assessment can still be started without choosing a trainee (§3.1 says it shouldn't).

## 2026-12-14 — Training level template (Sprint 4 setup)

### Built
- Noy chose **one scene per training level**, each laid out by hand with Noy's models. This replaces the single `30_TrainingYard` scene in CLAUDE.md §6.1.
- `Assets/_Project/Prefabs/Forklift + Player.prefab` holds the configured forklift and the XR rig. Its pivot is on the forklift, so placing the prefab places the forklift, with the player standing beside it.
  - It was made from SampleScene's forklift and rig. SampleScene now uses the prefab at the same spot, (-14, 0, -17).
  - All project script references (boarding → rig, seat recenter → rig, input, mast, levers) are kept inside the prefab; none were empty after saving.
- `Assets/_Project/Scenes/Training/_TrainingTemplate.unity` holds a directional light, a 50 × 50 m floor (the checker `Ground` material), an XR Interaction Manager and the prefab at the origin. New levels are copies of it (Ctrl+D), named e.g. `30_L1_CabControls`.

### Problems
| Problem | Cause | Status |
|---|---|---|
| Noy's `Forklift.fbx` has scale 100 on each part, with the meshes and child positions 100× smaller | Blender's default FBX export (Apply Scalings: All Local) | It looks right, but the mast lift speed and lever hinge points are in the parent's units, so they would be 100× off. A re-export with Unity's own `.blend` settings (`apply_scale_options='FBX_SCALE_ALL'`) gives scale 1. `Forklift.fbx` was re-exported that way from `Forklift.blend`; it gets reimported when the Editor next opens. The prefab still uses `Forklift.blend` |
| The Editor crashed (heap corruption, 0xc0000374) on entering Play mode in the template | It came right after `DllNotFoundException: UnityOpenXR` in `OpenXRLoaderBase.Initialize`, with the active build target set to Android. Not investigated further | Both scenes were saved before Play. Not reproduced |

### Not yet tested
- No Play-mode or headset run of the template or of SampleScene with the prefab, because of the crash above.

## 2026-12-14 — One scene for the modules: first two training areas (Sprint 4 setup)

### Built
- Noy decided to put the modules in **one scene** instead of one scene per level. Each module gets its own warehouse and forklift, far from the others, and only the chosen one is switched on. This replaces the per-level scenes above (`_TrainingTemplate.unity` is no longer needed).
- `Warehouse Building.prefab` (`Prefabs/Warehouse/`): the empty warehouse shell from SampleScene, with its mesh collider and the solid blocks behind the floor and walls. No racks, boxes or cones.
- Two area prefabs in `Prefabs/Training/`, each holding the warehouse shell and `Forklift + Player`, with the forklift at (-14, 0, -17) like SampleScene:
  - `Training - Steering Controls`
  - `Training - Mast Controls`
- `Assets/_Project/Scenes/Modules.unity`, copied from Noy's template (light and XR Interaction Manager): Steering at the origin and switched on; Mast at x = 100 and switched off. Not in the build yet, as no menu button leads to it.
- Built with a one-off Editor script; nothing in SampleScene changed.

### Test results (Editor Play mode, Windows build target, no headset)
- Start: one camera (Steering's rig), forklift on all 4 wheels and level, XRI input and the ForkliftControls `Player` map on. No errors.
- Switching areas while playing (Steering off, then Mast on): Mast's camera took over, its forklift was on all 4 wheels and level, and the same input maps were on. No errors.
- No crash entering Play mode. The only warnings were the usual OpenXR audio-driver ones with no headset.

### Not yet tested
- On the Quest 3 or through Quest Link. Getting in and driving after an area switch wasn't tried, only that everything switched on.
- No menu button or script switches areas yet; that was done from a test script.

## 2026-12-14 — Training picker and back to menu (Sprint 4 setup)

### Built
- Main menu → **Training Modules** now opens a temporary picker screen in `MainMenuUI.prefab` (Training Picker): Steering Controls, Mast Controls and Back, in the menu's button style. Noy will design the real screen.
- `SceneLoadButton` has a new `_moduleArea` field. The picker buttons load `Modules` and set `SessionManager.ModuleArea` to the chosen area.
- `ModuleAreaSwitcher` (Core), on the new `Module Area Switcher` object in `Modules.unity`: on load it switches on the chosen area (the first if none was chosen) and switches the others off first.
- `Back To Menu Panel.prefab` (Prefabs/UI): a small blueprint panel with a **Back to Main Menu** button, in both training areas, about 0.5 m front-left of where the player starts, tilted like a lectern. The forklift player's far pointer is off (the right trigger aims the teleport), so it's pressed by touching it with the controller (poke).
- `Modules.unity` added to the build scenes, after MainMenu and SampleScene.

### Problems and fixes
| Problem | Cause | Fix |
|---|---|---|
| Noy's test: the Steering Controls and Mast Controls buttons did nothing | The script added `Modules.unity` to the build scenes only in the open Editor's memory. Unity hadn't written `ProjectSettings/EditorBuildSettings.asset` yet, so the commit didn't include it, and anywhere else the scene couldn't be loaded. The Play-mode test ran in that same Editor, so it passed | Saved with `AssetDatabase.SaveAssets()`; the file now lists MainMenu, SampleScene and Modules. Scripts that change project settings must save them and check the file on disk |
| Warning "multiple active and enabled XR Interaction Manager components" after loading Modules from the menu | XRI creates its own manager in the menu and keeps it across scenes; Modules has its own too | Checked that every hand, the steering wheel and the levers all use the same (kept) manager, so grabbing still works. The scene's manager just sits unused. Left as is |

### Test results (Editor Play mode, Windows build target, no headset)
- Clicks sent along rays, like the earlier menu tests: Training Modules opens the picker, Back returns to the main menu.
- Mast Controls → Modules loaded with only the mast area on, its camera active, forklift on all 4 wheels, XRI input and the forklift `Player` controls on. The back panel button (clicked along a ray from the head) returned to the main menu. Steering Controls then opened only the steering area, and its back button worked too.
- EditMode tests: 59/59 passed.

### Not yet tested
- Pressing the back panel by touch (poke). The controllers aren't tracked without a headset, so their poke interactors are off in the Editor.
- On the Quest 3 or through Quest Link.

## 2026-12-15 — Steering module: cones-hit scoreboard (Sprint 4)

### Built
- Noy laid out the steering course: 80 cones, racks and a floating marker in `Modules.unity`.
- A scoreboard fixed to the left controller shows "2/80 cones hit". It starts hidden; **X** on the left controller (keyboard X in the Editor) shows it, and X again hides it. Only the steering area has it.
- `TrainingCone` (Training), on `Cone.prefab`: remembers whether the forklift touched the cone. Each cone counts once. A cone knocked by another cone, or touched on foot, doesn't count.
- `ConeScoreboard` (Training), on the new `Prefabs/Training/Scoreboard.prefab`: counts the cones inside its own module area when the module starts, so the total follows the layout and other modules' cones are ignored.
- New `ToggleScoreboard` action in the `Player` map of `ForkliftControls.inputactions`.
- The 80 cones were loose in the scene, so they moved (same positions) into `Training - Steering Controls/Cones`. New cones must go there to be counted.
- The board is Noy's clipboard model (`Prefabs/Training/Clipboard.fbx`), scaled to 0.35 in `Scoreboard.prefab` because the model is 55 × 86 cm; in the hand it is about 19 × 30 cm. The text sits on the paper. To adjust its place on the hand, move `Board` in that prefab.

### Test results (Editor Play mode, Windows build target, simulated Quest controllers, no headset)
- Hidden at the start with 0 cones hit after the cones settled. Left X showed "0/80 cones hit", left X again hid it, and right A did nothing to it. Also worked while seated. The left hand had to be switched on by the test, as it stays off without a tracked controller.
- Forklift pushed along the first row: 3 cones touched, "3/80". Sideways into Cone (22): counted.
- One cone thrown into another: the second one moved, neither counted.
- An extra cone in the mast area left the total at 80; an extra one in the steering area made it 81.
- The text is readable from the driver's seat in a rendered picture.
- EditMode tests: 59/59 passed.

### Not yet tested
- On the Quest 3 or through Quest Link: the board's position and tilt on the real hand, and whether it blocks the view while steering.

## 2026-12-15 — First Quest 3 build (Sprint 4)

### Done
- Installed Android Build Support (with OpenJDK, SDK and NDK) on the desktop PC, which could only build for Windows before.
- Switched the project to the **Meta Quest** platform in Build Profiles. Plain Android is mainly for phones, and Android XR is for Google's headsets.
- Turned off the Android XR feature in OpenXR's Android tab. It was on together with Meta Quest, and the Quest doesn't need it.
- Noy built and ran the app on the Quest 3 over USB.

### Problems and fixes
| Problem | Cause | Fix |
|---|---|---|
| Unity didn't list the headset under Run Device, even after Refresh | USB debugging was off on the headset. Windows saw the Quest 3, but it only offered its Quest Link connection, so adb listed no devices | Turned on Developer Mode and USB debugging, then accepted this PC in the headset. adb then listed the Quest 3 |

### Test results
- Build succeeded in 5 min 21 s with 0 errors. `Builds/Training.apk` is 66 MB and holds MainMenu, SampleScene and Modules.
- 2 warnings, both optional suggestions from Unity: Thin Link Time Optimization (a possible CPU speed-up) and full debug symbols (for readable crash reports).
- Noy ran it on the Quest 3 and reports that it works.

### Not yet recorded
- Which features were tried in the headset, and the frame rate (the target is at least 72 fps, §6.5). The "Not yet tested" lists in earlier entries stay open until each item is checked.

## 2026-12-16 — Mast level scoring (Sprint 4)

### Built
- Noy designed the mast level in `Training - Mast Controls`: move 3 pallets with boxes onto 3 blue arrows (a floor bay inside cones, the middle shelf of a rack, the top of a stack) without hitting the 21 cones.
- `Double Rack.prefab`: two racks back to back, because the 2 × 2 m pallet doesn't fit on one.
- The steering level's clipboard is now in the mast level too (X on the left controller). It shows "0/3 pallets placed" and "0/21 cones hit". `ConeScoreboard` was renamed `TrainingScoreboard`; it adds the pallet lines only when its module has pallet targets, so steering looks the same as before.
- `PalletTarget` (Training), on each of the 3 arrows: filled while a pallet stands still within 0.6 m of the arrow, on the arrow's surface, with all the boxes it started with. Any loaded pallet can fill any arrow. The count goes down again if the pallet is moved or loses a box.
- `TrainingPallet` (Training), on `Pallet.prefab`: remembers the boxes it started with.
- `TrainingCone` now also counts a cone hit by a pallet, since a carried pallet is wider than the forklift.
- The 12 racks and the marker of the steering level moved inside `Training - Steering Controls`, so they switch off with it.

### Test results (Editor Play mode, Android build target, simulated left controller, no headset)
- Start: clipboard hidden; X shows 0/3 and 0/21.
- Loaded pallets placed by script on the rack, floor and stack arrows: 1/3, 2/3, 3/3. One box taken off: back to 2/3; box back on: 3/3. Pallet 3 m away from its arrow: not counted.
- Pallet pushed into a cone: 1/21.
- EditMode tests: 59/59 passed.

Reach, with the forks taking `Pallet (1)` (4 boxes) off the middle shelf at 1.376 m. The limit was changed only during the test:

| Lift limit | Result |
|---|---|
| 0.90 m (current), tilt 5° | Full lift raised the pallet 0 cm. Tilting got it off the shelf, but a box fell |
| 0.95 m, tilt 2° | Raised 3.8 cm, came out with 4/4 boxes |
| 1.00 m, no tilt | Raised 8.8 cm, came out with 4/4 boxes |
| 1.00 m, tilt 2° | Came out, but a box fell |
| 1.05 m, tilt 3° | Raised 13.8 cm; the load caught and the pallet stayed behind |

### Open
- The lift limit (0.90 m) and `Pallet (2)` on the top shelf (2.64 m), which no limit near this one can reach.
- `Pallet (6)`'s upper pallet is only a mesh without colliders, so the 4 boxes on it drop 20 cm when the level starts.
- Not tested: driving the whole mission, and anything on the Quest 3.
