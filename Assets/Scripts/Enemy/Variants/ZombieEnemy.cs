
using System.Collections;
using UnityEngine;

public class ZombieEnemy : EnemyObject
{
    [Header("Zombie")]
    [SerializeField] private int damage;
    [SerializeField] private float hitDelay;

    public int Damage
    {
        get => damage;
        set => damage = Mathf.Abs(value);
    }

    public float HitDelay
    {
        get => hitDelay;
        set => hitDelay = Mathf.Abs(value);
    }

    protected override void OnDetected(PlayerController player)
    {
        base.OnDetected(player);
        StartCoroutine(HitHandler());
    }

    protected override void OnUndetected(PlayerController player)
    {
        base.OnUndetected(player);
        StopAllCoroutines();
    }

    private IEnumerator HitHandler()
    {
        var wait = new WaitForSeconds(hitDelay);

        while(true)
        {
            
            if(Vector3.Distance(transform.position, _player.transform.position) >= 2)
            {
                yield return wait;
                continue;
            }

            _player.HealthManager.Value -= damage;
            yield return wait;
        }
    }
}