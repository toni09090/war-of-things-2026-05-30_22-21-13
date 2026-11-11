using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform spawnPoint;
    public int poolSize = 10; // 미리 생성할 적의 수

    private Queue<GameObject> enemyPool = new Queue<GameObject>();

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