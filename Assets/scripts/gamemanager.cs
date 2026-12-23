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

        if (pause == null)
            pause = CreateFallbackPausePanel();

        CreateQuitButton(pause);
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
            if (pause != null)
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

    private GameObject CreateFallbackPausePanel()
    {
        Canvas screenCanvas = null;
        foreach (Canvas candidate in FindObjectsByType<Canvas>())
        {
            if (candidate.renderMode == RenderMode.ScreenSpaceOverlay)
            {
                screenCanvas = candidate;
                break;
            }
        }

        if (screenCanvas == null)
        {
            GameObject canvasObject = new GameObject("PauseCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            screenCanvas = canvasObject.GetComponent<Canvas>();
            screenCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(800f, 600f);
            scaler.matchWidthOrHeight = 0.5f;
        }

        GameObject panelObject = new GameObject("PausePanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panelObject.transform.SetParent(screenCanvas.transform, false);
        RectTransform panelRect = panelObject.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;
        panelObject.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.75f);

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        CreatePauseText(panelObject.transform, "PauseTitle", "PAUSED", 48, new Vector2(0f, 70f), new Vector2(500f, 80f), font);

        GameObject buttonObject = new GameObject("ResumeButton", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(panelObject.transform, false);
        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
        buttonRect.sizeDelta = new Vector2(240f, 70f);
        buttonRect.anchoredPosition = new Vector2(0f, -30f);
        buttonObject.GetComponent<Image>().color = new Color(0.25f, 0.25f, 0.25f, 1f);
        buttonObject.GetComponent<Button>().onClick.AddListener(ResumeGame);
        CreatePauseText(buttonObject.transform, "ResumeLabel", "Resume", 28, Vector2.zero, new Vector2(240f, 70f), font);

        return panelObject;
    }

    private void CreateQuitButton(GameObject pausePanel)
    {
        if (pausePanel.transform.Find("QuitButton") != null)
            return;

        GameObject buttonObject = new GameObject("QuitButton", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(pausePanel.transform, false);
        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
        buttonRect.sizeDelta = new Vector2(240f, 70f);
        buttonRect.anchoredPosition = new Vector2(0f, -115f);
        buttonObject.GetComponent<Image>().color = new Color(0.25f, 0.25f, 0.25f, 1f);
        buttonObject.GetComponent<Button>().onClick.AddListener(QuitGame);

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        CreatePauseText(buttonObject.transform, "QuitLabel", "Quit", 28, Vector2.zero, new Vector2(240f, 70f), font);
    }

    private static void CreatePauseText(Transform parent, string objectName, string value, int fontSize, Vector2 position, Vector2 size, Font font)
    {
        GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        textObject.transform.SetParent(parent, false);
        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0.5f, 0.5f);
        textRect.anchorMax = new Vector2(0.5f, 0.5f);
        textRect.sizeDelta = size;
        textRect.anchoredPosition = position;

        Text label = textObject.GetComponent<Text>();
        label.text = value;
        label.font = font;
        label.fontSize = fontSize;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = Color.white;
    }
}
