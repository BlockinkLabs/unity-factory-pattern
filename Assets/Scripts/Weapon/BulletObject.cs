
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Rigidbody))]
public class BulletObject : MonoBehaviour
{
    [Header("Bullet")]
    [SerializeField] private int damage;
    [SerializeField] private float lifeTime;

    [Header("Effects")]
    [SerializeField] private ParticleSystem damageParticles;
    [SerializeField] private ParticleSystem hitParticles;
    
    private Rigidbody _rigidbody;
    private bool _available = true;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(!_available)
            return;
        Destroy(gameObject, lifeTime);
        _available = false;

        HealthManager health = collision.gameObject.GetComponent<HealthManager>();
        if(health == null)
        {
            var hParticles = Instantiate(hitParticles);
            hParticles.transform.position = transform.position;
            hParticles.Play();
            return;
        }

        health.Value -= damage;
        
        var dParticles = Instantiate(damageParticles);
        dParticles.transform.position = transform.position;
        dParticles.transform.forward = collision.contacts[0].normal;
        dParticles.Play();

        Destroy(gameObject);
    }

    public void Throw(Vector3 force)
    {
        _rigidbody.AddForce(force, ForceMode.Impulse);
    }
}