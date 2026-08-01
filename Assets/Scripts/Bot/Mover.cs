using UnityEngine;

public class Mover : MonoBehaviour
{
    [SerializeField] private float _speed = 10f;
    [SerializeField] private float _rotationSpeed = 20f;

    public Vector3 TargetPosition { get; private set; }

    public void SetTargetPosition(Transform targetPosition)
    {
        if (targetPosition != null)
            TargetPosition = targetPosition.position;
    }

    public void Move()
    {
        Rotate();
        transform.Translate(Vector3.forward * _speed * Time.deltaTime);
    }

    private void Rotate()
    {
        Vector3 direction = TargetPosition - transform.position;
        direction.y = 0;

        if (direction != null)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                _rotationSpeed * Time.deltaTime
            );
        }
    }
}