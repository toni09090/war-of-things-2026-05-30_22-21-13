using UnityEngine;
using TMPro;

public class leftenemy : MonoBehaviour
{
    public TextMeshProUGUI enemyText;
    private EnemySpawner es;

    private int lastBossGage = -1; // 이전 값 저장용 (중복 갱신 방지)

    void Start()
    {
        if (es == null)
        {
            es = Object.FindAnyObjectByType<EnemySpawner>();
        }
        // 인스펙터에서 연결하지 않았을 경우에만 한 번 검색
        UpdateEnemyText();
    }

    void Update()
    {

        if (es != null && es.bossgage != lastBossGage)
        {
            lastBossGage = es.bossgage;
            UpdateEnemyText();
        }
    }

    void UpdateEnemyText()
    {
        if (es != null && enemyText != null && es.bossgage < 10)
        {
            enemyText.text = $"boss:{es.bossgage} / 10";
        }
        else if (es != null && enemyText != null && es.bossgage >= 10)
        {
            enemyText.text = "press 'O' to \n spawn boss";
        }
    }
}