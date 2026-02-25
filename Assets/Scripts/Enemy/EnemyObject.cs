using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyObject : MonoBehaviour
{
    [Header("Enemy")]
    [SerializeField] private float attackRange = 5;
    [SerializeField] private HealthManager healthManager;

    protected NavMeshAgent _agent;
    protected Animator _animator;
    protected PlayerController _player;
    protected bool _detected;


    public float AttackRange
    {
        get => attackRange;
        set => attackRange = Mathf.Abs(value);
    }

    public HealthManager HealthManager
    {
        get => healthManager;   
    }

    protected virtual void Awake()
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        if(player == null)
        {
            enabled = false;
            return;
        }

        _player = player.GetComponent<PlayerController>();
        _agent = GetComponent<NavMeshAgent>();
        _animator = GetComponent<Animator>();
        OnUndetected(_player);
    }

    protected virtual void Update()
    {
        float distance = Vector3.Distance(transform.position, _player.transform.position);
        if(distance <= attackRange && !_detected)
        {
            _detected = true;
            OnDetected(_player);
        }

        else if(distance > attackRange && _detected)
        {
            _detected = false;
            OnUndetected(_player);
        }
    }

    public void Kill()
    {
        Destroy(gameObject);
    }

    protected virtual void OnDetected(PlayerController player)
    {
        StopAllCoroutines();
        StartCoroutine(TargetHandler());
    }

    protected virtual void OnUndetected(PlayerController player)
    {
        StopAllCoroutines();
        StartCoroutine(IdleHandler());
    }

    private IEnumerator IdleHandler()
    {
        while(true)
        {
            yield return 0;
            Vector2 offset = Random.insideUnitCircle;
            Vector3 target = transform.position + new Vector3(
                offset.x, 0, offset.y) * 5;

            _agent.SetDestination(target);
            _animator.SetBool("isMoving", true);

            yield return new WaitForSeconds(0.1f);
            yield return new WaitUntil(() => _agent.velocity.magnitude < 0.01f);
            _animator.SetBool("isMoving", false);
            yield return new WaitForSeconds(3);
        }
    }

    private IEnumerator TargetHandler()
    {
        while(true)
        {
            _agent.SetDestination(_player.transform.position);
            _animator.SetBool("isMoving", _agent.velocity.magnitude > 0.01f);
            yield return 0;
        }
    }
}
