using UnityEngine;

public class WeaponShotgun : WeaponBase
{
    public int Pellets = 8;
    public float SpreadAngle = 5.0f;

    private void Start()
    {
        WeaponName = "Shotgun";
        Damage = 8f; // Per pellet
        Range = 20f;
        FireRate = 0.8f;
        IsAutomatic = false;
        MaxAmmo = 6;
        CurrentAmmo = MaxAmmo;
        ReloadTime = 2.5f;
    }

    protected override void Fire()
    {
        if (OwnerCamera == null) return;
        
        // Muzzle Flash (once)
        if (MuzzleFlash)
        {
           GameObject flash = Instantiate(MuzzleFlash, BarrelTip.position, BarrelTip.rotation);
           Destroy(flash, 0.1f);
        }

        for (int i = 0; i < Pellets; i++)
        {
            // Calculate spread
            Vector3 randomPoint = Random.insideUnitCircle * SpreadAngle; // Simple cone approximation
            // Viewport center is (0.5, 0.5)
            // We want to offset the ray direction
            
            // Better way: use transform.forward + random offset
            Vector3 direction = OwnerCamera.transform.forward;
            direction = Quaternion.Euler(Random.Range(-SpreadAngle, SpreadAngle), Random.Range(-SpreadAngle, SpreadAngle), 0) * direction;

            Ray ray = new Ray(OwnerCamera.transform.position, direction);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, Range))
            {
                // Hit something
                PlayerController target = hit.collider.GetComponent<PlayerController>();
                if (target == null) target = hit.collider.GetComponentInParent<PlayerController>();

                if (target != null && target != Owner)
                {
                    target.TakeDamage(Damage, Owner); // Damage per pellet
                }

                if (ImpactEffect)
                {
                    Instantiate(ImpactEffect, hit.point, Quaternion.LookRotation(hit.normal));
                }
            }
        }
    }
}
