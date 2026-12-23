using TMPro;
using UnityEngine;

[RequireComponent(typeof(drops))]
public class enemyhealth : MonoBehaviour
{
    public int maxHealth = 30;  // 최대 체력
    private int currentHealth;  // 현재 체력
    private EnemySpawner spawner; // 추가
    private leftenemy leftenemy; // 추가
    public static int score = 0;
    public TextMeshProUGUI scoreText;
    private drops DropComponent { get; set; }

    private void Awake()
    {
        DropComponent = GetComponent<drops>();
    }

    void Start()
    {
        GameObject scoreObject = GameObject.Find("score");
        if (scoreObject != null)
        {
            scoreText = scoreObject.GetComponent<TextMeshProUGUI>();
        }
        currentHealth = maxHealth;  // 시작 시 최대 체력으로 설정
        Debug.Log("적 체력: " + currentHealth + "/" + maxHealth);

        // spawner 초기화
        if (spawner == null)
        {
            spawner = Object.FindAnyObjectByType<EnemySpawner>();
        }
        UpdateScoreText();
    }

    private void UpdateScoreText()
    {
        if (scoreText == null)
        {
            GameObject scoreObject = GameObject.Find("score");
            if (scoreObject != null)
            {
                scoreText = scoreObject.GetComponent<TextMeshProUGUI>();
            }
        }

        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    // 데미지를 받는 함수
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log("적이 " + damage + " 데미지를 입었습니다! 남은 체력: " + currentHealth);

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
        
    }

    // 적이 죽는 함수
    public void Die()
    {
        if (spawner != null)
        {
            spawner.bossgage += 1; // 보스 게이지 증가
        }
        if (CompareTag("enemy"))
        {
            score += 10; // 점수 증가
        }
        else if (CompareTag("boss"))
        {
            score += 100; // 보스 점수 증가
        }
        Debug.Log("적이 죽었습니다! 현재 점수: " + score);
        if (DropComponent != null)
        {
            DropComponent.drop_item();
        }
        UpdateScoreText();
        // Destroy 대신 비활성화
        if (spawner != null)
        {
            spawner.ReturnEnemyToPool(gameObject);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    // 현재 체력 반환
    public int GetHealth()
    {
        return currentHealth;
    }

    public static void ResetScore()
    {
        score = 0;
    }

    // 체력 퍼센트 반환 (체력바용)
    public float GetHealthPercent()
    {
        return (float)currentHealth / maxHealth;
    }

    // 체력 초기화 (소환될 때 호출)
    public void ResetHealth()
    {
        currentHealth = maxHealth;
    }
}
