using UnityEngine;

public class EnemyAnimator : MonoBehaviour
{
    private static readonly int AttackTriggerHash = Animator.StringToHash("Attack");
    private static readonly int SpecialAttackTriggerHash = Animator.StringToHash("SpecialAttack");
    private static readonly int HurtTriggerHash = Animator.StringToHash("Hurt");
    private static readonly int DieTriggerHash = Animator.StringToHash("Die");

    [SerializeField] private Animator animator;

    private EnemyInstance boundEnemy;

    private void Awake()
    {
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
    }

    public void Bind(EnemyInstance enemy)
    {
        Unbind();

        boundEnemy = enemy;
        boundEnemy.OnMovePerformed += HandleMovePerformed;
        boundEnemy.OnHit += HandleHit;
        boundEnemy.OnDied += HandleDied;
    }

    private void Unbind()
    {
        if (boundEnemy != null)
        {
            boundEnemy.OnMovePerformed -= HandleMovePerformed;
            boundEnemy.OnHit -= HandleHit;
            boundEnemy.OnDied -= HandleDied;
            boundEnemy = null;
        }
    }

    private void HandleMovePerformed(EnemyIntentType intentType)
    {
        if (animator == null)
        {
            return;
        }

        if (intentType == EnemyIntentType.Attack)
        {
            animator.SetTrigger(AttackTriggerHash);
        }
        else if (intentType == EnemyIntentType.SpecialAttack)
        {
            animator.SetTrigger(SpecialAttackTriggerHash);
        }
    }

    private void HandleHit()
    {
        if (animator != null)
        {
            animator.SetTrigger(HurtTriggerHash);
        }
    }

    private void HandleDied()
    {
        if (animator != null)
        {
            animator.SetTrigger(DieTriggerHash);
        }
    }

    private void OnDestroy()
    {
        Unbind();
    }
}