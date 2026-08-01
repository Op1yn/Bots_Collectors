using System;
using UnityEngine;
using UnityEngine.InputSystem;

//Надо не забыть переделать на NonAllocate Методы СферКоллайдер

public class RaycastHandler : MonoBehaviour
{
    [SerializeField] private Camera _mainCamera;
    [SerializeField] private LayerMask _groundLayerMask;
    [SerializeField] private LayerMask _baseLayerMask;

    private PlayerInput _playerInput;
    private int _maxRayDistance = 100;

    public event Action<RaycastHit> BaseSelected;
    public event Action<RaycastHit> GroundSelected;

    private void Awake()
    {
        _playerInput = new PlayerInput();
        _playerInput.Player.Picker.started += OnLeftMouseDown;
    }

    private void OnEnable()
    {
        _playerInput.Enable();
    }

    private void OnDisable()
    {
        _playerInput.Disable();
        _playerInput.Player.Picker.started -= OnLeftMouseDown;
    }

    public void OnLeftMouseDown(InputAction.CallbackContext context)
    {
        RaycastHit hit;

        if (TryGetHitGround(out hit))
        {
            GroundSelected.Invoke(hit);
        }

        if (TryGetHitBase(out hit))
        {
            BaseSelected.Invoke(hit);
        }
    }

    private bool TryGetHitBase(out RaycastHit hit)
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = _mainCamera.ScreenPointToRay(mousePosition);
        Physics.Raycast(ray, out hit, _maxRayDistance, _baseLayerMask);

        return hit.collider != null;
    }

    private bool TryGetHitGround(out RaycastHit hit)
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = _mainCamera.ScreenPointToRay(mousePosition);
        Physics.Raycast(ray, out hit, _maxRayDistance, _groundLayerMask);

        return hit.collider != null;
    }
}