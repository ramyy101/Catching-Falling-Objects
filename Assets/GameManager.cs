using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.EventSystems;

public sealed class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameObject ball;
    readonly Round round = new Round();
    bool menu;
    public bool Playing => !menu && round.Active;

    Transform canvas;
    TMP_Text score;
    GameObject pause, overlay;
    float countdown = .6f;
    void Awake()
    {
        if (Instance && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Time.timeScale = 1;
        menu = SceneManager.GetActiveScene().name == "Start";
    }

    void Start()
    {
        new GameObject("Input", typeof(EventSystem), typeof(InputSystemUIInputModule));
        var ui = new GameObject("HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas = ui.transform;
        ui.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = ui.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1440, 700);
        scaler.matchWidthOrHeight = .5f;
        if (menu)
        {
            ShowPanel("Catching the Falling Objects", "Start", Play);
            return;
        }

        score = Label(canvas, "Score  0", new Vector2(0, 1), new Vector2(232, -66), 430, 36);
        score.alignment = TextAlignmentOptions.Left;
        score.color = new Color(1, .12f, .1f);
        pause = Control(canvas, "II", new Vector2(1, 1), new Vector2(-57, -60), 66, Toggle);
        Control(canvas, "×", new Vector2(1, 1), new Vector2(-57, -139), 66, Home);
    }

    static RectTransform Box(Transform parent, Vector2 anchor, Vector2 offset, float width, float height)
    {
        var rect = new GameObject("UI", typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = anchor;
        rect.anchoredPosition = offset;
        rect.sizeDelta = new Vector2(width, height);
        return rect;
    }

    static TMP_Text Label(Transform parent, string text, Vector2 anchor, Vector2 offset, float width, float size)
    {
        var label = Box(parent, anchor, offset, width, 74).gameObject.AddComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = size;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        return label;
    }

    static GameObject Control(Transform parent, string text, Vector2 anchor, Vector2 offset, float width, UnityEngine.Events.UnityAction action)
    {
        var rect = Box(parent, anchor, offset, width, 66);
        var image = rect.gameObject.AddComponent<Image>();
        image.color = new Color(.93f, .14f, .10f);
        if (width == 66)
        {
            var disk = Resources.Load<Sprite>("Disk");
            if (disk)
                image.sprite = disk;
        }

        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);
        Label(rect, text, Vector2.one * .5f, Vector2.zero, width, 31);
        return rect.gameObject;
    }

    void ShowPanel(string title, string action, UnityEngine.Events.UnityAction click)
    {
        var center = Vector2.one * .5f;
        var panel = Box(canvas, center, Vector2.zero, 760, 320);
        overlay = panel.gameObject;
        overlay.AddComponent<Image>().color = new Color(.03f, .045f, .1f, .94f);
        Label(panel, title, center, new Vector2(0, 85), 735, 42);
        Control(panel, action, center, Vector2.zero, 250, click);
        if (!menu)
            Control(panel, "Main menu", center, new Vector2(0, -90), 250, Home);
    }

    void Play() => Load("Game");
    void Home() => Load("Start");
    void Load(string scene)
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(scene);
    }

    void Toggle()
    {
        if (menu || round.Over)
            return;
        round.TogglePause();
        Time.timeScale = round.Paused ? 0 : 1;
        pause.SetActive(!round.Paused);
        if (round.Paused)
            ShowPanel("Paused", "Resume", Toggle);
        else
            Destroy(overlay);
    }

    void Update()
    {
        if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            Toggle();
        if (!Playing)
            return;
        if (!ball)
        {
            Debug.LogError("Assign a ball prefab before starting the round.", this);
            enabled = false;
            return;
        }

        countdown -= Time.deltaTime;
        if (countdown > 0)
            return;
        countdown = Random.Range(1.2f, 1.85f);
        Instantiate(ball, new Vector3(Random.Range(-6.6f, 6.6f), 7, Random.Range(-4.6f, 4.6f)), Quaternion.identity);
    }

    public void Resolve(bool caught)
    {
        if (!Playing)
            return;
        round.Resolve(caught);
        score.text = "Score  " + round.Score;
        if (!round.Over)
            return;
        Time.timeScale = 0;
        pause.SetActive(false);
        ShowPanel("Game Over    •    " + round.Score, "Restart", Play);
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Time.timeScale = 1;
            Instance = null;
        }
    }
}
