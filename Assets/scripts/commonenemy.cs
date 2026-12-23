using UnityEngine;

public class commonenemy : MonoBehaviour
{
    public Transform player;
    private Rigidbody2D rd;
    public enemyhealth eh;
    private Transform playerTransform;
    private playerhealth ph;
    public float acceleration = 10f;
    public float maxSpeed = 7f;
    public int damagecooldown = 1; // 데미지 쿨다운 시간 (초 단위)
    private int lastdamagetime = 0; // 마지막 데미지 시간
    void Start()
    {
        rd = GetComponent<Rigidbody2D>();
        eh = GetComponent<enemyhealth>();
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject == null || rd == null)
        {
            Debug.LogError("적 초기화 실패: Player 태그 오브젝트 또는 Rigidbody2D가 없습니다.");
            enabled = false;
            return;
        }

        playerTransform = playerObject.transform;
        ph = playerObject.GetComponent<playerhealth>();
    }

    void FixedUpdate()
    {
        if (playerTransform == null || rd == null)
        {
            return;
        }
        float horizontalDistance = playerTransform.position.x - transform.position.x;
        float targetSpeed = Mathf.Abs(horizontalDistance) < 0.05f
            ? 0f
            : Mathf.Sign(horizontalDistance) * maxSpeed;
        float newXSpeed = Mathf.MoveTowards(
            rd.linearVelocity.x,
            targetSpeed,
            acceleration * Time.fixedDeltaTime);

        rd.linearVelocity = new Vector2(newXSpeed, rd.linearVelocity.y);
        rd.AddForce(new Vector2(0, -20f));
        if (Time.time - lastdamagetime >= damagecooldown && Vector2.Distance(transform.position, playerTransform.position) < 1.5f)
        {
            ph.TakeDamage(10);
            lastdamagetime = (int)Time.time; // 마지막 데미지 시간 갱신
        }
        if (transform.position.y < -100f)
        {
            if (eh != null)
            {
                eh.Die();
            }
        }

    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (Time.time - lastdamagetime >= damagecooldown && Vector2.Distance(transform.position, playerTransform.position) < 1.5f)
            {
                Debug.Log("직접 피격!");
                ph.TakeDamage(15);
                lastdamagetime = (int)Time.time; // 마지막 데미지 시간 갱신
            }
        }

        else if (collision.gameObject.CompareTag("enemy"))
        {

        }
        else if (collision.gameObject.CompareTag("cilling"))
        {

        }
        else if (collision.gameObject.CompareTag("Ground"))
        {

        }
        else
        {
            rd.linearVelocity = new Vector2(rd.linearVelocity.x, 25f);
        }
    }

}

