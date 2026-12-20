using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform spawnPoint;
    public int poolSize = 10; // 미리 생성할 적의 수
    public int bossgage = 0; // 보스 게이지 초기값

    private Queue<GameObject> enemyPool = new Queue<GameObject>();
    public boss boss;

    void Start()
    {
        // 적을 미리 생성해서 풀에 저장
        for (int i = 0; i < poolSize; i++)
        {
            GameObject enemy = Instantiate(enemyPrefab);
            enemy.SetActive(false);
            enemyPool.Enqueue(enemy);
        }

    }

    void Update()
    {
        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            SpawnEnemy();
        }

        if (bossgage >= 10)
        {
            // 보스 소환 로깅 추가 가능
            Debug.Log("보스 소환 시작!");

            // boss가 null이면 자동으로 찾기 (인스펙터 연결이 먼저)
            if (boss == null)
            {
                Debug.Log("boss 필드가 비어있음. 태그로 찾기 시작...");
                // GameObject 태그로 찾아서 boss 스크립트 가져오기
                GameObject bossObj = GameObject.FindGameObjectWithTag("boss");
                if (bossObj != null)
                {
                    Debug.Log("boss 태그 찾음: " + bossObj.name);
                    boss = bossObj.GetComponent<boss>();
                    if (boss != null)
                    {
                        Debug.Log("boss 스크립트 found!");
                    }
                    else
                    {
                        Debug.LogError("boss 오브젝트에 boss 스크립트가 없음!");
                    }
                }
                else
                {
                    Debug.LogError("boss 태그가 있는 오브젝트를 찾을 수 없음!");
                }
            }
            else
            {
                Debug.Log("boss 필드가 이미 연결되어 있음!");
            }

            if (boss != null)
            {
                // boss를 활성화하고 소환
                Debug.Log("boss 활성화 중...");
                boss.gameObject.SetActive(true);
                Debug.Log("boss.bossspawn() 호출 중...");
                boss.bossspawn();
                Debug.Log("boss 소환 완료!");
            }
            else
            {
                Debug.LogError("boss 오브젝트를 찾을 수 없습니다!");
            }

            bossgage = 0;
        }
    }

    public void SpawnEnemy()
    {
        if (enemyPrefab == null)
        {
            Debug.LogError("적 프리팹이 연결되지 않았습니다!");
            return;
        }

        GameObject enemy;

        // 풀에서 적을 가져오거나 새로 생성
        if (enemyPool.Count > 0)
        {
            enemy = enemyPool.Dequeue();
            enemy.SetActive(true);
        }
        else
        {
            enemy = Instantiate(enemyPrefab);
        }

        Vector2 position = spawnPoint != null ? spawnPoint.position : Vector2.zero;
        Quaternion rotation = spawnPoint != null ? spawnPoint.rotation : Quaternion.identity;

        enemy.transform.SetPositionAndRotation(position, rotation);

        // 적의 체력 초기화
        enemyhealth eh = enemy.GetComponent<enemyhealth>();
        if (eh != null)
        {
            eh.ResetHealth();
        }
    }

    // 적을 풀에 반환
    public void ReturnEnemyToPool(GameObject enemy)
    {
        enemy.SetActive(false);
        enemyPool.Enqueue(enemy);
    }
}
