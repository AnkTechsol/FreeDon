# Unity Local 2-Player FPS - Setup Guide

This project implements a local split-screen FPS with one player on Mouse/Keyboard and the second on Keyboard only.

## 1. Project Setup
1. Open Unity (2021.3+ recommended).
2. Create a new 3D project.
3. Import the contents of `Assets/` into your project folder.
4. Ensure you have the `TextMeshPro` package installed (Unity should prompt you).

## 2. Layers and Tags
1. Go to **Edit > Project Settings > Tags and Layers**.
2. Add a Tag: `Player`.
3. Add a Layer: `Player` (Index 6) and `Ground` (Index 7).
4. Assign the `Player` layer to your player objects (and children).

## 3. Prefab Creation
### Player Prefab
1. Create a Capsule (Height 2, Radius 0.5).
2. Reset transform to (0,0,0).
3. Add `CharacterController` component.
4. Add `PlayerController.cs` script.
   - Set `PlayerID` to 1 (for P1 prefab) or 2 (for P2 prefab).
   - Set `AimAssistStrength`: 0 for P1, 0.5 for P2.
5. Create an Empty Child named `CameraHolder` at (0, 1.6, 0).
6. Create a Camera as a child of `CameraHolder`.
   - Remove `AudioListener` from P2's camera (Unity only wants one).
   - Assign this Camera to the `Player Camera` field in `PlayerController`.
7. Create an Empty Child named `WeaponHolder` under the Camera.
   - Assign this to `Weapon Holder` in `PlayerController`.
8. Tag the root object as `Player` and set Layer to `Player` (recursive).
9. Save as `PlayerP1.prefab` and `PlayerP2.prefab` (make sure IDs are correct).

### Weapon Prefabs
1. Create a Cube (scale 0.2, 0.2, 0.8) for a gun body.
2. Add `WeaponPistol.cs` (or SMG/Rifle/Shotgun).
3. Assign `Barrel Tip` to a child transform at the end of the gun.
4. Set `Target Layer` to `Player`.
5. Save as `Weapon_Pistol.prefab`, etc.
6. **Important**: Assign these prefabs to the `PlayerController`'s `Weapons` list in the inspector if you want them to start with weapons.

### Weapon Pickups
1. Create an Empty GameObject `Pickup_Pistol`.
2. Add a Box Collider (IsTrigger = True).
3. Add `WeaponPickup.cs`.
4. Assign `Weapon_Pistol.prefab` to the script.
5. Add a visual child (e.g., the gun model) so players can see it.

## 4. Scene Setup
1. Create a Plane for the ground (Scale 10, 1, 10). Set Layer to `Ground`.
2. Create walls around the arena.
3. Create an Empty GameObject `GameManager`.
   - Add `GameManager.cs`.
   - Create 4 Empty Children named `SpawnPoint_1` to `4` in different corners. Assign them to `Spawn Points`.
   - Assign `PlayerP1` and `PlayerP2` references after dragging them into the scene (see below).
4. Create an Empty GameObject `SplitScreenManager`.
   - Add `SplitScreenSetup.cs`.
   - Assign `GameManager` reference.
   - Configure `InputMapping` values if needed.
5. Create a Canvas `HUD`.
   - Add `UIManager.cs`.
   - **P1 Panel**: Create a Panel (Anchor Top Half). Add Slider (Health), Text (Score/Ammo). Assign to `UIManager` P1 fields.
   - **P2 Panel**: Create a Panel (Anchor Bottom Half). Add Slider, Text. Assign to `UIManager` P2 fields.
   - Assign `UIManager` to the static Instance in Awake (already handled).

## 5. Running the Game
1. Drag `PlayerP1` and `PlayerP2` prefabs into the scene.
2. Assign these specific scene instances to the `GameManager`'s `Player1` and `Player2` fields.
3. Assign the same instances to their scripts if needed (Script auto-initializes inputs).
4. Press Play.
   - Mouse will lock.
   - P1 moves with WASD, Shoots with Click.
   - P2 moves with Arrows, Shoots with Right Shift, Looks with I/J/K/L.

## 6. Testing
- If P2 keyboard look is too choppy, adjust `KeyboardLookRate` in `PlayerController` or input settings.
- If Aim Assist is too strong/weak, adjust `AimAssistStrength` on P2.

## Note on Inputs
- Ensure your OS doesn't capture key combinations (like Ctrl+Arrows on Mac) for system shortcuts.
- If using Unity Input System package, you would need to replace `Input.GetKey` with `Keyboard.current.wKey.isPressed`, etc. This project uses the legacy `Input` class for maximum compatibility and simplicity as requested.
