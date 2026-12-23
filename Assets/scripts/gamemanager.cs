using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl; // 씬 관리를 위한 namespace
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public enemyhealth eh;
    public static GameManager instance; // 싱글톤 패턴 (선택 사항)

    public GameObject panel; // 게임오버 패널 연결
    public GameObject pause; // 일시정지 패널 연결
    public bool isGameOver = false;
    public bool paused = false;

    private void Awake()
    {
        if (instance == null)
            instance = this;
    }
    private void Start()
    {
        Time.timeScale = 1f;
        paused = false;

        if (panel != null)
            panel.SetActive(false);

        if (pause != null)
            pause.SetActive(false);


        pause.SetActive(false);
    }
    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            paused = !paused;
        }
        if (paused)
        {
            Time.timeScale = 0f; // 게임 일시정지
            if (pause != null)
            {
                pause.SetActive(true); // 일시정지 UI 활성화
            }
        }
        else
        {
            Time.timeScale = 1f; // 게임 재개
            if (pause == null)
            {
                pause.SetActive(false); // 일시정지 UI 비활성화
            }
        }
    }
    public void GameOver()
    {
        isGameOver = true;
        if (panel != null)
        {
            panel.SetActive(true); // 게임오버 UI 활성화
        }
    }

    public void RestartGame()
    {
        enemyhealth.ResetScore();
        // 현재 활성화된 씬을 다시 로드
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void QuitGame()
    {
        // 게임 종료
        Application.Quit();
    }
    public void ResumeGame()
    {
        paused = false;
        Time.timeScale = 1f;
        if (pause != null)
        {
            pause.SetActive(false); // 일시정지 UI 비활성화
        }
    }
}