using UnityEngine;

[System.Serializable]
public class InputMapping
{
    [Header("Player 1 (Mouse + Keyboard)")]
    public KeyCode P1_Forward = KeyCode.W;
    public KeyCode P1_Backward = KeyCode.S;
    public KeyCode P1_Left = KeyCode.A;
    public KeyCode P1_Right = KeyCode.D;
    public KeyCode P1_Jump = KeyCode.Space;
    public KeyCode P1_Crouch = KeyCode.LeftControl;
    public KeyCode P1_Fire = KeyCode.Mouse0; // Logic handles this via Input.GetMouseButton
    public KeyCode P1_Aim = KeyCode.Mouse1;  // Logic handles this via Input.GetMouseButton
    public KeyCode P1_Reload = KeyCode.R;
    public KeyCode P1_Interact = KeyCode.F;
    public KeyCode P1_WeaponPrev = KeyCode.Q;
    public KeyCode P1_WeaponNext = KeyCode.E;

    [Header("Player 2 (Keyboard Only)")]
    public KeyCode P2_Forward = KeyCode.UpArrow;
    public KeyCode P2_Backward = KeyCode.DownArrow;
    public KeyCode P2_Left = KeyCode.LeftArrow;
    public KeyCode P2_Right = KeyCode.RightArrow;
    
    // Look keys
    public KeyCode P2_LookUp = KeyCode.I;
    public KeyCode P2_LookDown = KeyCode.K;
    public KeyCode P2_LookLeft = KeyCode.J;
    public KeyCode P2_LookRight = KeyCode.L;

    // Numpad fallbacks for Look
    public KeyCode P2_LookUp_Alt = KeyCode.Keypad8;
    public KeyCode P2_LookDown_Alt = KeyCode.Keypad5;
    public KeyCode P2_LookLeft_Alt = KeyCode.Keypad4;
    public KeyCode P2_LookRight_Alt = KeyCode.Keypad6;

    public KeyCode P2_Fire = KeyCode.RightShift;
    public KeyCode P2_Aim = KeyCode.RightControl;
    public KeyCode P2_Jump = KeyCode.RightAlt; // Primary Jump
    public KeyCode P2_Jump_Alt = KeyCode.RightControl; // Fallback combo handled in provider
    public KeyCode P2_Reload = KeyCode.RightAlt; // Note: Conflict with Jump if not careful, user req said Right Alt for reload?
    // Correction based on prompt: 
    // Reload: Right Alt
    // Jump: Right Alt (double-mapped) -> Use Right Command/Apple or just generic "Jump" logic
    
    public KeyCode P2_Interact = KeyCode.Return;
    public KeyCode P2_Interact_Alt = KeyCode.N;
    public KeyCode P2_WeaponPrev = KeyCode.M;
    public KeyCode P2_WeaponNext = KeyCode.Comma;

    [Header("Settings")]
    public float P2_LookSensitivityX = 120f; // Degrees per second
    public float P2_LookSensitivityY = 120f;
    public bool P2_InvertY = false;
}
