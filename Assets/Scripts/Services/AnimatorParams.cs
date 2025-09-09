using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimatorParams : MonoBehaviour
{
    public static readonly int IsMoving = Animator.StringToHash(nameof(IsMoving));
    public static readonly int IsAttack = Animator.StringToHash(nameof(IsAttack));
    public static readonly int IsDeath = Animator.StringToHash(nameof(IsDeath));
    public static readonly int IsDamage = Animator.StringToHash(nameof(IsDamage));
}
