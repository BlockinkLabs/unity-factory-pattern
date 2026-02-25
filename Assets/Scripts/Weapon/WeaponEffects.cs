
using UnityEngine;

[RequireComponent(typeof(WeaponObject))]
[RequireComponent(typeof(Animator))]
public class WeaponEffects : MonoBehaviour
{
    [Header("Effects")]
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip[] shootClips;

    private Animator _animator;
    private WeaponObject _weapon;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _weapon = GetComponent<WeaponObject>();
        _weapon.OnShoot.AddListener(OnShootEffects);
    }

    private void OnShootEffects()
    {
        _animator.SetTrigger("shoot");
        int shootClip = Random.Range(0, shootClips.Length);
        source.clip = shootClips[shootClip];
        source.Play();
    }
}