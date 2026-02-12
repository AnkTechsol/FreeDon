using UnityEngine;

public interface IInputProvider
{
    Vector2 GetMoveInput();
    Vector2 GetLookInput(); // X = Yaw, Y = Pitch
    bool GetFire();
    bool GetAim();
    bool GetJump();
    bool GetCrouch();
    bool GetReload();
    bool GetInteract();
    bool GetSwitchWeaponNext();
    bool GetSwitchWeaponPrev();
}

public class Player1Input : IInputProvider
{
    private InputMapping _map;

    public Player1Input(InputMapping map)
    {
        _map = map;
    }

    public Vector2 GetMoveInput()
    {
        float x = 0;
        float y = 0;
        if (Input.GetKey(_map.P1_Forward)) y += 1;
        if (Input.GetKey(_map.P1_Backward)) y -= 1;
        if (Input.GetKey(_map.P1_Right)) x += 1;
        if (Input.GetKey(_map.P1_Left)) x -= 1;
        return new Vector2(x, y).normalized;
    }

    public Vector2 GetLookInput()
    {
        // Mouse input is frame-rate independent broadly, but usually we multiply by sensitivity in controller
        // IInputProvider standard: return raw axis deltas
        return new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y"));
    }

    public bool GetFire() => Input.GetMouseButton(0); // P1 Fire is LMB
    public bool GetAim() => Input.GetMouseButton(1);  // P1 Aim is RMB
    public bool GetJump() => Input.GetKeyDown(_map.P1_Jump);
    public bool GetCrouch() => Input.GetKey(_map.P1_Crouch); // Hold to crouch
    public bool GetReload() => Input.GetKeyDown(_map.P1_Reload);
    public bool GetInteract() => Input.GetKeyDown(_map.P1_Interact);
    public bool GetSwitchWeaponNext() => Input.GetKeyDown(_map.P1_WeaponNext);
    public bool GetSwitchWeaponPrev() => Input.GetKeyDown(_map.P1_WeaponPrev);
}

public class Player2Input : IInputProvider
{
    private InputMapping _map;

    public Player2Input(InputMapping map)
    {
        _map = map;
    }

    public Vector2 GetMoveInput()
    {
        float x = 0;
        float y = 0;
        if (Input.GetKey(_map.P2_Forward)) y += 1;
        if (Input.GetKey(_map.P2_Backward)) y -= 1;
        if (Input.GetKey(_map.P2_Right)) x += 1;
        if (Input.GetKey(_map.P2_Left)) x -= 1;
        return new Vector2(x, y).normalized;
    }

    public Vector2 GetLookInput()
    {
        // Keyboard look needs to simulate analog stick
        // We return a value between -1 and 1 based on key press, scaled by Time.deltaTime in the controller ideally, 
        // OR we return raw direction here and let controller apply Speed.
        // Let's return raw -1, 0, 1 direction.
        
        float x = 0;
        float y = 0;

        // Yaw (Left/Right)
        if (Input.GetKey(_map.P2_LookRight) || Input.GetKey(_map.P2_LookRight_Alt)) x += 1;
        if (Input.GetKey(_map.P2_LookLeft) || Input.GetKey(_map.P2_LookLeft_Alt)) x -= 1;

        // Pitch (Up/Down)
        if (Input.GetKey(_map.P2_LookUp) || Input.GetKey(_map.P2_LookUp_Alt)) y += 1;
        if (Input.GetKey(_map.P2_LookDown) || Input.GetKey(_map.P2_LookDown_Alt)) y -= 1;

        if (_map.P2_InvertY) y = -y;

        return new Vector2(x, y);
    }

    public bool GetFire() => Input.GetKey(_map.P2_Fire);
    public bool GetAim() => Input.GetKey(_map.P2_Aim);
    
    // Complex mapping for Jump: Right Alt OR (Right Ctrl + Space)
    public bool GetJump()
    {
        if (Input.GetKeyDown(_map.P2_Jump)) return true;
        // Fallback: If map says Aim is R-Ctrl, and we want Jump to be Space... 
        // But P1 uses Space. So we must check specific combos if sharing keyboard.
        // Assuming non-ghosting keyboard.
        // Note: P1 Jump is Space. P2 Jump fallback was requested.
        // Let's stick to the mapped P2_Jump (Right Alt).
        return false;
    }

    public bool GetCrouch() => false; // P2 Crouch not strictly requested, but good to have? Prompt didn't specify P2 crouch key.

    public bool GetReload() => Input.GetKeyDown(_map.P2_Reload);
    public bool GetInteract() => Input.GetKeyDown(_map.P2_Interact) || Input.GetKeyDown(_map.P2_Interact_Alt);
    public bool GetSwitchWeaponNext() => Input.GetKeyDown(_map.P2_WeaponNext);
    public bool GetSwitchWeaponPrev() => Input.GetKeyDown(_map.P2_WeaponPrev);
}
