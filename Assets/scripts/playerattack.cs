using UnityEngine;
using UnityEngine.InputSystem;

public class playerattack : MonoBehaviour
{
    public int attackDamage = 5;  // 공격 데미지
    public float attackRange = 4f;  // 공격 범위
    public float attackCooldown = 0.5f;  // 공격 쿨타임
    private float lastAttackTime = 0f;  // 마지막 공격 시간
    private enemyhealth eh;  // 적 체력 스크립트 참조
    public GameObject slashPrefab;
    void Start()
    {
        lastAttackTime = -attackCooldown;  // 게임 시작 시 바로 공격 가능하게
    }

    void Update()
    {
        // Space 키로 공격
        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            Attack();
        }
    }

    void Attack()
    {
        // 쿨타임 확인
        if (Time.time - lastAttackTime < attackCooldown)
        {
            Debug.Log("공격 쿨타임 중...");
            return;
        }

        lastAttackTime = Time.time;
        Debug.Log("공격!");
        GameObject slashInstance = Instantiate(slashPrefab, transform.position, transform.rotation);
        DestroySelf slashEffect = slashInstance.GetComponent<DestroySelf>();
        if (slashEffect != null)
        {
            slashEffect.SetAttackRange(attackRange);
        }
        else
        {
            Debug.LogError("slashPrefab에 DestroySelf 스크립트가 없습니다.", slashInstance);
        }

        // 앞에 있는 적들 찾기
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(transform.position, attackRange);

        foreach (Collider2D enemy in hitEnemies)
        {
            eh = enemy.GetComponent<enemyhealth>();
            if (enemy.CompareTag("enemy"))
            {
                // 적에게 데미지 주기
                eh.TakeDamage(attackDamage);
                Debug.Log("적에게 " + attackDamage + " 데미지!");
            }
        }
        foreach (Collider2D boss in hitEnemies)
        {
            eh = boss.GetComponent<enemyhealth>();
            if (boss.CompareTag("boss"))
            {
                // 보스에게 데미지 주기
                eh.TakeDamage(attackDamage);
                Debug.Log("보스에게 " + attackDamage + " 데미지!");
            }
        }
    }

    // 공격 범위 시각화 (에디터에서만 보임)
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
    public float GetAttackCooldownPercent()
    {
        if (Time.time - lastAttackTime >= attackCooldown)
        {
            return 1f; // 쿨타임이 끝났음을 나타냄
        }
        else
        {
            return (Time.time - lastAttackTime) / attackCooldown; // 쿨타임 진행률 반환
        }
    }
}

