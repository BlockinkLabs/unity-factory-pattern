
using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Body")]
    [SerializeField] private HealthManager healthManager;
    [SerializeField] private WeaponObject weapon;
    [SerializeField] private Transform head;

    [Header("Motion")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float viewSpeed;

    [Header("Actions")]
    [SerializeField] private InputActionProperty moveAction;
    [SerializeField] private InputActionProperty viewAction;
    [SerializeField] private InputActionProperty shootAction;

    private Vector3 _originalposition;
    private CharacterController _character;
    private float _gravity;
    private float _rotation;

    public HealthManager HealthManager
    {
        get => healthManager;
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
        viewAction.action.Enable();
        shootAction.action.Enable();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        _originalposition = transform.position;
        healthManager.OnDead.AddListener(OnDead);
    }

    private void Awake()
    {
        _character = GetComponent<CharacterController>();
    }

    private void Update()
    {
        if(!_character.isGrounded)
            _gravity -= 9.8f * Time.deltaTime;
        else _gravity = -1;

        if(shootAction.action.IsPressed())
            weapon.Shoot();
        
        Vector2 moveInput = moveAction.action.ReadValue<Vector2>();
        Vector3 move = _character.transform.forward * moveInput.y
            + _character.transform.right * moveInput.x;
        move = Vector3.ClampMagnitude(move, 1) * moveSpeed;
        _character.Move((move + Vector3.up * _gravity) * Time.deltaTime);

        Vector2 viewInput = viewAction.action.ReadValue<Vector2>();
        _rotation = Mathf.Clamp(_rotation - viewInput.y, -60, 60);
        head.localEulerAngles = new Vector3(_rotation, 0, 0);
        _character.transform.Rotate(new Vector3(0, viewInput.x, 0));
    }

    private void OnDead()
    {
        healthManager.Value = 100;
        _character.enabled = false;
        transform.position = _originalposition;
        _character.enabled = true;
    }
}