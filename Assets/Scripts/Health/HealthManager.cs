
using UnityEngine;
using UnityEngine.Events;

public class HealthManager : MonoBehaviour
{
    [Header("Events")]
    [SerializeField] private UnityEvent<int> onChange;
    [SerializeField] private UnityEvent onDead;

    [Header("Health")]
    [SerializeField] private int health;
    [SerializeField] private int maxHealth;


    public UnityEvent<int> OnChange
    {
        get => onChange;
    }

    public UnityEvent OnDead
    {
        get => onDead;
    }

    public int Value
    {
        get => health;
        set
        {
            health = Mathf.Clamp(value, 0, maxHealth);
            if(health == 0)
                onDead?.Invoke();
            OnChange?.Invoke(health);
        }
    }
}