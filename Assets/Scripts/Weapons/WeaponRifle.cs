using UnityEngine;

public class WeaponRifle : WeaponBase
{
    private void Start()
    {
        WeaponName = "Assault Rifle";
        Damage = 12f;
        Range = 80f;
        FireRate = 0.15f;
        IsAutomatic = true;
        MaxAmmo = 30;
        CurrentAmmo = MaxAmmo;
        ReloadTime = 2.0f;
    }
}
