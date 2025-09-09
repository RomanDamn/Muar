using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(AnimatorService), typeof(Rigidbody2D))]
public class Mover : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private InputService _inputService;

    private Rigidbody2D _rigidbody;
    private bool _isFacingRight;
    private AnimatorService _animatorService;


    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _isFacingRight = true;
        _animatorService = GetComponent<AnimatorService>();
    }

    private void Update()
    {
        HandleMove();
    }

    private void HandleMove()
    {
        float moveInput = _inputService.GetMoveInput();
        var moveDirection = GetMoveDirection(moveInput);
        _rigidbody.velocity = new Vector2(moveInput * _speed, _rigidbody.velocity.y);

        if (moveDirection == MovingDirection.Left)
        {
            if (_isFacingRight)
            {
                transform.Rotate(0f, -180f, 0f);
                _isFacingRight = false;
            }
            
            _animatorService.SetMovingAnimation(true);
        }

        if (moveDirection == MovingDirection.Right)
        {
            if (!_isFacingRight)
            {
                transform.Rotate(0f, 180f, 0f);
                _isFacingRight = true;
            }
           
            _animatorService.SetMovingAnimation(true);
        }

        if (moveDirection == MovingDirection.Stand)
        {
            _animatorService.SetMovingAnimation(false);
        }
    }

    private MovingDirection GetMoveDirection(float moveInput)
    {
        if (moveInput > 0)
        {
            return MovingDirection.Right;
        }

        if (moveInput < 0)
        {
            return MovingDirection.Left;
        }

        return MovingDirection.Stand;

    }
    private enum MovingDirection
    {
        Left,
        Right,
        Stand
    }
}
