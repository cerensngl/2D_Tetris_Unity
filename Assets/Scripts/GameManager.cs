using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class GameManager : MonoBehaviour
{
    public SpawnerManager spawner;
    public BoardManager board;

    [Header("UI references")]
    public Text scoreText;
    public Text levelText;
    public GameObject gameOverPanel;
    public GameObject pausePanel;
    public GameObject mainMenuPanel;

    [Header("Preview slots")]
    public Transform nextPieceDisplaySlot;
    public Transform holdDisplaySlot;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip lineClearSound;
    [SerializeField] private AudioClip gameOverSound;
    [SerializeField] private AudioClip lockSound;
    [SerializeField] private AudioClip rotateSound;
    [SerializeField] private AudioClip hardDropSound;

    [Header("Difficulty")]
    [SerializeField] private float baseFallInterval = 0.8f;
    [SerializeField] private float fallIntervalReductionPerLevel = 0.05f;
    [SerializeField] private float minFallInterval = 0.1f;
    [SerializeField] private int linesPerLevel = 10;

    private ShapeManager activeItem;
    private GameObject nextPreviewInstance;
    private GameObject holdPreviewInstance;
    private ShapeManager heldPrefab;
    private Text finalScoreText;
    private bool holdUsedThisTurn = false;

    private int score = 0;
    private int linesTotal = 0;
    private int level = 1;

    private bool isGameOver = false;
    private bool isPaused = false;
    private bool isGameStarted = false;

    private static readonly int[] LinePoints = { 0, 100, 300, 500, 800 };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void EnsureGameManagerExists()
    {
        if (FindObjectOfType<GameManager>() != null) return;

        GameObject managerObj = new GameObject("GameManager");
        managerObj.AddComponent<GameManager>();
    }

    private void Awake()
    {
        if (board == null) board = FindObjectOfType<BoardManager>();
        if (board == null)
        {
            GameObject boardObj = new GameObject("BoardManager");
            board = boardObj.AddComponent<BoardManager>();
        }

        if (spawner == null) spawner = FindObjectOfType<SpawnerManager>();
        if (spawner == null)
        {
            GameObject spawnerObj = new GameObject("SpawnerManager");
            spawner = spawnerObj.AddComponent<SpawnerManager>();
        }

        board.transform.position = Vector3.zero;
        spawner.transform.position = new Vector3(board.width / 2f, board.height - 2f, 0f);

        ConfigureCamera();
        PrepareAudio();
        CreateUi();
    }

    private void OnEnable()
    {
        if (board != null)
        {
            board.transform.position = Vector3.zero;
        }

        if (spawner != null)
        {
            spawner.transform.position = new Vector3(board != null ? board.width / 2f : 5f, board != null ? board.height - 2f : 18f, 0f);
        }
    }

    private void Start()
    {
        ResetGameState(false);
        ShowMainMenu();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) && !isGameStarted && !isGameOver)
        {
            StartGame();
        }

        if (!isGameOver && isGameStarted && Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }

        if (isGameOver && Input.GetKeyDown(KeyCode.R))
        {
            RestartGame();
        }
    }

    void StartGame()
    {
        if (board == null) board = FindObjectOfType<BoardManager>();
        if (spawner == null) spawner = FindObjectOfType<SpawnerManager>();

        ResetGameState(true);
        isGameStarted = true;
        isGameOver = false;
        isPaused = false;
        Time.timeScale = 1f;

        HideMainMenu();
        HideGameOverPanel();
        HidePausePanel();

        if (spawner != null)
        {
            spawner.transform.position = new Vector3(board.width / 2f, board.height - 2f, 0f);
        }

        SpawnNext();
    }

    void SpawnNext()
    {
        if (!isGameStarted || isGameOver || spawner == null) return;

        holdUsedThisTurn = false;
        activeItem = spawner.CreateItemsFNC();

        if (activeItem != null)
        {
            activeItem.Init(board, this, CurrentFallInterval());
            if (!board.IsValidPosition(activeItem))
            {
                EndGame();
            }
        }

        UpdateNextPreview();
    }

    public void OnShapeLocked(int rowsCleared)
    {
        if (rowsCleared > 0)
        {
            AddScore(rowsCleared);
            PlaySound(lineClearSound);
        }

        if (board.IsGameOver())
        {
            EndGame();
            return;
        }

        SpawnNext();
    }

    public void RequestHold(ShapeManager current)
    {
        if (!isGameStarted || holdUsedThisTurn || isGameOver) return;
        holdUsedThisTurn = true;

        ShapeManager incomingPrefab = current.SourcePrefab;
        current.DestroyGhost();
        Destroy(current.gameObject);

        if (heldPrefab == null)
        {
            heldPrefab = incomingPrefab;
            activeItem = spawner.CreateItemsFNC();

            if (activeItem != null)
            {
                activeItem.Init(board, this, CurrentFallInterval());
                if (!board.IsValidPosition(activeItem)) EndGame();
            }

            UpdateNextPreview();
        }
        else
        {
            ShapeManager swapped = Instantiate(heldPrefab, spawner.transform.position, Quaternion.identity);
            swapped.SourcePrefab = heldPrefab;
            heldPrefab = incomingPrefab;

            activeItem = swapped;
            swapped.Init(board, this, CurrentFallInterval());

            if (!board.IsValidPosition(swapped))
            {
                EndGame();
            }
        }

        UpdateHoldDisplay();
    }

    void AddScore(int rowsCleared)
    {
        int clamped = Mathf.Clamp(rowsCleared, 0, 4);
        score += LinePoints[clamped] * level;
        linesTotal += rowsCleared;

        int newLevel = 1 + (linesTotal / linesPerLevel);
        if (newLevel != level)
        {
            level = newLevel;
            UpdateLevelUI();
        }

        UpdateScoreUI();
    }

    float CurrentFallInterval()
    {
        return Mathf.Max(minFallInterval, baseFallInterval - (level - 1) * fallIntervalReductionPerLevel);
    }

    void UpdateScoreUI()
    {
        if (scoreText != null) scoreText.text = "Score: " + score;
    }

    void UpdateLevelUI()
    {
        if (levelText != null) levelText.text = "Level: " + level;
    }

    void UpdateNextPreview()
    {
        if (nextPieceDisplaySlot == null || spawner == null) return;

        if (nextPreviewInstance != null) Destroy(nextPreviewInstance);

        ShapeManager nextPrefab = spawner.PeekNextPrefab();
        if (nextPrefab == null) return;

        nextPreviewInstance = Instantiate(nextPrefab.gameObject, nextPieceDisplaySlot.position, Quaternion.identity);
        DisableAsPreview(nextPreviewInstance);
    }

    void UpdateHoldDisplay()
    {
        if (holdDisplaySlot == null) return;

        if (holdPreviewInstance != null) Destroy(holdPreviewInstance);
        if (heldPrefab == null) return;

        holdPreviewInstance = Instantiate(heldPrefab.gameObject, holdDisplaySlot.position, Quaternion.identity);
        DisableAsPreview(holdPreviewInstance);
    }

    void DisableAsPreview(GameObject previewObj)
    {
        ShapeManager sm = previewObj.GetComponent<ShapeManager>();
        if (sm != null) sm.enabled = false;
    }

    void TogglePause()
    {
        if (!isGameStarted || isGameOver) return;

        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;

        if (isPaused)
        {
            ShowPausePanel();
        }
        else
        {
            HidePausePanel();
        }
    }

    void EndGame()
    {
        if (isGameOver) return;
        isGameOver = true;
        isGameStarted = false;
        Time.timeScale = 0f;

        Debug.Log("Game Over. Final score: " + score);
        PlaySound(gameOverSound);
        ShowGameOverPanel();
    }

    void RestartGame()
    {
        Time.timeScale = 1f;
        if (SceneManager.sceneCountInBuildSettings > 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    void PrepareAudio()
    {
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        lineClearSound ??= CreateTone(0.15f, 880f, 0.18f);
        gameOverSound ??= CreateTone(0.35f, 220f, 0.35f, false);
        lockSound ??= CreateTone(0.08f, 330f, 0.12f);
        rotateSound ??= CreateTone(0.05f, 660f, 0.08f);
        hardDropSound ??= CreateTone(0.06f, 500f, 0.1f);
    }

    AudioClip CreateTone(float duration, float frequency, float volume, bool ascending = true)
    {
        int samples = Mathf.CeilToInt(duration * 44100f);
        float[] data = new float[samples];

        for (int i = 0; i < samples; i++)
        {
            float t = i / 44100f;
            float wave = Mathf.Sin(2f * Mathf.PI * frequency * t);
            if (ascending)
            {
                wave *= 1f - (t / duration) * 0.6f;
            }
            data[i] = wave * volume;
        }

        AudioClip clip = AudioClip.Create("tone", samples, 1, 44100, false);
        clip.SetData(data, 0);
        return clip;
    }

    public void PlaySoundEffect(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    void PlaySound(AudioClip clip)
    {
        PlaySoundEffect(clip);
    }

    void ConfigureCamera()
    {
        Camera cam = Camera.main;
        if (cam == null) return;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.04f, 0.05f, 0.08f, 1f);
        cam.orthographic = true;
        cam.orthographicSize = Mathf.Max(board.height / 2f + 3f, board.width / 2f + 2f);
        cam.transform.position = new Vector3(board.width / 2f - 0.5f, board.height / 2f - 0.5f, -10f);
    }

    void CreateUi()
    {
        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject eventSystemObj = new GameObject("EventSystem");
            eventSystemObj.AddComponent<EventSystem>();
            eventSystemObj.AddComponent<StandaloneInputModule>();
        }

        GameObject canvasObj = new GameObject("Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        canvasObj.AddComponent<GraphicRaycaster>();

        GameObject panel = new GameObject("HUD");
        panel.transform.SetParent(canvasObj.transform, false);
        Image bg = panel.AddComponent<Image>();
        bg.color = new Color(0f, 0f, 0f, 0f);

        scoreText = CreateText(panel.transform, "Score: 0", new Vector2(-290f, 190f), 24, TextAnchor.UpperLeft, true);
        levelText = CreateText(panel.transform, "Level: 1", new Vector2(-290f, 150f), 24, TextAnchor.UpperLeft, true);

        Text titleObj = CreateText(panel.transform, "TETRIS", new Vector2(0f, 190f), 42, TextAnchor.UpperCenter, true);
        titleObj.color = new Color(0.95f, 0.95f, 1f, 1f);

        Text hintObj = CreateText(panel.transform, "Arrow keys to move • Space hard drop • C hold", new Vector2(0f, 150f), 18, TextAnchor.UpperCenter, false);
        hintObj.color = new Color(0.8f, 0.85f, 0.95f, 1f);

        mainMenuPanel = CreatePanel(canvasObj.transform, "MainMenu", new Color(0.03f, 0.04f, 0.08f, 0.86f));
        mainMenuPanel.SetActive(false);

        Text title = CreateText(mainMenuPanel.transform, "TETRIS", new Vector2(0f, 80f), 48, TextAnchor.MiddleCenter, true);
        title.color = new Color(0.95f, 0.95f, 1f, 1f);

        Text subtitle = CreateText(mainMenuPanel.transform, "Press Start to begin", new Vector2(0f, 20f), 24, TextAnchor.MiddleCenter, false);
        subtitle.color = new Color(0.8f, 0.85f, 0.95f, 1f);

        Button startButton = CreateButton(mainMenuPanel.transform, "Start", new Vector2(0f, -50f), 26, () => StartGame(), new Color(0.35f, 0.75f, 1f, 1f), Color.white);
        startButton.GetComponentInChildren<Text>().color = Color.white;

        pausePanel = CreatePanel(canvasObj.transform, "PausePanel", new Color(0.03f, 0.04f, 0.08f, 0.86f));
        pausePanel.SetActive(false);
        CreateText(pausePanel.transform, "Paused", new Vector2(0f, 80f), 42, TextAnchor.MiddleCenter, true);
        CreateButton(pausePanel.transform, "Resume", new Vector2(0f, 0f), 24, () => TogglePause(), new Color(0.35f, 0.75f, 1f, 1f), Color.white);
        CreateButton(pausePanel.transform, "Restart", new Vector2(0f, -60f), 24, () => RestartGame(), new Color(0.95f, 0.95f, 0.95f, 1f), Color.black);

        gameOverPanel = CreatePanel(canvasObj.transform, "GameOverPanel", new Color(0.03f, 0.04f, 0.08f, 0.9f));
        gameOverPanel.SetActive(false);
        CreateText(gameOverPanel.transform, "Game Over", new Vector2(0f, 80f), 42, TextAnchor.MiddleCenter, true);
        finalScoreText = CreateText(gameOverPanel.transform, "Score: 0", new Vector2(0f, 20f), 24, TextAnchor.MiddleCenter, false);
        CreateButton(gameOverPanel.transform, "Play Again", new Vector2(0f, -50f), 24, () => RestartGame(), new Color(1f, 0.45f, 0.45f, 1f), Color.white);

        this.scoreText = scoreText;
        this.levelText = levelText;
        this.gameOverPanel = gameOverPanel;
        this.pausePanel = pausePanel;
        this.mainMenuPanel = mainMenuPanel;
    }

    Text CreateText(Transform parent, string text, Vector2 anchoredPosition, int fontSize, TextAnchor alignment, bool strong)
    {
        GameObject obj = new GameObject(text + "_Text");
        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.sizeDelta = new Vector2(500f, 60f);
        rect.anchoredPosition = anchoredPosition;

        Text uiText = obj.AddComponent<Text>();
        uiText.text = text;
        uiText.font = GetSafeFont();
        uiText.fontSize = fontSize;
        uiText.alignment = alignment;
        uiText.color = strong ? new Color(0.95f, 0.95f, 1f, 1f) : new Color(0.82f, 0.86f, 0.95f, 1f);
        uiText.supportRichText = true;
        return uiText;
    }

    GameObject CreatePanel(Transform parent, string name, Color color)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(parent, false);
        RectTransform rect = panel.AddComponent<RectTransform>();
        rect.sizeDelta = new Vector2(800f, 500f);
        rect.anchoredPosition = Vector2.zero;
        Image image = panel.AddComponent<Image>();
        image.color = color;
        return panel;
    }

    Button CreateButton(Transform parent, string buttonText, Vector2 anchoredPosition, int fontSize, UnityEngine.Events.UnityAction onClick, Color buttonColor, Color textColor)
    {
        GameObject btnObj = new GameObject(buttonText + "_Button");
        btnObj.transform.SetParent(parent, false);

        RectTransform rect = btnObj.AddComponent<RectTransform>();
        rect.sizeDelta = new Vector2(220f, 60f);
        rect.anchoredPosition = anchoredPosition;

        Image img = btnObj.AddComponent<Image>();
        img.color = buttonColor;

        Button btn = btnObj.AddComponent<Button>();
        btn.onClick.AddListener(onClick);

        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(btnObj.transform, false);
        Text txt = textObj.AddComponent<Text>();
        txt.text = buttonText;
        txt.font = GetSafeFont();
        txt.fontSize = fontSize;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = textColor;

        RectTransform textRect = txt.GetComponent<RectTransform>();
        textRect.sizeDelta = new Vector2(220f, 60f);
        textRect.anchoredPosition = Vector2.zero;
        return btn;
    }

    Font GetSafeFont()
    {
        Font fallback = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (fallback != null) return fallback;

        return Font.CreateDynamicFontFromOSFont("Arial", 16);
    }

    void ShowMainMenu()
    {
        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(true);
        }
    }

    void HideMainMenu()
    {
        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(false);
        }
    }

    void ShowPausePanel()
    {
        if (pausePanel != null) pausePanel.SetActive(true);
    }

    void HidePausePanel()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    void ShowGameOverPanel()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            if (finalScoreText != null) finalScoreText.text = "Score: " + score;
        }
    }

    void HideGameOverPanel()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    void ResetGameState(bool clearBoard)
    {
        isGameOver = false;
        isPaused = false;
        isGameStarted = false;
        holdUsedThisTurn = false;
        score = 0;
        linesTotal = 0;
        level = 1;
        heldPrefab = null;
        activeItem = null;

        if (nextPreviewInstance != null) { Destroy(nextPreviewInstance); nextPreviewInstance = null; }
        if (holdPreviewInstance != null) { Destroy(holdPreviewInstance); holdPreviewInstance = null; }

        if (clearBoard && board != null)
        {
            board.ResetBoard();
        }

        foreach (ShapeManager shape in FindObjectsOfType<ShapeManager>())
        {
            if (shape != null && shape.gameObject != null && shape.gameObject.scene.isLoaded)
            {
                if (shape.gameObject.name.Contains("_Template")) continue;
                Destroy(shape.gameObject);
            }
        }

        UpdateScoreUI();
        UpdateLevelUI();
    }
}
