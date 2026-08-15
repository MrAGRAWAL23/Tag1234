using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UIManager : MonoBehaviour
{
    [Header("Start Menu")]
    [SerializeField] private GameObject startMenuPanel;
    [SerializeField] private RectTransform sidePanel;
    [SerializeField] private GameObject clickAnywhereText;

    [SerializeField] private float sidePanelHiddenX = -500f;
    [SerializeField] private float sidePanelAnimationTime = 0.5f;

    [Header("Start Menu Buttons")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button howToPlayButton;
    [SerializeField] private Button quitButton;

    [Header("Settings")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Button closeSettingsButton;

    [Header("How To Play")]
    [SerializeField] private GameObject howToPlayPanel;
    [SerializeField] private Button closeHowToPlayButton;

    [Header("Mode Selection")]
    [SerializeField] private GameObject modeSelectionPanel;
    [SerializeField] private Button twoPlayerButton;
    [SerializeField] private Button threePlayerButton;
    [SerializeField] private Button fourPlayerButton;
    [SerializeField] private Button modeBackButton;

    [Header("Pause")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button pauseStartMenuButton;

    private bool sidePanelOpened = false;
    private bool gameIsRunning = false;
    private bool gameIsPaused = false;

    private void Awake()
    {
        // Main menu buttons
        playButton.onClick.AddListener(OpenModeSelection);
        settingsButton.onClick.AddListener(OpenSettings);
        howToPlayButton.onClick.AddListener(OpenHowToPlay);
        quitButton.onClick.AddListener(QuitGame);

        // Settings
        closeSettingsButton.onClick.AddListener(CloseSettings);

        // How To Play
        closeHowToPlayButton.onClick.AddListener(CloseHowToPlay);

        // Player modes
        twoPlayerButton.onClick.AddListener(StartTwoPlayerGame);
        threePlayerButton.onClick.AddListener(StartThreePlayerGame);
        fourPlayerButton.onClick.AddListener(StartFourPlayerGame);

        modeBackButton.onClick.AddListener(BackFromModeSelection);

        resumeButton.onClick.AddListener(ResumeGame);
        pauseStartMenuButton.onClick.AddListener(ReturnToStartMenu);

        SetInitialState();
    }

    private void Update()
    {
        CheckForFirstInput();
        CheckForPauseInput();
    }

    // =========================================================
    // INITIAL STATE
    // =========================================================

    private void SetInitialState()
    {
        startMenuPanel.SetActive(true);

        settingsPanel.SetActive(false);
        howToPlayPanel.SetActive(false);
        modeSelectionPanel.SetActive(false);

        sidePanelOpened = false;

        // Put SidePanel at X = -500
        Vector2 position = sidePanel.anchoredPosition;
        position.x = sidePanelHiddenX;
        sidePanel.anchoredPosition = position;

        // Show "Click Anywhere"
        if (clickAnywhereText != null)
        {
            clickAnywhereText.SetActive(true);
        }
    }

    // =========================================================
    // FIRST INPUT
    // =========================================================

    private void CheckForFirstInput()
    {
        // Don't listen for input if the side panel is already open.
        if (sidePanelOpened)
            return;

        // Don't listen if the start menu isn't active.
        if (!startMenuPanel.activeSelf)
            return;

        // Keyboard key OR mouse button.
        bool keyboardPressed = Input.anyKeyDown;

        bool mousePressed =
            Input.GetMouseButtonDown(0) ||
            Input.GetMouseButtonDown(1) ||
            Input.GetMouseButtonDown(2);

        if (keyboardPressed || mousePressed)
        {
            OpenSidePanel();
        }
    }

    private void CheckForPauseInput()
    {
        if (!gameIsRunning)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (gameIsPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    // =========================================================
    // OPEN SIDE PANEL
    // =========================================================

    private void OpenSidePanel()
    {
        if (sidePanelOpened)
            return;

        sidePanelOpened = true;

        // Disable "Click Anywhere" text.
        if (clickAnywhereText != null)
        {
            clickAnywhereText.SetActive(false);
        }

        // Kill any previous animation.
        sidePanel.DOKill();

        // Slide from -500 to 0.
        sidePanel
            .DOAnchorPosX(0f, sidePanelAnimationTime)
            .SetEase(Ease.OutCubic);
    }

    // =========================================================
    // PLAY
    // =========================================================

    private void OpenModeSelection()
    {
        modeSelectionPanel.SetActive(true);

        sidePanel.gameObject.SetActive(false);

        settingsPanel.SetActive(false);
        howToPlayPanel.SetActive(false);
    }

    // =========================================================
    // MODE SELECTION
    // =========================================================

    private void StartTwoPlayerGame()
    {
        StartGame(2);
    }

    private void StartThreePlayerGame()
    {
        StartGame(3);
    }

    private void StartFourPlayerGame()
    {
        StartGame(4);
    }

    private void StartGame(int playerCount)
    {
        Debug.Log("Starting " + playerCount + " player game.");

        startMenuPanel.SetActive(false);
        modeSelectionPanel.SetActive(false);

        pausePanel.SetActive(false);

        gameIsRunning = true;
        gameIsPaused = false;

        Time.timeScale = 1f;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartGame(playerCount);
        }
    }

    // =========================================================
    // BACK FROM MODE SELECTION
    // =========================================================

    private void BackFromModeSelection()
    {
        modeSelectionPanel.SetActive(false);

        startMenuPanel.SetActive(true);

        // Bring SidePanel back.
        sidePanel.gameObject.SetActive(true);

        sidePanelOpened = true;

        Vector2 position = sidePanel.anchoredPosition;
        position.x = 0f;
        sidePanel.anchoredPosition = position;

        // Click Anywhere should remain disabled.
        if (clickAnywhereText != null)
        {
            clickAnywhereText.SetActive(false);
        }
    }

    // =========================================================
    // SETTINGS
    // =========================================================

    private void OpenSettings()
    {
        settingsPanel.SetActive(true);

        sidePanel.gameObject.SetActive(false);
    }

    private void CloseSettings()
    {
        settingsPanel.SetActive(false);

        sidePanel.gameObject.SetActive(true);

        sidePanelOpened = true;

        Vector2 position = sidePanel.anchoredPosition;
        position.x = 0f;
        sidePanel.anchoredPosition = position;
    }

    // =========================================================
    // HOW TO PLAY
    // =========================================================

    private void OpenHowToPlay()
    {
        howToPlayPanel.SetActive(true);

        sidePanel.gameObject.SetActive(false);
    }

    private void CloseHowToPlay()
    {
        howToPlayPanel.SetActive(false);

        sidePanel.gameObject.SetActive(true);

        sidePanelOpened = true;

        Vector2 position = sidePanel.anchoredPosition;
        position.x = 0f;
        sidePanel.anchoredPosition = position;
    }


    // =========================================================
    // Pause and Resume Game
    // =========================================================


    private void PauseGame()
    {
        if (gameIsPaused)
            return;

        gameIsPaused = true;

        pausePanel.SetActive(true);

        Time.timeScale = 0f;

        Debug.Log("GAME PAUSED");
    }

    private void ResumeGame()
    {
        if (!gameIsPaused)
            return;

        gameIsPaused = false;

        pausePanel.SetActive(false);

        Time.timeScale = 1f;

        Debug.Log("GAME RESUMED");
    }

    private void ReturnToStartMenu()
    {
        Time.timeScale = 1f;

        gameIsPaused = false;
        gameIsRunning = false;

        pausePanel.SetActive(false);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.StopGame();
        }

        startMenuPanel.SetActive(true);

        sidePanel.gameObject.SetActive(true);

        sidePanelOpened = true;

        Vector2 position = sidePanel.anchoredPosition;
        position.x = 0f;
        sidePanel.anchoredPosition = position;

        if (clickAnywhereText != null)
            clickAnywhereText.SetActive(false);

        Debug.Log("Returned to Start Menu");
    }

    // =========================================================
    // QUIT
    // =========================================================

    private void QuitGame()
    {
        Debug.Log("Quit Game");

        Application.Quit();
    }
}