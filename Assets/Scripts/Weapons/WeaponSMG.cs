using UnityEngine;

public class WeaponSMG : WeaponBase
{
    private void Start()
    {
        WeaponName = "SMG";
        Damage = 8f;
        Range = 30f;
        FireRate = 0.08f;
        IsAutomatic = true;
        MaxAmmo = 30;
        CurrentAmmo = MaxAmmo;
        ReloadTime = 1.5f;
    }
}
