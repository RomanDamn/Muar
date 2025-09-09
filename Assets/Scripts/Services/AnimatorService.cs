using UnityEngine;

[RequireComponent(typeof(Animator))]
public class AnimatorService : MonoBehaviour
{

    private Animator _animator;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    public void SetMovingAnimation(bool isMoving)
    {
        _animator.SetBool(AnimatorParams.IsMoving, isMoving);
    }

    public void StartAttackAnimation()
    {
        _animator.SetBool(AnimatorParams.IsAttack, true);
    }

    public void StopAttackAnimation()
    {
        _animator.SetBool(AnimatorParams.IsAttack, false);
    }

    public void StartDeathAnimation()
    {
        _animator.SetBool(AnimatorParams.IsDeath, true);
    }

    public void StopDeathAnimation()
    {
        _animator.SetBool(AnimatorParams.IsDeath, false);
    }

    public void StartDamageAnimation()
    {
        _animator.SetBool(AnimatorParams.IsDamage, true);
    }

    public void StopDamageAnimation()
    {
        _animator.SetBool(AnimatorParams.IsDamage, false);
    }
}