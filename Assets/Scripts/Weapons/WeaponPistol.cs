using UnityEngine;

public class WeaponPistol : WeaponBase
{
    private void Start()
    {
        WeaponName = "Pistol";
        Damage = 15f;
        Range = 50f;
        FireRate = 0.2f;
        IsAutomatic = false;
        MaxAmmo = 12;
        CurrentAmmo = MaxAmmo;
        ReloadTime = 1.0f;
    }
}
