using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Health), typeof(Enemy))]
public class Patroller : MonoBehaviour
{
    [SerializeField] private Vector2 _targetPosition;

    private float _movingAccuracy = 0.1f;
    private Vector2 _basePosition;
    private Enemy _enemy;

    private void Awake()
    {
        _basePosition = transform.position;
        _enemy = GetComponent<Enemy>();
    }

    public void Move()
    {
        var isPointReached = Vector3Extensions.GetIsEnoughClose(transform.position, _targetPosition, _movingAccuracy);
        var step = _enemy.Speed * Time.deltaTime;

        if (isPointReached)
        {
            var tempTargetPosition = _targetPosition;
            _targetPosition = _basePosition;
            _basePosition = tempTargetPosition;

            if (GetIsTargetInOposite())
            {
                _enemy.Turn();
            }
        }

        transform.position = Vector2.MoveTowards(transform.position, _targetPosition, step);
    }

    private bool GetIsTargetInOposite()
    {
        bool isTargetOnRight = _targetPosition.x > _basePosition.x;
        return _enemy.IsFacingRight != isTargetOnRight;
    }
}
