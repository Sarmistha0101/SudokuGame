#if UNITY_EDITOR
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem.UI;
#endif

/// <summary>
/// One click builds the whole Sudoku scene: menu  Sudoku > Build Scene
/// (Canvas, 3 panels, dropdowns, buttons, Cell prefab, GameManager - all wired up).
/// </summary>
public static class SudokuSceneBuilder
{
    static TMP_DefaultControls.Resources res;

    [MenuItem("Sudoku/Build Scene")]
    public static void Build()
    {
        if (TMP_Settings.instance == null)
        {
            EditorUtility.DisplayDialog("TextMeshPro needed",
                "Run  Window > TextMeshPro > Import TMP Essential Resources  first, then choose  Sudoku > Build Scene  again.", "OK");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        res = LoadResources();

        // ----- camera, canvas, event system -----
        var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
        var cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.96f, 0.97f, 0.98f);
        camGo.AddComponent<AudioListener>();

        var canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        var esGo = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        esGo.AddComponent<InputSystemUIInputModule>();
#else
        esGo.AddComponent<StandaloneInputModule>();
#endif

        Transform canvas = canvasGo.transform;
        Color blue = new Color(0.16f, 0.27f, 0.55f);
        Color green = new Color(0.18f, 0.63f, 0.35f);
        Color btnBlue = new Color(0.27f, 0.44f, 0.78f);
        Color red = new Color(0.78f, 0.27f, 0.27f);
        Color grey = new Color(0.5f, 0.55f, 0.63f);

        // ================= Start panel =================
        var start = Panel(canvas, "StartPanel", new Color(0.96f, 0.97f, 0.98f));
        Text(start, "Title", "SUDOKU", 140, new Vector2(0, -230), new Vector2(1000, 220), blue, FontStyles.Bold);
        Text(start, "LevelLabel", "Select a level", 42, new Vector2(0, -480), new Vector2(800, 60), grey);
        var lvlStart = Dropdown(start, "LevelDropdown_Start", new Vector2(0, -550), new Vector2(800, 100));
        Text(start, "ModeLabel", "Select a mode", 42, new Vector2(0, -700), new Vector2(800, 60), grey);
        var modeStart = Dropdown(start, "ModeDropdown_Start", new Vector2(0, -770), new Vector2(800, 100));
        Text(start, "DiffLabel", "Select difficulty", 42, new Vector2(0, -920), new Vector2(800, 60), grey);
        var diffStart = Dropdown(start, "DifficultyDropdown_Start", new Vector2(0, -990), new Vector2(800, 100));
        var play = Button(start, "PlayButton", "Play", green, new Vector2(0, -1250), new Vector2(500, 150));

        // ================= Game panel =================
        var game = Panel(canvas, "GamePanel", new Color(0.96f, 0.97f, 0.98f));
        var info = Text(game, "InfoText", "", 36, new Vector2(0, -30), new Vector2(1000, 110), grey, FontStyles.Bold);
        var stats = Text(game, "StatsText", "", 40, new Vector2(0, -145), new Vector2(1000, 60), blue, FontStyles.Bold);
        var time = Text(game, "TimeText", "", 44, new Vector2(0, -210), new Vector2(1000, 60), blue, FontStyles.Bold);

        var gridGo = new GameObject("GridRoot", typeof(RectTransform), typeof(Image), typeof(GridLayoutGroup));
        gridGo.transform.SetParent(game, false);
        Place((RectTransform)gridGo.transform, new Vector2(0, -290), new Vector2(1000, 1000));
        gridGo.GetComponent<Image>().color = new Color(0.25f, 0.3f, 0.4f);
        var layout = gridGo.GetComponent<GridLayoutGroup>();
        layout.spacing = Vector2.zero;
        layout.startCorner = GridLayoutGroup.Corner.UpperLeft;
        layout.startAxis = GridLayoutGroup.Axis.Horizontal;
        layout.childAlignment = TextAnchor.UpperLeft;

        var status = Text(game, "StatusText", "", 42, new Vector2(0, -1320), new Vector2(1000, 70), red, FontStyles.Bold);
        var check = Button(game, "CheckButton", "Check", green, new Vector2(-375, -1440), new Vector2(230, 120));
        var newB = Button(game, "NewButton", "New", btnBlue, new Vector2(-125, -1440), new Vector2(230, 120));
        var menu = Button(game, "MenuButton", "Menu", grey, new Vector2(125, -1440), new Vector2(230, 120));
        var quit = Button(game, "QuitButton", "Quit", red, new Vector2(375, -1440), new Vector2(230, 120));

        // ================= Win panel =================
        var win = Panel(canvas, "WinPanel", new Color(0.93f, 0.98f, 0.94f));
        Text(win, "CongratsText", "Congratulations!", 100, new Vector2(0, -230), new Vector2(1040, 200), green, FontStyles.Bold);
        var winStats = Text(win, "WinStatsText", "", 40, new Vector2(0, -470), new Vector2(1000, 70), blue, FontStyles.Bold);
        Text(win, "PickLabel", "Pick level, mode and difficulty:", 42, new Vector2(0, -600), new Vector2(1000, 60), grey);
        var lvlWin = Dropdown(win, "LevelDropdown_Win", new Vector2(0, -680), new Vector2(800, 100));
        var modeWin = Dropdown(win, "ModeDropdown_Win", new Vector2(0, -810), new Vector2(800, 100));
        var diffWin = Dropdown(win, "DifficultyDropdown_Win", new Vector2(0, -940), new Vector2(800, 100));
        var restart = Button(win, "RestartButton", "Restart", btnBlue, new Vector2(-230, -1200), new Vector2(420, 140));
        var winQuit = Button(win, "WinQuitButton", "Quit", red, new Vector2(230, -1200), new Vector2(420, 140));

        // ================= Cell prefab =================
        var cellPrefab = MakeCellPrefab();

        // ================= GameManager (wire everything) =================
        var gm = new GameObject("GameManager").AddComponent<GameManager>();
        gm.startPanel = start.gameObject;
        gm.gamePanel = game.gameObject;
        gm.winPanel = win.gameObject;
        gm.gridRoot = (RectTransform)gridGo.transform;
        gm.cellPrefab = cellPrefab;
        gm.levelDropdowns = new List<TMP_Dropdown> { lvlStart, lvlWin };
        gm.modeDropdowns = new List<TMP_Dropdown> { modeStart, modeWin };
        gm.difficultyDropdowns = new List<TMP_Dropdown> { diffStart, diffWin };
        gm.infoText = info; gm.statsText = stats; gm.timeText = time;
        gm.statusText = status; gm.winStatsText = winStats;
        gm.playButton = play; gm.checkButton = check; gm.newButton = newB;
        gm.menuButton = menu; gm.quitButton = quit;
        gm.restartButton = restart; gm.winQuitButton = winQuit;

        // Only the start panel is visible in the editor view
        game.gameObject.SetActive(false);
        win.gameObject.SetActive(false);

        // ----- save scene -----
        EnsureFolder("Assets/Scenes");
        const string scenePath = "Assets/Scenes/SudokuScene.unity";
        EditorSceneManager.SaveScene(scene, scenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };

        EditorUtility.DisplayDialog("Sudoku", "Scene built and saved!\n\nSet the Game view to 9:16 Portrait and press Play.", "OK");
    }

    // ---------- helpers ----------
    static TMP_DefaultControls.Resources LoadResources()
    {
        return new TMP_DefaultControls.Resources
        {
            standard = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd"),
            background = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd"),
            inputField = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/InputFieldBackground.psd"),
            knob = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd"),
            checkmark = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Checkmark.psd"),
            dropdown = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/DropdownArrow.psd"),
            mask = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UIMask.psd")
        };
    }

    static void EnsureFolder(string path)
    {
        if (!AssetDatabase.IsValidFolder(path))
            AssetDatabase.CreateFolder("Assets", path.Substring("Assets/".Length));
    }

    // anchors an element to the top-centre and positions it (y is negative = downwards)
    static void Place(RectTransform rt, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    static RectTransform Panel(Transform parent, string name, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        go.GetComponent<Image>().color = color;
        return rt;
    }

    static TMP_Text Text(Transform parent, string name, string text, float size, Vector2 pos, Vector2 sz,
                         Color color, FontStyles style = FontStyles.Normal)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var t = go.AddComponent<TextMeshProUGUI>();
        t.text = text; t.fontSize = size; t.color = color;
        t.alignment = TextAlignmentOptions.Center;
        t.fontStyle = style;
        t.raycastTarget = false;
        Place((RectTransform)go.transform, pos, sz);
        return t;
    }

    static Button Button(Transform parent, string name, string label, Color color, Vector2 pos, Vector2 size)
    {
        var go = TMP_DefaultControls.CreateButton(res);
        go.name = name;
        go.transform.SetParent(parent, false);
        Place((RectTransform)go.transform, pos, size);
        go.GetComponent<Image>().color = color;
        var t = go.GetComponentInChildren<TMP_Text>();
        t.text = label; t.fontSize = 48; t.fontStyle = FontStyles.Bold; t.color = Color.white;
        return go.GetComponent<Button>();
    }

    static TMP_Dropdown Dropdown(Transform parent, string name, Vector2 pos, Vector2 size)
    {
        var go = TMP_DefaultControls.CreateDropdown(res);
        go.name = name;
        go.transform.SetParent(parent, false);
        Place((RectTransform)go.transform, pos, size);
        var dd = go.GetComponent<TMP_Dropdown>();
        dd.captionText.fontSize = 40;
        dd.itemText.fontSize = 40;
        dd.template.sizeDelta = new Vector2(0, 460);
        var item = (RectTransform)dd.itemText.transform.parent;
        item.sizeDelta = new Vector2(item.sizeDelta.x, 80);
        return dd;
    }

    static TMP_InputField MakeCellPrefab()
    {
        var go = TMP_DefaultControls.CreateInputField(res);
        go.name = "Cell";
        var input = go.GetComponent<TMP_InputField>();
        if (input.placeholder is TMP_Text ph) ph.text = "";
        input.textComponent.alignment = TextAlignmentOptions.Center;
        EnsureFolder("Assets/Prefabs");
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/Cell.prefab");
        Object.DestroyImmediate(go);
        return prefab.GetComponent<TMP_InputField>();
    }
}
#endif
