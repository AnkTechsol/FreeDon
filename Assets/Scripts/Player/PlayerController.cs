using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Player ID")]
    public int PlayerID = 1; // 1 or 2

    [Header("Movement")]
    public float MoveSpeed = 6.0f;
    public float JumpHeight = 1.5f;
    public float Gravity = -9.81f;
    public float CrouchSpeedMultiplier = 0.5f;

    [Header("Look")]
    public Camera PlayerCamera;
    public float MouseSensitivity = 2.0f;
    public float KeyboardLookRate = 120.0f; // Degrees per second
    public float LookXLimit = 85.0f;

    [Header("Stats")]
    public float MaxHealth = 100f;
    public float CurrentHealth;
    public bool IsDead = false;
    [Range(0, 1)] public float AimAssistStrength = 0f;

    [Header("Weapons")]
    public Transform WeaponHolder; // Transform under camera where weapons go
    public List<WeaponBase> Weapons = new List<WeaponBase>();
    public int CurrentWeaponIndex = -1;
    public WeaponBase CurrentWeapon;

    // Components
    private CharacterController _characterController;
    private IInputProvider _input;
    private Vector3 _velocity;
    private float _rotationX = 0;
    private bool _isGrounded;
    private WeaponPickup _nearbyPickup; // Track pickup in range

    public void Initialize(IInputProvider inputProvider)
    {
        _input = inputProvider;
        _characterController = GetComponent<CharacterController>();
        CurrentHealth = MaxHealth;

        // Initialize weapons if pre-assigned (starting weapons)
        for (int i = 0; i < Weapons.Count; i++)
        {
            Weapons[i].Initialize(this);
            Weapons[i].gameObject.SetActive(false);
        }
        
        if (Weapons.Count > 0)
        {
            EquipWeapon(0);
        }
    }

    private void Update()
    {
        if (IsDead || _input == null) return;

        HandleMovement();
        HandleLook(); // Check update instructions: "Keyboard look... smooth degrees/sec" - handled here
        HandleActions();
    }

    private void HandleMovement()
    {
        _isGrounded = _characterController.isGrounded;
        if (_isGrounded && _velocity.y < 0)
        {
            _velocity.y = -2f; 
        }

        Vector2 moveInput = _input.GetMoveInput();
        
        float speed = MoveSpeed;
        if (_input.GetCrouch())
        {
            _characterController.height = Mathf.Lerp(_characterController.height, 1.0f, Time.deltaTime * 10);
            speed *= CrouchSpeedMultiplier;
        }
        else
        {
            _characterController.height = Mathf.Lerp(_characterController.height, 2.0f, Time.deltaTime * 10);
        }

        Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;
        _characterController.Move(move * speed * Time.deltaTime);

        if (_input.GetJump() && _isGrounded)
        {
            _velocity.y = Mathf.Sqrt(JumpHeight * -2f * Gravity);
        }

        _velocity.y += Gravity * Time.deltaTime;
        _characterController.Move(_velocity * Time.deltaTime);
    }

    private void HandleLook()
    {
        Vector2 lookInput = _input.GetLookInput(); 

        if (PlayerID == 1) 
        {
            _rotationX += -lookInput.y * MouseSensitivity;
            _rotationX = Mathf.Clamp(_rotationX, -LookXLimit, LookXLimit);
            PlayerCamera.transform.localRotation = Quaternion.Euler(_rotationX, 0, 0);
            transform.rotation *= Quaternion.Euler(0, lookInput.x * MouseSensitivity, 0);
        }
        else 
        {
            // Keyboard look smoothing
            // We use the raw direction from input, multiplied by rate
            float pitchDelta = lookInput.y * KeyboardLookRate * Time.deltaTime; // Input Y is forward/back, usually Up/Down arrows
            float yawDelta = lookInput.x * KeyboardLookRate * Time.deltaTime;

            _rotationX += -pitchDelta; // Pitch up is negative rotation X
            _rotationX = Mathf.Clamp(_rotationX, -LookXLimit, LookXLimit);

            PlayerCamera.transform.localRotation = Quaternion.Euler(_rotationX, 0, 0);
            transform.Rotate(Vector3.up * yawDelta);
        }
        
        // Weapon Recoil Recovery? (Optional, let's keep it simple)
    }
    
    private void HandleActions()
    {
        // Firing
        if (CurrentWeapon != null)
        {
            CurrentWeapon.TryFire(_input.GetFire());
            
            if (_input.GetReload())
            {
                StartCoroutine(CurrentWeapon.Reload());
            }
        }
        
        // Weapon Switching
        if (_input.GetSwitchWeaponNext())
        {
            SwitchWeapon(1);
        }
        else if (_input.GetSwitchWeaponPrev())
        {
            SwitchWeapon(-1);
        }

        // Interaction (Pickup)
        if (_input.GetInteract() && _nearbyPickup != null)
        {
            PickupWeapon(_nearbyPickup);
        }
    }

    private void SwitchWeapon(int direction)
    {
        if (Weapons.Count == 0) return;
        
        int newIndex = CurrentWeaponIndex + direction;
        if (newIndex >= Weapons.Count) newIndex = 0;
        if (newIndex < 0) newIndex = Weapons.Count - 1;
        
        EquipWeapon(newIndex);
    }

    private void EquipWeapon(int index)
    {
        if (index < 0 || index >= Weapons.Count) return;

        if (CurrentWeapon != null)
        {
            CurrentWeapon.gameObject.SetActive(false);
        }

        CurrentWeaponIndex = index;
        CurrentWeapon = Weapons[CurrentWeaponIndex];
        CurrentWeapon.gameObject.SetActive(true);
        // Ensure UI updates
        if (UIManager.Instance) UIManager.Instance.UpdateWeaponUI(PlayerID, CurrentWeapon);
    }

    private void PickupWeapon(WeaponPickup pickup)
    {
        // Check if we already have this weapon type?
        // Simple logic: Always add new instance
        GameObject newWeaponObj = Instantiate(pickup.WeaponPrefab, WeaponHolder);
        newWeaponObj.transform.localPosition = Vector3.zero;
        newWeaponObj.transform.localRotation = Quaternion.identity;
        
        WeaponBase newWeapon = newWeaponObj.GetComponent<WeaponBase>();
        if (newWeapon)
        {
            newWeapon.Initialize(this);
            Weapons.Add(newWeapon);
            // Auto equip new weapon?
            EquipWeapon(Weapons.Count - 1);
            
            // Destroy pickup
            Destroy(pickup.gameObject);
            _nearbyPickup = null;
        }
    }

    public void TakeDamage(float amount, PlayerController attacker)
    {
        if (IsDead) return;

        CurrentHealth -= amount;
        if (UIManager.Instance) UIManager.Instance.UpdateHealthUI(PlayerID, CurrentHealth);

        if (CurrentHealth <= 0)
        {
            Die(attacker);
        }
    }

    private void Die(PlayerController attacker)
    {
        IsDead = true;
        // Notify Game Manager
        if (GameManager.Instance)
        {
            GameManager.Instance.PlayerDied(this);
            if (attacker != null && attacker != this)
            {
                 GameManager.Instance.AddScore(attacker.PlayerID, 1);
            }
            else
            {
                 GameManager.Instance.AddScore(PlayerID, -1);
            }
        }
    }

    public void TeleportTo(Vector3 pos, Quaternion rot)
    {
        _characterController.enabled = false;
        transform.position = pos;
        transform.rotation = rot;
        _characterController.enabled = true;
        // Reset Camera?
        _rotationX = 0;
        PlayerCamera.transform.localRotation = Quaternion.identity;
    }

    public void Revive()
    {
        IsDead = false;
        CurrentHealth = MaxHealth;
        if (UIManager.Instance) UIManager.Instance.UpdateHealthUI(PlayerID, CurrentHealth);
        // Reset Ammo?
    }

    // Trigger detection for Pickup
    private void OnTriggerEnter(Collider other)
    {
        WeaponPickup pickup = other.GetComponent<WeaponPickup>();
        if (pickup != null)
        {
            _nearbyPickup = pickup;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        WeaponPickup pickup = other.GetComponent<WeaponPickup>();
        if (pickup != null && _nearbyPickup == pickup)
        {
            _nearbyPickup = null;
        }
    }
}
