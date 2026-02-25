using TMPro;
using UnityEngine;

[RequireComponent(typeof(HealthManager))]
public abstract class HealthGraphics : MonoBehaviour
{
    private HealthManager _health;

    protected virtual void Awake()
    {
        _health = GetComponent<HealthManager>();
        _health.OnChange.AddListener(OnHealthChange);
    }

    protected abstract void OnHealthChange(int value);
}
