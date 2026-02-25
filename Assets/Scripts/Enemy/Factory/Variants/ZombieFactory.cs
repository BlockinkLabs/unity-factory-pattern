
using UnityEngine;

public class ZombieFactory : EnemyFactory
{
    public ZombieEnemy zombiePrefab;
    public int minDamage;
    public int maxDamage;

    public override EnemyObject Create()
    {
        ZombieEnemy zombie = Instantiate(zombiePrefab);
        zombie.Damage = Random.Range(minDamage, maxDamage + 1);
        return zombie;
    }
}