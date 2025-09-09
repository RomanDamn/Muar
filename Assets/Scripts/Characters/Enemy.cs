using UnityEngine;

[RequireComponent(typeof(Health), typeof(Patroller), typeof(Chaser))]
public class Enemy : MonoBehaviour
{
    [SerializeField] private float _speed = 1f;
    
    private bool _isFacingRight;
    private Patroller _patroller;
    private Chaser _chaser;
    public bool IsFacingRight => _isFacingRight;
    public float Speed => _speed;

    private void Awake()
    {
        _isFacingRight = true;
        _patroller = GetComponent<Patroller>();
        _chaser = GetComponent<Chaser>();
    }

    private void Update()
    {
        if (_chaser.IsHeroInView())
        {
            _chaser.Move();
            return;
        }

        _patroller.Move();
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        Health heroHealth = collision.gameObject.GetComponent<Health>();

        if (heroHealth != null)
        {
            heroHealth.TakeDamage();
        }
    }

    public void Turn()
    {
        if (!_isFacingRight)
        {
            _isFacingRight = true;
            transform.Rotate(0f, 180f, 0f);
        }

        else
        {
            _isFacingRight = false;
            transform.Rotate(0f, -180f, 0f);
        }
    }
}

