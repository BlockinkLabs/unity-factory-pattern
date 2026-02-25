
using UnityEngine;

public class DolphinFactory : EnemyFactory
{
    public DolphinEnemy dolphinPrefab;
    public WeaponObject[] weaponPrefabs;

    public override EnemyObject Create()
    {
        DolphinEnemy enemy = Instantiate(dolphinPrefab);
        WeaponObject weaponPrefab = weaponPrefabs[Random.Range(0, weaponPrefabs.Length)];
        enemy.Weapon = Instantiate(weaponPrefab);
        return enemy;
    }
}