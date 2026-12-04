using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

#if UNITY_EDITOR
using UnityEditor;
#endif

public sealed class CheckmateExpressFrontEnd : MonoBehaviour
{
    private const string HasProgressKey = "CheckmateExpress.HasProgress";
    private const string LastLevelKey = "CheckmateExpress.LastLevel";
    private const string VolumeKey = "CheckmateExpress.MasterVolume";
    private const string FullscreenKey = "CheckmateExpress.Fullscreen";
    private const string ResolutionWidthKey = "CheckmateExpress.ResolutionWidth";
    private const string ResolutionHeightKey = "CheckmateExpress.ResolutionHeight";

    private static readonly string[] LevelNames =
    {
        "First Departure",
        "Dead End",
        "Diagonal Line",
        "Junction Box",
        "Riding the Ground",
        "The Knight Shift",
        "Two-Engine Mate",
        "Royal Timetable"
    };

    private static readonly string[] LevelLessons =
    {
        "Sliding Rook tiles",
        "Buffer stops block escape",
        "Bishop tile movement",
        "Flipping switches",
        "Moving track carries trains",
        "Knight tile jumps",
        "Two trains, one plan",
        "Everything on the line"
    };

    private static readonly Color Ink = HexColor("#263746");
    private static readonly Color Cream = HexColor("#FFF8E9");
    private static readonly Color Paper = HexColor("#F2E6CF");
    private static readonly Color Rust = HexColor("#B96436");
    private static readonly Color Gold = HexColor("#E2A848");
    private static readonly Color Navy = HexColor("#233447");
    private static readonly Color Muted = HexColor("#63717B");

    [SerializeField] private Canvas canvasRoot;
    [SerializeField] private TMP_FontAsset displayFont;
    [SerializeField] private Sprite panelFrame;
    [SerializeField] private Sprite primaryButton;
    [SerializeField] private Sprite playIcon;
    [SerializeField] private Sprite levelsIcon;
    [SerializeField] private Sprite settingsIcon;
    [SerializeField] private Sprite homeIcon;
    [SerializeField] private Sprite backIcon;
    [SerializeField] private Sprite soundIcon;
    [SerializeField] private Sprite displayIcon;
    [SerializeField] private GameObject sliderPrefab;
    [SerializeField] private InputActionAsset inputActions;

    private GameObject menuScreen;
    private GameObject levelScreen;
    private GameObject optionsScreen;
    private GameObject placeholderScreen;
    private Slider volumeSlider;
    private Button continueButton;
    private TMP_Text continueHint;
    private TMP_Text resolutionLabel;
    private TMP_Text fullscreenLabel;
    private TMP_Text placeholderRoute;
    private TMP_Text placeholderTitle;
    private EventSystem eventSystem;
    private InputAction cancelAction;
    private readonly List<InputActionReference> runtimeActionReferences = new List<InputActionReference>();
    private readonly List<Vector2Int> availableResolutions = new List<Vector2Int>();
    private int selectedLevel;
    private int resolutionIndex;
    private bool isFullscreen;

    private void Awake()
    {
        if (canvasRoot == null)
        {
            BuildSceneUI();
        }

        CacheSceneReferences();
        EnsureEventSystem();
        BindButtons();
        LoadSettings();
        ShowMenu();

        if (cancelAction != null)
        {
            cancelAction.performed += OnCancelPerformed;
        }
    }

    private void OnDestroy()
    {
        if (cancelAction != null)
        {
            cancelAction.performed -= OnCancelPerformed;
        }

        for (int i = 0; i < runtimeActionReferences.Count; i++)
        {
            if (runtimeActionReferences[i] != null)
            {
                Destroy(runtimeActionReferences[i]);
            }
        }
    }

    public void BuildSceneUI()
    {
        if (canvasRoot != null)
        {
            return;
        }

        GameObject canvasObject = new GameObject("FrontEndCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObject.transform.SetParent(transform, false);

        canvasRoot = canvasObject.GetComponent<Canvas>();
        canvasRoot.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasRoot.pixelPerfect = true;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1600f, 900f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 1f;

        CreateBackground(canvasObject.transform);
        BuildMenuScreen(canvasObject.transform);
        BuildLevelScreen(canvasObject.transform);
        BuildOptionsScreen(canvasObject.transform);
        BuildPlaceholderScreen(canvasObject.transform);
        SetScreenVisibility(menuScreen);
    }

#if UNITY_EDITOR
    public void RebuildSceneUIForEditor()
    {
        if (canvasRoot != null)
        {
            DestroyImmediate(canvasRoot.gameObject);
        }

        canvasRoot = null;
        menuScreen = null;
        levelScreen = null;
        optionsScreen = null;
        placeholderScreen = null;
        BuildSceneUI();
    }
#endif

    private void CreateBackground(Transform parent)
    {
        Image background = CreateImage("StationBackdrop", parent, null, Navy, Vector2.zero, new Vector2(1600f, 900f));
        background.raycastTarget = false;

        Image topRail = CreateImage("TopRailLine", background.transform, null, new Color(Rust.r, Rust.g, Rust.b, 0.9f), new Vector2(0f, 420f), new Vector2(1600f, 8f));
        topRail.raycastTarget = false;
        Image bottomRail = CreateImage("BottomRailLine", background.transform, null, new Color(Gold.r, Gold.g, Gold.b, 0.85f), new Vector2(0f, -420f), new Vector2(1600f, 5f));
        bottomRail.raycastTarget = false;

        for (int i = 0; i < 7; i++)
        {
            Image tie = CreateImage("TrackTie_" + i, background.transform, null, new Color(Cream.r, Cream.g, Cream.b, 0.18f), new Vector2(-660f + i * 220f, -420f), new Vector2(5f, 22f));
            tie.raycastTarget = false;
        }
    }

    private void BuildMenuScreen(Transform parent)
    {
        menuScreen = CreateScreen("MainMenuScreen", parent);
        AddPanel(menuScreen.transform, "MenuPanel", new Vector2(1460f, 790f), Vector2.zero);

        AddText(menuScreen.transform, "GameTitle", "CHECKMATE EXPRESS", 58, Ink, new Vector2(0f, 315f), new Vector2(900f, 84f), FontStyles.Bold);
        AddText(menuScreen.transform, "GameTagline", "RESHAPE THE RAILS. CHECKMATE THE KING.", 22, Muted, new Vector2(0f, 264f), new Vector2(900f, 42f));
        AddImage(menuScreen.transform, "TitleAccent", null, Rust, new Vector2(0f, 226f), new Vector2(300f, 7f));

        Button newGame = AddButton(menuScreen.transform, "Button_NewGame", "New Journey", playIcon, new Vector2(-390f, 135f), new Vector2(430f, 72f), Rust);
        continueButton = AddButton(menuScreen.transform, "Button_Continue", "Continue", playIcon, new Vector2(-390f, 47f), new Vector2(430f, 72f), Gold);
        AddButton(menuScreen.transform, "Button_LevelSelect", "Choose a Level", levelsIcon, new Vector2(-390f, -41f), new Vector2(430f, 72f), Gold);
        AddButton(menuScreen.transform, "Button_Options", "Options", settingsIcon, new Vector2(-390f, -129f), new Vector2(430f, 72f), Gold);
        AddButton(menuScreen.transform, "Button_Quit", "Quit", null, new Vector2(-390f, -217f), new Vector2(430f, 72f), Gold);

        continueHint = AddText(menuScreen.transform, "ContinueHint", string.Empty, 16, Muted, new Vector2(-390f, -278f), new Vector2(520f, 34f));
        BuildDecorativeRouteBoard(menuScreen.transform);
        AddText(menuScreen.transform, "MenuFooter", "A SMALL PUZZLE FOR THE LONG WAY HOME", 17, Muted, new Vector2(0f, -350f), new Vector2(1000f, 32f));
    }

    private void BuildDecorativeRouteBoard(Transform parent)
    {
        AddPanel(parent, "RouteBoardFrame", new Vector2(430f, 505f), new Vector2(400f, -55f));
        AddText(parent, "RouteBoardCaption", "THE TIMETABLE", 24, Ink, new Vector2(400f, 164f), new Vector2(350f, 44f), FontStyles.Bold);
        AddText(parent, "RouteBoardSubcaption", "Eight routes. One royal arrival.", 17, Muted, new Vector2(400f, 126f), new Vector2(350f, 34f));

        const float tileSize = 66f;
        const float gap = 9f;
        float boardWidth = tileSize * 4f + gap * 3f;
        for (int row = 0; row < 4; row++)
        {
            for (int column = 0; column < 4; column++)
            {
                float x = 400f - boardWidth / 2f + tileSize / 2f + column * (tileSize + gap);
                float y = -54f - boardWidth / 2f + tileSize / 2f + (3 - row) * (tileSize + gap);
                Color tileColor = (row + column) % 2 == 0 ? Paper : new Color(0.86f, 0.79f, 0.66f, 1f);
                Image tile = CreateImage("RouteTile_" + row + "_" + column, parent, null, tileColor, new Vector2(x, y), new Vector2(tileSize, tileSize));
                tile.raycastTarget = false;
            }
        }

        Image routeLine = CreateImage("DecorativeRouteLine", parent, null, Rust, new Vector2(400f, -4f), new Vector2(boardWidth, 7f));
        routeLine.raycastTarget = false;
        Image routeTurn = CreateImage("DecorativeRouteTurn", parent, null, Rust, new Vector2(510f, -50f), new Vector2(7f, 98f));
        routeTurn.raycastTarget = false;
        Image routeStop = CreateImage("DecorativeRouteStop", parent, null, Gold, new Vector2(510f, -94f), new Vector2(30f, 8f));
        routeStop.raycastTarget = false;

        AddText(parent, "RouteBoardNote", "Plan your route before the signal.", 17, Muted, new Vector2(400f, -245f), new Vector2(360f, 36f));
    }

    private void BuildLevelScreen(Transform parent)
    {
        levelScreen = CreateScreen("LevelSelectScreen", parent);
        AddPanel(levelScreen.transform, "LevelSelectPanel", new Vector2(1480f, 820f), Vector2.zero);

        AddText(levelScreen.transform, "LevelSelectTitle", "Choose Your Route", 48, Ink, new Vector2(0f, 338f), new Vector2(860f, 66f), FontStyles.Bold);
        AddText(levelScreen.transform, "LevelSelectHint", "Every route is open. Pick one to see where the tracks lead.", 19, Muted, new Vector2(0f, 294f), new Vector2(1000f, 38f));

        for (int i = 0; i < LevelNames.Length; i++)
        {
            int column = i % 4;
            int row = i / 4;
            float x = -525f + column * 350f;
            float y = row == 0 ? 145f : -105f;
            CreateLevelCard(levelScreen.transform, i, new Vector2(x, y));
        }

        AddButton(levelScreen.transform, "Button_LevelBack", "Back to Menu", homeIcon, new Vector2(0f, -343f), new Vector2(250f, 66f), Gold);
    }

    private void CreateLevelCard(Transform parent, int levelIndex, Vector2 position)
    {
        string objectName = "Button_Level_" + levelIndex;
        GameObject card = CreateRect(objectName, parent, new Vector2(322f, 194f), position);
        Image background = card.AddComponent<Image>();
        background.sprite = panelFrame;
        background.type = GetImageType(panelFrame);
        background.color = Color.white;
        background.raycastTarget = true;

        Button button = card.AddComponent<Button>();
        button.targetGraphic = background;
        button.transition = Selectable.Transition.ColorTint;
        button.colors = CreateButtonColors(Paper, HexColor("#E6D0AA"));
        button.navigation = new Navigation { mode = Navigation.Mode.Automatic };

        AddText(card.transform, "LevelNumber", "ROUTE " + (levelIndex + 1).ToString("00"), 16, Rust, new Vector2(0f, 66f), new Vector2(270f, 28f), FontStyles.Bold);
        AddText(card.transform, "LevelName", LevelNames[levelIndex], 27, Ink, new Vector2(0f, 25f), new Vector2(280f, 50f), FontStyles.Bold);
        AddText(card.transform, "LevelLesson", LevelLessons[levelIndex], 17, Muted, new Vector2(0f, -34f), new Vector2(274f, 52f));
        AddText(card.transform, "LevelAction", "SELECT ROUTE  >",
            14, Rust, new Vector2(0f, -75f), new Vector2(250f, 25f), FontStyles.Bold);
    }

    private void BuildOptionsScreen(Transform parent)
    {
        optionsScreen = CreateScreen("OptionsScreen", parent);
        AddPanel(optionsScreen.transform, "OptionsPanel", new Vector2(1080f, 810f), Vector2.zero);

        AddText(optionsScreen.transform, "OptionsTitle", "Options", 48, Ink, new Vector2(0f, 335f), new Vector2(760f, 66f), FontStyles.Bold);
        AddText(optionsScreen.transform, "OptionsIntro", "Make yourself comfortable for the journey.", 19, Muted, new Vector2(0f, 288f), new Vector2(760f, 36f));

        AddIconLabel(optionsScreen.transform, "MasterVolumeLabel", soundIcon, "Master Volume", new Vector2(-320f, 204f));
        GameObject sliderObject = InstantiateSlider(optionsScreen.transform, "MasterVolumeSlider", new Vector2(95f, 204f), new Vector2(410f, 64f));
        volumeSlider = sliderObject.GetComponent<Slider>();

        AddIconLabel(optionsScreen.transform, "ResolutionLabel", displayIcon, "Window Size", new Vector2(-320f, 105f));
        resolutionLabel = AddText(optionsScreen.transform, "ResolutionValue", "Loading...", 19, Ink, new Vector2(95f, 105f), new Vector2(210f, 52f), FontStyles.Bold);
        AddButton(optionsScreen.transform, "Button_Resolution", "Change", null, new Vector2(330f, 105f), new Vector2(170f, 60f), Gold);

        AddIconLabel(optionsScreen.transform, "FullscreenOptionLabel", displayIcon, "Display Mode", new Vector2(-320f, 17f));
        fullscreenLabel = AddText(optionsScreen.transform, "FullscreenValue", "Windowed", 19, Ink, new Vector2(95f, 17f), new Vector2(210f, 52f), FontStyles.Bold);
        AddButton(optionsScreen.transform, "Button_Fullscreen", "Toggle", null, new Vector2(330f, 17f), new Vector2(170f, 60f), Gold);

        AddPanel(optionsScreen.transform, "ControlsCard", new Vector2(760f, 170f), new Vector2(0f, -120f));
        AddText(optionsScreen.transform, "ControlsHeading", "CONTROLS", 19, Rust, new Vector2(0f, -65f), new Vector2(620f, 30f), FontStyles.Bold);
        AddText(optionsScreen.transform, "ControlsReference", "SPACE  Signal lever     Z  Undo     R  Restart     ESC  Back", 17, Ink, new Vector2(0f, -111f), new Vector2(690f, 40f));
        AddText(optionsScreen.transform, "SettingsSavedHint", "Settings save automatically on this device.", 15, Muted, new Vector2(0f, -236f), new Vector2(700f, 30f));
        AddButton(optionsScreen.transform, "Button_OptionsBack", "Back to Menu", homeIcon, new Vector2(0f, -330f), new Vector2(250f, 64f), Gold);
    }

    private void BuildPlaceholderScreen(Transform parent)
    {
        placeholderScreen = CreateScreen("PlaceholderLevelScreen", parent);
        AddPanel(placeholderScreen.transform, "PlaceholderPanel", new Vector2(1120f, 720f), Vector2.zero);

        placeholderRoute = AddText(placeholderScreen.transform, "PlaceholderRoute", "ROUTE 01", 20, Rust, new Vector2(0f, 265f), new Vector2(760f, 38f), FontStyles.Bold);
        placeholderTitle = AddText(placeholderScreen.transform, "PlaceholderTitle", LevelNames[0], 46, Ink, new Vector2(0f, 205f), new Vector2(900f, 72f), FontStyles.Bold);
        AddImage(placeholderScreen.transform, "PlaceholderAccent", null, Gold, new Vector2(0f, 156f), new Vector2(180f, 7f));

        AddPanel(placeholderScreen.transform, "PlaceholderMessageFrame", new Vector2(790f, 220f), new Vector2(0f, 16f));
        AddText(placeholderScreen.transform, "PlaceholderHeading", "This route is being prepared.", 26, Ink, new Vector2(0f, 67f), new Vector2(700f, 48f), FontStyles.Bold);
        AddText(placeholderScreen.transform, "PlaceholderMessage", "The menu and route selection are ready to explore.\nPuzzle boards and train rules will arrive in a later development slice.", 18, Muted, new Vector2(0f, -4f), new Vector2(700f, 76f));

        AddButton(placeholderScreen.transform, "Button_BackToLevels", "Back to Routes", backIcon, new Vector2(-150f, -190f), new Vector2(280f, 70f), Gold);
        AddButton(placeholderScreen.transform, "Button_PlaceholderHome", "Main Menu", homeIcon, new Vector2(150f, -190f), new Vector2(280f, 70f), Gold);
        AddText(placeholderScreen.transform, "PlaceholderFooter", "No puzzle state is saved in this front-end preview.", 15, Muted, new Vector2(0f, -285f), new Vector2(760f, 30f));
    }

    private void BindButtons()
    {
        Bind("Button_NewGame", ShowLevelSelect);
        Bind("Button_Continue", ContinueLastLevel);
        Bind("Button_LevelSelect", ShowLevelSelect);
        Bind("Button_Options", ShowOptions);
        Bind("Button_Quit", Quit);
        Bind("Button_LevelBack", ShowMenu);
        Bind("Button_OptionsBack", ShowMenu);
        Bind("Button_Resolution", CycleResolution);
        Bind("Button_Fullscreen", ToggleFullscreen);
        Bind("Button_BackToLevels", ShowLevelSelect);
        Bind("Button_PlaceholderHome", ShowMenu);

        for (int i = 0; i < LevelNames.Length; i++)
        {
            int index = i;
            Bind("Button_Level_" + index, () => StartLevel(index));
        }

        if (volumeSlider != null)
        {
            volumeSlider.onValueChanged.AddListener(SetMasterVolume);
        }
    }

    private void CacheSceneReferences()
    {
        menuScreen = FindChildObject("MainMenuScreen");
        levelScreen = FindChildObject("LevelSelectScreen");
        optionsScreen = FindChildObject("OptionsScreen");
        placeholderScreen = FindChildObject("PlaceholderLevelScreen");
        continueButton = FindButton("Button_Continue");
        continueHint = FindText("ContinueHint");
        resolutionLabel = FindText("ResolutionValue");
        fullscreenLabel = FindText("FullscreenValue");
        placeholderRoute = FindText("PlaceholderRoute");
        placeholderTitle = FindText("PlaceholderTitle");
        volumeSlider = FindSlider("MasterVolumeSlider");
    }

    private GameObject FindChildObject(string objectName)
    {
        if (canvasRoot == null)
        {
            return null;
        }

        Transform[] children = canvasRoot.GetComponentsInChildren<Transform>(true);
        for (int i = 0; i < children.Length; i++)
        {
            if (children[i].name == objectName)
            {
                return children[i].gameObject;
            }
        }

        return null;
    }

    private TMP_Text FindText(string objectName)
    {
        GameObject target = FindChildObject(objectName);
        return target != null ? target.GetComponent<TMP_Text>() : null;
    }

    private Slider FindSlider(string objectName)
    {
        GameObject target = FindChildObject(objectName);
        return target != null ? target.GetComponent<Slider>() : null;
    }

    private void Bind(string objectName, Action action)
    {
        Button[] buttons = GetComponentsInChildren<Button>(true);
        for (int i = 0; i < buttons.Length; i++)
        {
            if (buttons[i].name == objectName)
            {
                buttons[i].onClick.AddListener(() => action());
                return;
            }
        }
    }

    private void EnsureEventSystem()
    {
        eventSystem = EventSystem.current;
        if (eventSystem == null)
        {
            GameObject eventSystemObject = new GameObject("EventSystem", typeof(EventSystem));
            eventSystem = eventSystemObject.GetComponent<EventSystem>();
        }

        InputSystemUIInputModule inputModule = eventSystem.GetComponent<InputSystemUIInputModule>();
        if (inputModule == null)
        {
            inputModule = eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();
        }

        if (inputActions == null)
        {
            inputModule.AssignDefaultActions();
            return;
        }

        InputActionMap uiMap = inputActions.FindActionMap("UI", false);
        if (uiMap == null)
        {
            inputModule.AssignDefaultActions();
            return;
        }

        inputModule.enabled = false;
        inputModule.actionsAsset = inputActions;
        inputModule.move = CreateActionReference(uiMap, "Navigate");
        inputModule.submit = CreateActionReference(uiMap, "Submit");
        inputModule.cancel = CreateActionReference(uiMap, "Cancel");
        inputModule.point = CreateActionReference(uiMap, "Point");
        inputModule.leftClick = CreateActionReference(uiMap, "Click");
        inputModule.rightClick = CreateActionReference(uiMap, "RightClick");
        inputModule.middleClick = CreateActionReference(uiMap, "MiddleClick");
        inputModule.scrollWheel = CreateActionReference(uiMap, "ScrollWheel");
        inputModule.deselectOnBackgroundClick = false;
        inputModule.enabled = true;
        cancelAction = inputModule.cancel.action;
    }

    private InputActionReference CreateActionReference(InputActionMap actionMap, string actionName)
    {
        InputAction action = actionMap.FindAction(actionName, false);
        if (action == null)
        {
            return null;
        }

        InputActionReference reference = InputActionReference.Create(action);
        runtimeActionReferences.Add(reference);
        return reference;
    }

    private void LoadSettings()
    {
        float volume = PlayerPrefs.GetFloat(VolumeKey, 0.8f);
        AudioListener.volume = volume;
        if (volumeSlider != null)
        {
            volumeSlider.SetValueWithoutNotify(volume);
        }

        isFullscreen = PlayerPrefs.GetInt(FullscreenKey, 0) == 1;
        BuildAvailableResolutions();
        int savedWidth = PlayerPrefs.GetInt(ResolutionWidthKey, Screen.width);
        int savedHeight = PlayerPrefs.GetInt(ResolutionHeightKey, Screen.height);
        resolutionIndex = FindResolutionIndex(savedWidth, savedHeight);
        UpdateDisplayLabels();
        ApplyDisplaySettings();

        bool hasProgress = PlayerPrefs.GetInt(HasProgressKey, 0) == 1;
        if (continueButton != null)
        {
            continueButton.interactable = hasProgress;
        }

        if (continueHint != null)
        {
            continueHint.text = hasProgress
                ? "Last route: " + LevelNames[GetSavedLevelIndex()]
                : "Choose a route first to enable Continue.";
        }
    }

    private void BuildAvailableResolutions()
    {
        availableResolutions.Clear();
        Resolution[] resolutions = Screen.resolutions;
        for (int i = 0; i < resolutions.Length; i++)
        {
            Vector2Int candidate = new Vector2Int(resolutions[i].width, resolutions[i].height);
            if (candidate.x >= 1280 && candidate.y >= 720 && !availableResolutions.Contains(candidate))
            {
                availableResolutions.Add(candidate);
            }
        }

        Vector2Int current = new Vector2Int(Screen.width, Screen.height);
        if (current.x > 0 && current.y > 0 && !availableResolutions.Contains(current))
        {
            availableResolutions.Add(current);
        }

        availableResolutions.Sort((left, right) =>
        {
            int widthCompare = left.x.CompareTo(right.x);
            return widthCompare != 0 ? widthCompare : left.y.CompareTo(right.y);
        });
    }

    private int FindResolutionIndex(int width, int height)
    {
        for (int i = 0; i < availableResolutions.Count; i++)
        {
            if (availableResolutions[i].x == width && availableResolutions[i].y == height)
            {
                return i;
            }
        }

        return Mathf.Max(0, availableResolutions.FindIndex(item => item.x == Screen.width && item.y == Screen.height));
    }

    private void ApplyDisplaySettings()
    {
        if (availableResolutions.Count == 0)
        {
            return;
        }

        resolutionIndex = Mathf.Clamp(resolutionIndex, 0, availableResolutions.Count - 1);
        Vector2Int resolution = availableResolutions[resolutionIndex];
        Screen.SetResolution(resolution.x, resolution.y, isFullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);
        PlayerPrefs.SetInt(ResolutionWidthKey, resolution.x);
        PlayerPrefs.SetInt(ResolutionHeightKey, resolution.y);
        PlayerPrefs.SetInt(FullscreenKey, isFullscreen ? 1 : 0);
        PlayerPrefs.Save();
        UpdateDisplayLabels();
    }

    private void UpdateDisplayLabels()
    {
        if (resolutionLabel != null && availableResolutions.Count > 0)
        {
            Vector2Int resolution = availableResolutions[Mathf.Clamp(resolutionIndex, 0, availableResolutions.Count - 1)];
            resolutionLabel.text = resolution.x + " x " + resolution.y;
        }

        if (fullscreenLabel != null)
        {
            fullscreenLabel.text = isFullscreen ? "Fullscreen" : "Windowed";
        }
    }

    private void SetMasterVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat(VolumeKey, value);
        PlayerPrefs.Save();
    }

    private void CycleResolution()
    {
        if (availableResolutions.Count == 0)
        {
            return;
        }

        resolutionIndex = (resolutionIndex + 1) % availableResolutions.Count;
        ApplyDisplaySettings();
    }

    private void ToggleFullscreen()
    {
        isFullscreen = !isFullscreen;
        ApplyDisplaySettings();
    }

    private int GetSavedLevelIndex()
    {
        return Mathf.Clamp(PlayerPrefs.GetInt(LastLevelKey, 0), 0, LevelNames.Length - 1);
    }

    private void StartLevel(int levelIndex)
    {
        selectedLevel = Mathf.Clamp(levelIndex, 0, LevelNames.Length - 1);
        PlayerPrefs.SetInt(HasProgressKey, 1);
        PlayerPrefs.SetInt(LastLevelKey, selectedLevel);
        PlayerPrefs.Save();
        UpdatePlaceholderContent();
        SetScreen(placeholderScreen, FindButton("Button_BackToLevels"));
    }

    private void ContinueLastLevel()
    {
        if (PlayerPrefs.GetInt(HasProgressKey, 0) != 1)
        {
            return;
        }

        StartLevel(GetSavedLevelIndex());
    }

    private void UpdatePlaceholderContent()
    {
        if (placeholderRoute != null)
        {
            placeholderRoute.text = "ROUTE " + (selectedLevel + 1).ToString("00") + "  /  " + LevelLessons[selectedLevel].ToUpperInvariant();
        }

        if (placeholderTitle != null)
        {
            placeholderTitle.text = LevelNames[selectedLevel];
        }
    }

    private void ShowMenu()
    {
        SetScreen(menuScreen, FindButton("Button_NewGame"));
        LoadProgressLabel();
    }

    private void ShowLevelSelect()
    {
        SetScreen(levelScreen, FindButton("Button_Level_0"));
    }

    private void ShowOptions()
    {
        SetScreen(optionsScreen, volumeSlider);
    }

    private void SetScreen(GameObject screen, Selectable firstSelection)
    {
        SetScreenVisibility(screen);
        if (firstSelection != null && eventSystem != null)
        {
            eventSystem.SetSelectedGameObject(firstSelection.gameObject);
        }
    }

    private void SetScreenVisibility(GameObject visibleScreen)
    {
        if (menuScreen != null)
        {
            menuScreen.SetActive(menuScreen == visibleScreen);
        }

        if (levelScreen != null)
        {
            levelScreen.SetActive(levelScreen == visibleScreen);
        }

        if (optionsScreen != null)
        {
            optionsScreen.SetActive(optionsScreen == visibleScreen);
        }

        if (placeholderScreen != null)
        {
            placeholderScreen.SetActive(placeholderScreen == visibleScreen);
        }
    }

    private void LoadProgressLabel()
    {
        bool hasProgress = PlayerPrefs.GetInt(HasProgressKey, 0) == 1;
        if (continueButton != null)
        {
            continueButton.interactable = hasProgress;
        }

        if (continueHint != null)
        {
            continueHint.text = hasProgress
                ? "Last route: " + LevelNames[GetSavedLevelIndex()]
                : "Choose a route first to enable Continue.";
        }
    }

    private void OnCancelPerformed(InputAction.CallbackContext context)
    {
        if (optionsScreen != null && optionsScreen.activeSelf)
        {
            ShowMenu();
        }
        else if (levelScreen != null && levelScreen.activeSelf)
        {
            ShowMenu();
        }
        else if (placeholderScreen != null && placeholderScreen.activeSelf)
        {
            ShowLevelSelect();
        }
    }

    private void Quit()
    {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private Button FindButton(string objectName)
    {
        Button[] buttons = GetComponentsInChildren<Button>(true);
        for (int i = 0; i < buttons.Length; i++)
        {
            if (buttons[i].name == objectName)
            {
                return buttons[i];
            }
        }

        return null;
    }

    private GameObject CreateScreen(string objectName, Transform parent)
    {
        GameObject screen = CreateRect(objectName, parent, Vector2.zero, Vector2.zero);
        RectTransform rect = screen.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        screen.AddComponent<CanvasGroup>();
        return screen;
    }

    private void AddPanel(Transform parent, string objectName, Vector2 size, Vector2 position)
    {
        Image image = CreateImage(objectName, parent, panelFrame, Cream, position, size);
        image.type = GetImageType(panelFrame);
        image.raycastTarget = false;
    }

    private Button AddButton(Transform parent, string objectName, string label, Sprite icon, Vector2 position, Vector2 size, Color tint)
    {
        GameObject buttonObject = CreateRect(objectName, parent, size, position);
        Image image = buttonObject.AddComponent<Image>();
        image.sprite = primaryButton;
        image.type = GetImageType(primaryButton);
        image.color = Color.white;

        Button button = buttonObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.ColorTint;
        button.colors = CreateButtonColors(Color.white, Color.Lerp(Color.white, tint, 0.18f));
        button.navigation = new Navigation { mode = Navigation.Mode.Automatic };

        float textOffset = icon != null ? 25f : 0f;
        if (icon != null)
        {
            Image iconImage = CreateImage("Icon", buttonObject.transform, icon, Ink, new Vector2(-size.x * 0.31f, 0f), new Vector2(34f, 34f));
            iconImage.preserveAspect = true;
            iconImage.raycastTarget = false;
        }

        AddText(buttonObject.transform, "Label", label, 23, Ink, new Vector2(textOffset, 0f), new Vector2(size.x - 85f, size.y - 12f), FontStyles.Bold);
        return button;
    }

    private void AddIconLabel(Transform parent, string objectName, Sprite icon, string label, Vector2 position)
    {
        if (icon != null)
        {
            Image iconImage = CreateImage(objectName + "Icon", parent, icon, Rust, position + new Vector2(-170f, 0f), new Vector2(34f, 34f));
            iconImage.preserveAspect = true;
            iconImage.raycastTarget = false;
        }

        AddText(parent, objectName, label, 19, Ink, position, new Vector2(270f, 44f), FontStyles.Bold);
    }

    private GameObject InstantiateSlider(Transform parent, string objectName, Vector2 position, Vector2 size)
    {
        GameObject sliderObject = null;
        if (sliderPrefab != null)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                sliderObject = PrefabUtility.InstantiatePrefab(sliderPrefab) as GameObject;
            }
            else
#endif
            {
                sliderObject = Instantiate(sliderPrefab);
            }
        }

        if (sliderObject == null)
        {
            sliderObject = CreateFallbackSlider(parent, objectName);
        }
        else
        {
            sliderObject.name = objectName;
            sliderObject.transform.SetParent(parent, false);
        }

        RectTransform rect = sliderObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Image sliderBackground = sliderObject.GetComponent<Image>();
        if (sliderBackground != null)
        {
            sliderBackground.color = Rust;
        }

        Slider slider = sliderObject.GetComponent<Slider>();
        if (slider != null && slider.fillRect != null)
        {
            Image fill = slider.fillRect.GetComponent<Image>();
            if (fill != null)
            {
                fill.color = Cream;
            }
        }

        return sliderObject;
    }

    private GameObject CreateFallbackSlider(Transform parent, string objectName)
    {
        GameObject sliderObject = CreateRect(objectName, parent, new Vector2(400f, 64f), Vector2.zero);
        Slider slider = sliderObject.AddComponent<Slider>();

        Image background = CreateImage("Track", sliderObject.transform, null, Paper, Vector2.zero, new Vector2(400f, 18f));
        background.raycastTarget = false;
        Image fill = CreateImage("Fill", sliderObject.transform, null, Rust, Vector2.zero, new Vector2(400f, 18f));
        Image handle = CreateImage("Handle", sliderObject.transform, null, Gold, Vector2.zero, new Vector2(30f, 42f));

        slider.fillRect = fill.rectTransform;
        slider.handleRect = handle.rectTransform;
        slider.targetGraphic = handle;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        return sliderObject;
    }

    private TMP_Text AddText(Transform parent, string objectName, string value, float fontSize, Color color, Vector2 position, Vector2 size, FontStyles style = FontStyles.Normal)
    {
        GameObject textObject = CreateRect(objectName, parent, size, position);
        TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();
        text.font = displayFont;
        text.text = value;
        text.fontSize = fontSize;
        text.color = color;
        text.fontStyle = style;
        text.alignment = TextAlignmentOptions.Center;
        text.enableAutoSizing = true;
        text.fontSizeMin = Mathf.Max(12f, fontSize - 5f);
        text.fontSizeMax = fontSize;
        text.textWrappingMode = TextWrappingModes.Normal;
        text.raycastTarget = false;
        return text;
    }

    private Image CreateImage(string objectName, Transform parent, Sprite sprite, Color color, Vector2 position, Vector2 size)
    {
        GameObject imageObject = CreateRect(objectName, parent, size, position);
        Image image = imageObject.AddComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.type = GetImageType(sprite);
        image.preserveAspect = sprite != null && image.type == Image.Type.Simple;
        return image;
    }

    private void AddImage(Transform parent, string objectName, Sprite sprite, Color color, Vector2 position, Vector2 size)
    {
        Image image = CreateImage(objectName, parent, sprite, color, position, size);
        image.raycastTarget = false;
    }

    private GameObject CreateRect(string objectName, Transform parent, Vector2 size, Vector2 position)
    {
        GameObject child = new GameObject(objectName, typeof(RectTransform));
        child.transform.SetParent(parent, false);
        RectTransform rect = child.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return child;
    }

    private static Image.Type GetImageType(Sprite sprite)
    {
        if (sprite == null)
        {
            return Image.Type.Simple;
        }

        Vector4 border = sprite.border;
        return border.sqrMagnitude > 0f ? Image.Type.Sliced : Image.Type.Simple;
    }

    private static ColorBlock CreateButtonColors(Color normal, Color highlighted)
    {
        ColorBlock colors = ColorBlock.defaultColorBlock;
        colors.normalColor = normal;
        colors.highlightedColor = highlighted;
        colors.pressedColor = Color.Lerp(normal, highlighted, 0.65f);
        colors.selectedColor = highlighted;
        colors.disabledColor = new Color(normal.r, normal.g, normal.b, 0.38f);
        colors.colorMultiplier = 1f;
        colors.fadeDuration = 0.12f;
        return colors;
    }

    private static Color HexColor(string html)
    {
        Color color;
        return ColorUtility.TryParseHtmlString(html, out color) ? color : Color.magenta;
    }
}
