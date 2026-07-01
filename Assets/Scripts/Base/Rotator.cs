using UnityEngine;

public class Rotator : MonoBehaviour
{
    [SerializeField] private Transform _transform;
    [SerializeField] private float _rotationSpeed = 90f;

    public void Update()
    {
        _transform.rotation = Quaternion.Euler(0, _rotationSpeed * Time.deltaTime, 0) * _transform.rotation;
    }
}