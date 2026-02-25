
using TMPro;
using UnityEngine;

public class HealthDisplay : HealthGraphics
{
    [Header("Display")]
    [SerializeField] private Transform canvas;
    [SerializeField] private TextMeshProUGUI display;
    [SerializeField] private bool followCamera = true;

    private Transform _camera;

    protected override void Awake()
    {
        base.Awake();
        if(!followCamera)
        {
            enabled = false;
            return;
        }

        _camera = Camera.main.transform;
    }

    private void Update()
    {
        canvas.forward = _camera.forward;
    }

    protected override void OnHealthChange(int value)
    {
        display.text = $"{value} HP";
    }
}