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
        if (Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame)
        {
            SpawnEnemy();
        }

        if (bossgage >= 10 && Keyboard.current != null && Keyboard.current.oKey.wasPressedThisFrame)
        {
            if (boss == null)
            {
                // GameObject 태그로 찾아서 boss 스크립트 가져오기
                GameObject bossObj = GameObject.FindGameObjectWithTag("boss");
                if (bossObj != null)
                {
                    boss = bossObj.GetComponent<boss>();
                }
            }

            if (boss != null)
            {
                // boss를 활성화하고 소환
                boss.gameObject.SetActive(true);
                boss.bossspawn();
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

        GameObject[] spawnPoints = GameObject.FindGameObjectsWithTag("spawnpoints");
        if (spawnPoints.Length == 0)
        {
            Debug.LogError("'spawnpoints' 태그가 지정된 활성 스폰 위치가 씬에 없습니다.");
            return;
        }

        Transform selectedSpawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)].transform;
        GameObject enemy;

        // 풀에서 적을 가져오거나 새로 생성
        if (enemyPool.Count > 0)
        {
            enemy = enemyPool.Dequeue();
        }
        else
        {
            enemy = Instantiate(enemyPrefab);
        }

        enemy.transform.SetPositionAndRotation(selectedSpawnPoint.position, selectedSpawnPoint.rotation);
        enemy.SetActive(true);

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
