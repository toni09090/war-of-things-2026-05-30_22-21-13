using UnityEngine;

public class bossitem : MonoBehaviour
{
    public playerhealth ph;
    public playerattack pa;
    public Transform player;
    public EnemySpawner es;
    [SerializeField] private float pickupDistance = 1.5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (es == null)
        {
            es = FindAnyObjectByType<EnemySpawner>();
        }
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        ph = playerObject.GetComponent<playerhealth>();
        pa = playerObject.GetComponent<playerattack>();
        player = playerObject.transform;
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null)
        {
            return;
        }
        else
        {
            if (Vector2.Distance(transform.position, player.position) < pickupDistance)
            {
                int randomNumber = Random.Range(1, 101); // 1에서 100 사이의 숫자를 랜덤으로 선택
                Debug.Log(randomNumber);
                if (randomNumber <= 20)
                {
                    pa.attackDamage += 2;
                    Debug.Log("공격력 증가 아이템 획득! 현재 공격력: " + pa.attackDamage);
                }
                else if (randomNumber <= 40)
                {
                    pa.attackRange += 0.5f;
                    Debug.Log("공격 범위 증가 아이템 획득! 현재 공격 범위: " + pa.attackRange);
                }
                else if (randomNumber <= 60)
                {
                    pa.attackCooldown -= 0.02f;
                    Debug.Log("공격 쿨다운 감소 아이템 획득! 현재 공격 쿨다운: " + pa.attackCooldown);
                }
                else if (randomNumber <= 80)
                {
                    ph.maxHealth += 20;
                    Debug.Log("최대 체력 증가 아이템 획득! 현재 최대 체력: " + ph.maxHealth);
                }
                else
                {
                    ph.healamount += 1;
                    Debug.Log("회복량 증가 아이템 획득! 현재 회복량: " + ph.healamount);
                }
                Destroy(gameObject);
            }
        }
    }
}
