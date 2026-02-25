
using UnityEngine;
using UnityEngine.Events;

public class WeaponObject : MonoBehaviour
{
    [Header("Events")]
    [SerializeField] private UnityEvent onShoot;

    [Header("Weapon")]
    [SerializeField] private float shootSpeed;
    [SerializeField] private float shootForce;
    [SerializeField] private Transform noozle;
    [SerializeField] private BulletObject bullet;
    
    private float _timeSinceLastShoot;

    public UnityEvent OnShoot
    {
        get => onShoot;
    }

    private void Update()
    {
        _timeSinceLastShoot += Time.deltaTime;
    }

    public void Shoot()
    {
        if(_timeSinceLastShoot < shootSpeed)
            return;

        _timeSinceLastShoot = 0;
        BulletObject bullet = Instantiate(this.bullet, noozle.position, noozle.rotation);
        bullet.Throw(noozle.forward * shootForce);
        onShoot?.Invoke();
    }
}