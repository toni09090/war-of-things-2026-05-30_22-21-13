using JetBrains.Annotations;
using System.Collections.Generic;
using UnityEngine;

public class boss : MonoBehaviour
{
    public GameObject bossPrefab; // 보스 프리팹
    public playerhealth ph;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Transform player;
    private Rigidbody2D rd;
    private Transform playerTransform;
    private float acceleration;
    private float maxspeed;
    private float defaultGravityScale;
    private bool isOnCeiling;
    private bool isClimbingWall;
    private Collider2D bossCollider;
    private Collider2D climbingWall;
    private float wallTraverseDirection;
    public int damagecooldown = 1; // 데미지 쿨다운 시간 (초 단위)
    public float wallClimbSpeed = 12f;
    public float wallClimbCooldown = 0.1f;
    private float lastWallClimbTime = float.NegativeInfinity;
    private int lastdamagetime = 0; // 마지막 데미지 시간
    void Start()
    {
        // bossPrefab이 null이면 이 오브젝트가 Hierarchy에 미리 있는 것 (안 쓰임)
        // bossPrefab이 있으면 이 오브젝트는 나중에 소환될 프리팹 (처음에 disabled)

        if (bossPrefab == null)
        {
            // Hierarchy에 미리 있던 boss 오브젝트 (보스 소환에 사용될 예정)
            // 처음에는 비활성화
            gameObject.SetActive(false);
            return;
        }

        // 소환된 보스 프리팹 (bossPrefab을 가지고 있지 않아야 함)
        // 처음에는 비활성화하지 않음

        // 보스 초기화
        rd = GetComponent<Rigidbody2D>();
        bossCollider = GetComponent<Collider2D>();
        if (rd == null || bossCollider == null)
        {
            Debug.LogError("보스 오브젝트에 Rigidbody2D 컴포넌트가 없습니다!");
            gameObject.SetActive(false);
            return;
        }

        defaultGravityScale = rd.gravityScale;
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject == null)
        {
            Debug.LogError("Player 태그 오브젝트를 찾을 수 없습니다.");
            enabled = false;
            return;
        }

        playerTransform = playerObject.transform;
        ph = playerObject.GetComponent<playerhealth>();
        acceleration = 3f;
        maxspeed = 5.0f;

        Debug.Log("소환된 보스 초기화 완료!");
    }

    void FixedUpdate()
    {
        if (rd == null || playerTransform == null)
        {
            return;
        }

        if (isOnCeiling)
        {
            float direction = wallTraverseDirection != 0f
                ? wallTraverseDirection
                : Mathf.Sign(playerTransform.position.x - transform.position.x);
            float horizontalSpeed = Mathf.MoveTowards(
                rd.linearVelocity.x,
                direction * maxspeed,
                acceleration * Time.fixedDeltaTime);
            rd.linearVelocity = new Vector2(horizontalSpeed, 0f);
            return;
        }

        if (isClimbingWall)
        {
            if (climbingWall == null)
            {
                isClimbingWall = false;
                rd.gravityScale = defaultGravityScale;
            }
            else if (bossCollider.bounds.min.y > climbingWall.bounds.max.y + 0.02f)
            {
                isClimbingWall = false;
                climbingWall = null;
                rd.gravityScale = defaultGravityScale;
                rd.linearVelocity = new Vector2(wallTraverseDirection * maxspeed, rd.linearVelocity.y);
                return;
            }
            else
            {
                rd.gravityScale = 0f;
                rd.linearVelocity = new Vector2(0f, wallClimbSpeed);
                return;
            }
        }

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
        if (transform.position.y < -10f)
        {
            rd.linearVelocity = new Vector2(rd.linearVelocity.x, 100f);
        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && ph != null)
        {
            Debug.Log("직접 피격!");
            ph.TakeDamage(25);
            lastdamagetime = (int)Time.time; // 마지막 데미지 시간 갱신
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (rd == null)
        {
            return;
        }

        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (collision.gameObject.CompareTag("cilling") && contact.normal.y < -0.5f)
            {
                isOnCeiling = true;
                rd.gravityScale = 0f;
                rd.linearVelocity = new Vector2(rd.linearVelocity.x, 0f);
                return;
            }

            if (collision.gameObject.CompareTag("wall") &&
                Mathf.Abs(contact.normal.x) > Mathf.Abs(contact.normal.y))
            {
                if (!isClimbingWall)
                {
                    wallTraverseDirection = transform.position.x < collision.collider.bounds.center.x ? 1f : -1f;
                }

                climbingWall = collision.collider;
                isClimbingWall = true;
                rd.gravityScale = 0f;
                rd.linearVelocity = new Vector2(0f, wallClimbSpeed);
                lastWallClimbTime = Time.time;
            }
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("cilling"))
        {
            isOnCeiling = false;
            if (rd != null && !isClimbingWall)
            {
                rd.gravityScale = defaultGravityScale;
            }
        }
    }

    public void bossspawn()
    {
        // bossPrefab 확인
        if (bossPrefab == null)
        {
            Debug.LogError("bossPrefab이 인스펙터에서 연결되지 않았습니다!");
            return;
        }

        Debug.Log("보스 프리팹 소환 중...");
            GameObject bossInstance = Instantiate(bossPrefab);

            if (bossInstance == null)
            {
                Debug.LogError("보스 프리팹 소환 실패!");
                return;
            }

            Debug.Log("보스 프리팹 소환 완료: " + bossInstance.name);

            // 소환된 보스가 제대로 초기화되었는지 확인
            boss bossComponent = bossInstance.GetComponent<boss>();
            if (bossComponent == null)
            {
                Debug.LogWarning("소환된 보스 프리팹에 boss 스크립트가 없습니다!");
            }
            else
            {
                Debug.Log("보스 스크립트가 attached 되어 있음!");
            }

            // 보스를 활성화 (Start()에서 비활성화될 수 있으니 한 번 더)
            bossInstance.SetActive(true);
            Debug.Log("소환 완료!");
    }
}
