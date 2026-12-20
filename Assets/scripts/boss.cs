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
    public int damagecooldown = 1; // 데미지 쿨다운 시간 (초 단위)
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
        if (rd == null)
        {
            Debug.LogError("보스 오브젝트에 Rigidbody2D 컴포넌트가 없습니다!");
            gameObject.SetActive(false);
            return;
        }

        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        ph = GameObject.FindGameObjectWithTag("Player").GetComponent<playerhealth>();
        acceleration = 3f;  // 0.1f → 5f로 증가
        maxspeed = 5.0f;

        Debug.Log("소환된 보스 초기화 완료!");
    }

    // Update is called once per frame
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
        if (transform.position.y < -10f)
        {
            rd.linearVelocity = new Vector2(rd.linearVelocity.x, 100f); //
        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("직접 피격!");
            ph.TakeDamage(25);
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
