using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chaser : MonoBehaviour
{
    private Vector2? _heroPosition;
    private Enemy _enemy;

    private void Awake()
    {
        _enemy = GetComponent<Enemy>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Hero hero = collision.GetComponent<Hero>();

        if (hero != null && collision.isTrigger == false)
        {
            _heroPosition = collision.transform.position;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        Hero hero = collision.GetComponent<Hero>();

        if (hero != null && collision.isTrigger == false)
        {
            _heroPosition = collision.transform.position;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Hero hero = collision.GetComponent<Hero>();

        if (hero != null)
        {
            if (GetIsLookToHero() == true)
            {
                _enemy.Turn();
            }

            _heroPosition = null;
        }
    }

    public void Move()
    {
        float step = _enemy.Speed * Time.deltaTime;
        transform.position = Vector2.MoveTowards(transform.position, (Vector2)_heroPosition, step);
    }

    public bool IsHeroInView()
    {
        var isLookToHero = GetIsLookToHero() == true;
        return _heroPosition != null && isLookToHero;
    }

    private bool GetIsLookToHero()
    {
        if (_heroPosition == null)
        {
            return false;
        }

        bool isPlayerOnRight = _heroPosition.Value.x > transform.position.x;
        return _enemy.IsFacingRight == isPlayerOnRight;
    }
}
