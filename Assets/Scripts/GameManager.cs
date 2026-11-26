/*using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Whole Sudoku game in one script: Start screen -> Game -> Congratulations.
/// Levels (2x2, 2x3, 3x3), Normal/Timed mode, Easy..Master or Auto difficulty, Check button.
/// </summary>
public class GameManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject startPanel;
    public GameObject gamePanel;
    public GameObject winPanel;

    [Header("Grid")]
    public RectTransform gridRoot;        // object that has a Grid Layout Group
    public TMP_InputField cellPrefab;     // the Cell prefab

    [Header("Dropdowns: put the START panel one first, the WIN panel one second")]
    public List<TMP_Dropdown> levelDropdowns;
    public List<TMP_Dropdown> modeDropdowns;
    public List<TMP_Dropdown> difficultyDropdowns;

    [Header("Texts")]
    public TMP_Text infoText;             // "Level 3 ... Normal | Auto"
    public TMP_Text statsText;            // "Completed: 2 | Hard"
    public TMP_Text timeText;             // "Time left: 04:30"
    public TMP_Text statusText;           // "Not correct - try again!"
    public TMP_Text winStatsText;         // on the Congratulations screen

    [Header("Buttons")]
    public Button playButton;
    public Button checkButton;
    public Button newButton;
    public Button menuButton;
    public Button quitButton;
    public Button restartButton;
    public Button winQuitButton;

    // ---------- settings data ----------
    static readonly string[] LevelNames ={ "Level 1: 2x2 (4x4 grid)", "Level 2: 2x3 (6x6 grid)", "Level 3: 3x3 (9x9 grid)" };
    static readonly int[,] Boxes = { { 2, 2 }, { 2, 3 }, { 3, 3 } };
    static readonly string[] ModeNames = { "Normal (no time limit)", "Timed (time limit)" };
    static readonly string[] DifficultyNames = { "Easy", "Medium", "Hard", "Expert", "Master" };
    static readonly string[] DifficultyItems = { "Auto (rises as you win)", "Easy", "Medium", "Hard", "Expert", "Master" };

    // empty cells per difficulty step (Easy .. Master)
    static readonly int[] Remove4x4 = { 6, 7, 9, 10, 12 };
    static readonly int[] Remove6x6 = { 14, 15, 16, 17, 18 };
    static readonly int[] Remove9x9 = { 40, 47, 55, 62, 70 };   // 70 can't stay unique; generator gets as close as it can

    // ---------- state ----------
    readonly SudokuGenerator gen = new SudokuGenerator();
    TMP_InputField[,] cells;
    int completed;
    float remaining;
    bool timerRunning;

    int Level => levelDropdowns[0].value;
    bool Timed => modeDropdowns[0].value == 1;
    int Difficulty => difficultyDropdowns[0].value - 1;            // -1 = Auto
    int Tier => Difficulty < 0 ? Mathf.Min(completed, 4) : Difficulty;

    // ---------- setup ----------
    void Awake()
    {
        SetupDropdowns(levelDropdowns, LevelNames, 2);              // default: Level 3
        SetupDropdowns(modeDropdowns, ModeNames, 0);                // default: Normal
        SetupDropdowns(difficultyDropdowns, DifficultyItems, 0);    // default: Auto

        playButton.onClick.AddListener(StartNewGame);
        checkButton.onClick.AddListener(CheckBoard);
        newButton.onClick.AddListener(StartNewGame);
        menuButton.onClick.AddListener(() => ShowPanel(startPanel));
        quitButton.onClick.AddListener(QuitGame);
        restartButton.onClick.AddListener(StartNewGame);
        winQuitButton.onClick.AddListener(QuitGame);

        ShowPanel(startPanel);
    }

    // fills every dropdown in the list and keeps them in sync (start panel <-> win panel)
    void SetupDropdowns(List<TMP_Dropdown> list, string[] items, int defaultIndex)
    {
        foreach (var d in list)
        {
            d.ClearOptions();
            d.AddOptions(new List<string>(items));
            d.SetValueWithoutNotify(defaultIndex);
            d.onValueChanged.AddListener(v =>
            {
                foreach (var other in list) other.SetValueWithoutNotify(v);
            });
        }
    }

    void ShowPanel(GameObject p)
    {
        startPanel.SetActive(p == startPanel);
        gamePanel.SetActive(p == gamePanel);
        winPanel.SetActive(p == winPanel);
        if (p != gamePanel) timerRunning = false;
    }

    // ---------- game flow ----------
    void StartNewGame()
    {
        ShowPanel(gamePanel);
        Canvas.ForceUpdateCanvases();           // so gridRoot has its real size

        int br = Boxes[Level, 0], bc = Boxes[Level, 1];
        gen.Generate(br, bc, CluesToRemove(br * bc));

        BuildGrid();
        LoadPuzzle();
        UpdateTexts();
        StartTimer();
    }

    int CluesToRemove(int n)
    {
        int[] table = n == 4 ? Remove4x4 : n == 6 ? Remove6x6 : Remove9x9;
        return table[Tier];
    }

    void BuildGrid()
    {
        foreach (Transform child in gridRoot) Destroy(child.gameObject);

        int n = gen.N, br = gen.BoxRows, bc = gen.BoxCols;
        var layout = gridRoot.GetComponent<GridLayoutGroup>();
        layout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        layout.constraintCount = n;
        float size = Mathf.Min(gridRoot.rect.width, gridRoot.rect.height) / n;
        layout.cellSize = new Vector2(size, size);

        cells = new TMP_InputField[n, n];
        for (int r = 0; r < n; r++)
            for (int c = 0; c < n; c++)
            {
                var input = Instantiate(cellPrefab, gridRoot);
                input.characterLimit = 1;
                input.onValidateInput = (text, index, ch) => (ch >= '1' && ch <= (char)('0' + n)) ? ch : '\0';
                input.textComponent.alignment = TextAlignmentOptions.Center;
                input.textComponent.fontSize = size * 0.55f;

                // shade boxes like a chessboard so the 2x2 / 2x3 / 3x3 blocks are visible
                bool dark = ((r / br) + (c / bc)) % 2 == 0;
                if (input.targetGraphic is Image img)
                    img.color = dark ? Color.white : new Color(0.84f, 0.89f, 1f);

                cells[r, c] = input;
            }
    }

    // puts the puzzle on the board - used for a new game AND for replaying the same level
    void LoadPuzzle()
    {
        for (int r = 0; r < gen.N; r++)
            for (int c = 0; c < gen.N; c++)
            {
                var input = cells[r, c];
                int v = gen.Puzzle[r, c];
                input.text = v == 0 ? "" : v.ToString();
                input.readOnly = v != 0;
                input.textComponent.fontStyle = v != 0 ? FontStyles.Bold : FontStyles.Normal;
                input.textComponent.color = v != 0 ? Color.black : new Color(0.12f, 0.31f, 0.78f);
            }
        statusText.text = "";
    }

    void CheckBoard()
    {
        int n = gen.N;
        var b = new int[n, n];
        for (int r = 0; r < n; r++)
            for (int c = 0; c < n; c++)
                int.TryParse(cells[r, c].text, out b[r, c]);

        bool correct = true;
        for (int r = 0; r < n && correct; r++)
            for (int c = 0; c < n && correct; c++)
                if (b[r, c] == 0 || !gen.IsSafe(b, r, c, b[r, c])) correct = false;

        if (correct)
        {
            completed++;
            UpdateTexts();
            ShowPanel(winPanel);
        }
        else
        {
            LoadPuzzle();                                   // replay the SAME level
            statusText.text = "Not correct - try this level again!";
            StartTimer();
        }
    }

    // ---------- timer ----------
    int TimeLimitSeconds()
    {
        int baseSec = gen.N == 4 ? 120 : gen.N == 6 ? 300 : 900;
        return Mathf.FloorToInt(baseSec * (1f - 0.1f * Tier));
    }

    void StartTimer()
    {
        timerRunning = Timed;
        if (Timed) remaining = TimeLimitSeconds();
        UpdateTimeText();
    }

    void Update()
    {
        if (!timerRunning) return;
        remaining -= Time.deltaTime;
        if (remaining <= 0f)
        {
            LoadPuzzle();                                   // time up: replay the SAME level
            statusText.text = "Time's up! Try this level again!";
            StartTimer();
            return;
        }
        UpdateTimeText();
    }

    void UpdateTimeText()
    {
        if (!Timed) { timeText.text = "No time limit"; timeText.color = Color.gray; return; }
        int s = Mathf.CeilToInt(remaining);
        timeText.text = $"Time left: {s / 60:00}:{s % 60:00}";
        timeText.color = s <= 10 ? Color.red : new Color(0.16f, 0.27f, 0.55f);
    }

    // ---------- texts ----------
    void UpdateTexts()
    {
        infoText.text = $"{LevelNames[Level]}\n{(Timed ? "Timed" : "Normal")}  |  " +
                        $"{(Difficulty < 0 ? "Auto" : DifficultyNames[Difficulty])}";
        statsText.text = $"Completed: {completed}  |  {DifficultyNames[Tier]}";
        winStatsText.text = Difficulty < 0
            ? $"Games completed: {completed}  -  Next difficulty: {DifficultyNames[Tier]}"
            : $"Games completed: {completed}  -  Difficulty: {DifficultyNames[Tier]}";
    }

    void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;    // stops Play mode in the editor
#else
        Application.Quit();
#endif
    }
}
*/
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Whole Sudoku game in one script: Start screen -> Game -> Congratulations.
/// Levels (2x2, 2x3, 3x3), Normal/Timed mode, Easy..Master or Auto difficulty, Check button.
/// </summary>
public class GameManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject startPanel;
    public GameObject gamePanel;
    public GameObject winPanel;

    [Header("Grid")]
    public RectTransform gridRoot;        // object that has a Grid Layout Group
    public TMP_InputField cellPrefab;     // the Cell prefab

    [Header("Dropdowns: put the START panel one first, the WIN panel one second")]
    public List<TMP_Dropdown> levelDropdowns;
    public List<TMP_Dropdown> modeDropdowns;
    public List<TMP_Dropdown> difficultyDropdowns;

    [Header("Texts")]
    public TMP_Text infoText;             // "Level 3 ... Normal | Auto"
    public TMP_Text statsText;            // "Completed: 2 | Hard"
    public TMP_Text timeText;             // "Time left: 04:30"
    public TMP_Text statusText;           // "Not correct - try again!"
    public TMP_Text winStatsText;         // on the Congratulations screen

    [Header("Buttons")]
    public Button playButton;
    public Button checkButton;
    public Button newButton;
    public Button menuButton;
    public Button quitButton;
    public Button restartButton;
    public Button winQuitButton;
    public Button autoSolveButton;        // only visible in Normal mode

    // ---------- settings data ----------
    static readonly string[] LevelNames =
        { "Level 1: 2x2 (4x4 grid)", "Level 2: 2x3 (6x6 grid)", "Level 3: 3x3 (9x9 grid)" };
    static readonly int[,] Boxes = { { 2, 2 }, { 2, 3 }, { 3, 3 } };
    static readonly string[] ModeNames = { "Normal (no time limit)", "Timed (time limit)" };
    static readonly string[] DifficultyNames = { "Easy", "Medium", "Hard", "Expert", "Master" };
    static readonly string[] DifficultyItems =
        { "Auto (rises as you win)", "Easy", "Medium", "Hard", "Expert", "Master" };

    // empty cells per difficulty step (Easy .. Master)
    static readonly int[] Remove4x4 = { 6, 7, 9, 10, 12 };
    static readonly int[] Remove6x6 = { 14, 15, 16, 17, 18 };
    static readonly int[] Remove9x9 = { 40, 47, 55, 62, 70 };   // 70 can't stay unique; generator gets as close as it can

    // ---------- state ----------
    readonly SudokuGenerator gen = new SudokuGenerator();
    TMP_InputField[,] cells;
    int completed;
    float remaining;
    float elapsed;               // Normal mode: stopwatch (counts up)
    bool timerRunning;

    int Level => levelDropdowns[0].value;
    bool Timed => modeDropdowns[0].value == 1;
    int Difficulty => difficultyDropdowns[0].value - 1;            // -1 = Auto
    int Tier => Difficulty < 0 ? Mathf.Min(completed, 4) : Difficulty;

    // ---------- setup ----------
    void Awake()
    {
        SetupDropdowns(levelDropdowns, LevelNames, 2);              // default: Level 3
        SetupDropdowns(modeDropdowns, ModeNames, 0);                // default: Normal
        SetupDropdowns(difficultyDropdowns, DifficultyItems, 0);    // default: Auto

        playButton.onClick.AddListener(StartNewGame);
        checkButton.onClick.AddListener(CheckBoard);
        newButton.onClick.AddListener(StartNewGame);
        menuButton.onClick.AddListener(() => ShowPanel(startPanel));
        quitButton.onClick.AddListener(QuitGame);
        restartButton.onClick.AddListener(StartNewGame);
        winQuitButton.onClick.AddListener(QuitGame);
        autoSolveButton.onClick.AddListener(AutoSolve);

        ShowPanel(startPanel);
    }

    // fills every dropdown in the list and keeps them in sync (start panel <-> win panel)
    void SetupDropdowns(List<TMP_Dropdown> list, string[] items, int defaultIndex)
    {
        foreach (var d in list)
        {
            d.ClearOptions();
            d.AddOptions(new List<string>(items));
            d.SetValueWithoutNotify(defaultIndex);
            d.onValueChanged.AddListener(v =>
            {
                foreach (var other in list) other.SetValueWithoutNotify(v);
            });
        }
    }

    void ShowPanel(GameObject p)
    {
        startPanel.SetActive(p == startPanel);
        gamePanel.SetActive(p == gamePanel);
        winPanel.SetActive(p == winPanel);
        if (p != gamePanel) timerRunning = false;
    }

    // ---------- game flow ----------
    void StartNewGame()
    {
        ShowPanel(gamePanel);
        Canvas.ForceUpdateCanvases();           // so gridRoot has its real size

        int br = Boxes[Level, 0], bc = Boxes[Level, 1];
        gen.Generate(br, bc, CluesToRemove(br * bc));

        BuildGrid();
        LoadPuzzle();
        UpdateTexts();
        StartTimer();
    }

    int CluesToRemove(int n)
    {
        int[] table = n == 4 ? Remove4x4 : n == 6 ? Remove6x6 : Remove9x9;
        return table[Tier];
    }

    void BuildGrid()
    {
        foreach (Transform child in gridRoot) Destroy(child.gameObject);

        int n = gen.N, br = gen.BoxRows, bc = gen.BoxCols;
        var layout = gridRoot.GetComponent<GridLayoutGroup>();
        layout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        layout.constraintCount = n;
        float size = Mathf.Min(gridRoot.rect.width, gridRoot.rect.height) / n;
        layout.cellSize = new Vector2(size, size);

        cells = new TMP_InputField[n, n];
        for (int r = 0; r < n; r++)
            for (int c = 0; c < n; c++)
            {
                var input = Instantiate(cellPrefab, gridRoot);
                input.characterLimit = 1;
                input.onValidateInput = (text, index, ch) => (ch >= '1' && ch <= (char)('0' + n)) ? ch : '\0';
                input.textComponent.alignment = TextAlignmentOptions.Center;
                input.textComponent.fontSize = size * 0.55f;

                // shade boxes like a chessboard so the 2x2 / 2x3 / 3x3 blocks are visible
                bool dark = ((r / br) + (c / bc)) % 2 == 0;
                if (input.targetGraphic is Image img)
                    img.color = dark ? Color.white : new Color(0.84f, 0.89f, 1f);

                cells[r, c] = input;
            }
    }

    // puts the puzzle on the board - used for a new game AND for replaying the same level
    void LoadPuzzle()
    {
        for (int r = 0; r < gen.N; r++)
            for (int c = 0; c < gen.N; c++)
            {
                var input = cells[r, c];
                int v = gen.Puzzle[r, c];
                input.text = v == 0 ? "" : v.ToString();
                input.readOnly = v != 0;
                input.textComponent.fontStyle = v != 0 ? FontStyles.Bold : FontStyles.Normal;
                input.textComponent.color = v != 0 ? Color.black : new Color(0.12f, 0.31f, 0.78f);
            }
        statusText.text = "";
    }

    // Fills every empty cell with the correct number (Normal mode only). Press Check afterwards.
    void AutoSolve()
    {
        if (Timed) return;
        for (int r = 0; r < gen.N; r++)
            for (int c = 0; c < gen.N; c++)
                if (!cells[r, c].readOnly)
                    cells[r, c].text = gen.Solution[r, c].ToString();
        statusText.text = "Board filled - press Check.";
    }

    void CheckBoard()
    {
        int n = gen.N;
        var b = new int[n, n];
        for (int r = 0; r < n; r++)
            for (int c = 0; c < n; c++)
                int.TryParse(cells[r, c].text, out b[r, c]);

        bool correct = true;
        for (int r = 0; r < n && correct; r++)
            for (int c = 0; c < n && correct; c++)
                if (b[r, c] == 0 || !gen.IsSafe(b, r, c, b[r, c])) correct = false;

        if (correct)
        {
            completed++;
            UpdateTexts();
            ShowPanel(winPanel);
        }
        else
        {
            LoadPuzzle();                                   // replay the SAME level
            statusText.text = "Not correct - try this level again!";
            StartTimer();
        }
    }

    // ---------- timer ----------
    int TimeLimitSeconds()
    {
        int baseSec = gen.N == 4 ? 120 : gen.N == 6 ? 300 : 900;
        return Mathf.FloorToInt(baseSec * (1f - 0.1f * Tier));
    }

    void StartTimer()
    {
        timerRunning = true;                               // Timed = countdown, Normal = stopwatch
        autoSolveButton.gameObject.SetActive(!Timed);      // Auto Solve: Normal mode only
        elapsed = 0f;
        if (Timed) remaining = TimeLimitSeconds();
        UpdateTimeText();
    }

    void Update()
    {
        if (!timerRunning) return;

        if (!Timed)                                         // Normal mode: no limit, just count up
        {
            elapsed += Time.deltaTime;
            UpdateTimeText();
            return;
        }

        remaining -= Time.deltaTime;
        if (remaining <= 0f)
        {
            LoadPuzzle();                                   // time up: replay the SAME level
            statusText.text = "Time's up! Try this level again!";
            StartTimer();
            return;
        }
        UpdateTimeText();
    }

    void UpdateTimeText()
    {
        if (!Timed)
        {
            int e = Mathf.FloorToInt(elapsed);
            timeText.text = $"Time: {e / 60:00}:{e % 60:00}";
            timeText.color = new Color(0.16f, 0.27f, 0.55f);
            return;
        }
        int s = Mathf.CeilToInt(remaining);
        timeText.text = $"Time left: {s / 60:00}:{s % 60:00}";
        timeText.color = s <= 10 ? Color.red : new Color(0.16f, 0.27f, 0.55f);
    }

    // ---------- texts ----------
    void UpdateTexts()
    {
        infoText.text = $"{LevelNames[Level]}\n{(Timed ? "Timed" : "Normal")}  |  " +
                        $"{(Difficulty < 0 ? "Auto" : DifficultyNames[Difficulty])}";
        statsText.text = $"Completed: {completed}  |  {DifficultyNames[Tier]}";
        winStatsText.text = Difficulty < 0
            ? $"Games completed: {completed}  -  Next difficulty: {DifficultyNames[Tier]}"
            : $"Games completed: {completed}  -  Difficulty: {DifficultyNames[Tier]}";
    }

    void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;    // stops Play mode in the editor
#else
        Application.Quit();
#endif
    }
}