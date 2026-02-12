using UnityEngine;
using System.Collections;

public abstract class WeaponBase : MonoBehaviour
{
    [Header("Stats")]
    public string WeaponName;
    public float Damage = 10f;
    public float Range = 50f;
    public float FireRate = 0.5f;
    public bool IsAutomatic = false;
    public int MaxAmmo = 12;
    public int CurrentAmmo;
    public float ReloadTime = 1.5f;

    [Header("Recoil")]
    public float RecoilPitch = 2.0f;
    public float RecoilYaw = 1.0f;

    [Header("Visuals")]
    public GameObject ImpactEffect; // Prefab
    public GameObject MuzzleFlash; // Prefab/ParticleSystem

    public Transform BarrelTip;
    public LayerMask TargetLayer; // For AimAssist and Raycast

    protected float NextFireTime;
    protected bool IsReloading = false;
    protected PlayerController Owner;
    protected Camera OwnerCamera;

    protected bool WasFiring = false; // For semi-auto tracking

    public virtual void Initialize(PlayerController owner)
    {
        Owner = owner;
        OwnerCamera = owner.PlayerCamera;
        CurrentAmmo = MaxAmmo;
        // Reset rotation if instantiated from pickup?
        transform.localRotation = Quaternion.identity;
    }

    public virtual void TryFire(bool isTriggerHeld)
    {
        if (IsReloading) return;

        if (CurrentAmmo <= 0)
        {
            StartCoroutine(Reload());
            return;
        }

        bool canFire = false;
        if (IsAutomatic)
        {
            canFire = isTriggerHeld && Time.time >= NextFireTime;
        }
        else
        {
            // Semi-auto: must release and press again
            if (isTriggerHeld && !WasFiring && Time.time >= NextFireTime)
            {
                canFire = true;
            }
        }

        if (canFire)
        {
            Fire();
            NextFireTime = Time.time + FireRate;
            CurrentAmmo--;
        }

        WasFiring = isTriggerHeld;
    }

    protected virtual void Fire()
    {
        // Raycast logic
        if (OwnerCamera == null) return;

        RaycastHit hit;
        // Center of screen
        // Ray ray = OwnerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        
        Vector3 origin = OwnerCamera.transform.position;
        Vector3 direction = OwnerCamera.transform.forward;

        // Apply Aim Assist if enabled on player
        if (Owner != null && Owner.AimAssistStrength > 0)
        {
            // Simple check: default layer mask checks everything, but we should prioritize Players
            direction = AimAssist.GetCorrectedAimDirection(OwnerCamera.transform, direction, 10f, Range, TargetLayer); // 10 degree cone
            // Lerp based on strength? For now, if strength > 0, just snap to target if found.
            // Or use strength to determine cone size or probability.
        }

        Ray ray = new Ray(origin, direction);

        if (Physics.Raycast(ray, out hit, Range))
        {
            // Hit something
            Debug.DrawLine(ray.origin, hit.point, Color.red, 1.0f);
            
            PlayerController target = hit.collider.GetComponent<PlayerController>();
            // Also check parent (if collider is on a body part)
            if (target == null) target = hit.collider.GetComponentInParent<PlayerController>();

            if (target != null && target != Owner)
            {
                target.TakeDamage(Damage, Owner);
            }

            // Impact effect
            if (ImpactEffect)
            {
                Instantiate(ImpactEffect, hit.point, Quaternion.LookRotation(hit.normal));
            }
        }

        // Muzzle Flash
        if (MuzzleFlash)
        {
           GameObject flash = Instantiate(MuzzleFlash, BarrelTip.position, BarrelTip.rotation);
           Destroy(flash, 0.1f);
        }
    }

    public IEnumerator Reload()
    {
        if (IsReloading) yield break;
        
        IsReloading = true;
        // Play sound?
        yield return new WaitForSeconds(ReloadTime);
        CurrentAmmo = MaxAmmo;
        IsReloading = false;
    }
}
