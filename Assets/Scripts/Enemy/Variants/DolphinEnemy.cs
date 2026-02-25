
using UnityEngine;

public class DolphinEnemy : EnemyObject
{
    [Header("Dolphin")]
    [SerializeField] private WeaponObject weapon;
    [SerializeField] private Transform weaponParent;

    public WeaponObject Weapon
    {
        get => weapon;
        set
        {
            if(weapon != null)
                Destroy(weapon.gameObject);

            weapon = value;
            if(weapon == null)
                return;

            weapon.transform.SetParent(weaponParent);
            weapon.transform.localPosition = Vector3.zero;
            weapon.transform.localRotation = Quaternion.identity;
        }
    }

    protected override void Update()
    {
        base.Update();
        if(_detected)
            weapon?.Shoot();
    }
    
}