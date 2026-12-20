using UnityEngine;

public class commonenemy : MonoBehaviour
{
    public Transform player;
    private Rigidbody2D rd;
    public enemyhealth eh;
    private Transform playerTransform;
    private float acceleration;
    private float maxspeed;
    private playerhealth ph;
    public int damagecooldown = 1; // 데미지 쿨다운 시간 (초 단위)
    private int lastdamagetime = 0; // 마지막 데미지 시간
    void Start()
    {
        rd = GetComponent<Rigidbody2D>();
        eh = GetComponent<enemyhealth>();
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        ph = GameObject.FindGameObjectWithTag("Player").GetComponent<playerhealth>();
        acceleration = 5f;  // 0.1f → 5f로 증가
        maxspeed = 7.0f;
    }

    void Update()
    {

        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        if (transform.position.x > playerTransform.position.x)
        {
            rd.AddForce(new Vector2(-acceleration, 0));
        }
        else if (transform.position.x < playerTransform.position.x)
        {
            rd.AddForce(new Vector2(acceleration, 0));
        }
        if (rd.linearVelocity.x > maxspeed)
        {
            rd.linearVelocity = new Vector2(maxspeed, rd.linearVelocity.y);
        }
        else if (rd.linearVelocity.x < -maxspeed)
        {
            rd.linearVelocity = new Vector2(-maxspeed, rd.linearVelocity.y);
        }
        rd.AddForce(new Vector2(0, -10f));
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
            Debug.Log("직접 피격!");
            ph.TakeDamage(15);
            lastdamagetime = (int)Time.time; // 마지막 데미지 시간 갱신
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
            rd.linearVelocity = new Vector2(rd.linearVelocity.x, 40f);
        }
    }

}

