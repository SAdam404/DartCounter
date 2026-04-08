using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

public class DartsCounterUI : MonoBehaviour
{
    [Header("Game Settings")]
    public int startingScore = 501;
    public int numberOfPlayers = 1;
    public bool doubleOut = false;

    private Text statusText;
    private bool gameStarted;

    private void Start()
    {
        EnsureEventSystem();
        CreateUI();
    }

    private void EnsureEventSystem()
    {
        if (FindObjectOfType<EventSystem>() == null)
        {
            var eventSystemGO = new GameObject("EventSystem");
            eventSystemGO.AddComponent<EventSystem>();
            eventSystemGO.AddComponent<InputSystemUIInputModule>();
        }
    }

    private void CreateUI()
    {
        var canvas = CreateCanvas();
        var panel = CreatePanel(canvas.transform);

        CreateText(panel.transform, "Darts Counter", 28, new Vector2(0, 170));
        CreateText(panel.transform, "Starting Score", 18, new Vector2(-120, 90));
        CreateText(panel.transform, "Players", 18, new Vector2(-120, 25));
        CreateText(panel.transform, "Double Out", 18, new Vector2(-120, -40));

        var scoreDropdown = CreateDropdown(panel.transform, new Vector2(80, 90), new[] {"301", "501", "701", "901"});
        scoreDropdown.onValueChanged.AddListener(index => startingScore = int.Parse(scoreDropdown.options[index].text));
        startingScore = int.Parse(scoreDropdown.options[scoreDropdown.value].text);

        var playerDropdown = CreateDropdown(panel.transform, new Vector2(80, 25), new[] {"1", "2", "3", "4"});
        playerDropdown.onValueChanged.AddListener(index => numberOfPlayers = int.Parse(playerDropdown.options[index].text));
        numberOfPlayers = int.Parse(playerDropdown.options[playerDropdown.value].text);

        var doubleToggle = CreateToggle(panel.transform, new Vector2(80, -40));
        doubleToggle.onValueChanged.AddListener(value => doubleOut = value);

        var startButton = CreateButton(panel.transform, "Start Game", new Vector2(-60, -120));
        startButton.onClick.AddListener(OnStartGameClicked);

        var resetButton = CreateButton(panel.transform, "Reset", new Vector2(80, -120));
        resetButton.onClick.AddListener(ResetSettings);

        statusText = CreateText(panel.transform, "Choose settings and press Start.", 16, new Vector2(0, -190));
    }

    private Canvas CreateCanvas()
    {
        var canvasGO = new GameObject("DartsCounterCanvas");
        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>();
        canvasGO.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    private GameObject CreatePanel(Transform parent)
    {
        var panelGO = new GameObject("SettingsPanel");
        panelGO.transform.SetParent(parent, false);
        var image = panelGO.AddComponent<Image>();
        image.color = new Color(0f, 0f, 0f, 0.75f);

        var rect = panelGO.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(420, 320);
        return panelGO;
    }

    private Text CreateText(Transform parent, string text, int fontSize, Vector2 anchoredPosition)
    {
        var textGO = new GameObject("Text - " + text);
        textGO.transform.SetParent(parent, false);
        var textComponent = textGO.AddComponent<Text>();
        textComponent.text = text;
        textComponent.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        textComponent.fontSize = fontSize;
        textComponent.alignment = TextAnchor.MiddleCenter;
        textComponent.color = Color.white;

        var rect = textGO.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(360, fontSize + 10);
        rect.anchoredPosition = anchoredPosition;
        return textComponent;
    }

    private Dropdown CreateDropdown(Transform parent, Vector2 anchoredPosition, string[] options)
    {
        var dropdownGO = DefaultControls.CreateDropdown(CreateStandardResources());
        dropdownGO.name = "Dropdown";
        dropdownGO.transform.SetParent(parent, false);
        var rect = dropdownGO.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(180, 30);
        rect.anchoredPosition = anchoredPosition;

        var dropdown = dropdownGO.GetComponent<Dropdown>();
        dropdown.ClearOptions();
        dropdown.AddOptions(new System.Collections.Generic.List<string>(options));
        return dropdown;
    }

    private Toggle CreateToggle(Transform parent, Vector2 anchoredPosition)
    {
        var toggleGO = DefaultControls.CreateToggle(CreateStandardResources());
        toggleGO.name = "DoubleOutToggle";
        toggleGO.transform.SetParent(parent, false);
        var rect = toggleGO.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(160, 30);
        rect.anchoredPosition = anchoredPosition;

        var toggle = toggleGO.GetComponent<Toggle>();
        var label = toggleGO.GetComponentInChildren<Text>();
        if (label != null)
        {
            label.text = "Double Out";
            label.alignment = TextAnchor.MiddleLeft;
            label.color = Color.white;
        }

        return toggle;
    }

    private Button CreateButton(Transform parent, string label, Vector2 anchoredPosition)
    {
        var buttonGO = DefaultControls.CreateButton(CreateStandardResources());
        buttonGO.name = label + "Button";
        buttonGO.transform.SetParent(parent, false);
        var rect = buttonGO.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(160, 40);
        rect.anchoredPosition = anchoredPosition;

        var button = buttonGO.GetComponent<Button>();
        var buttonText = buttonGO.GetComponentInChildren<Text>();
        if (buttonText != null)
        {
            buttonText.text = label;
            buttonText.fontSize = 18;
            buttonText.color = Color.black;
        }

        return button;
    }

    private DefaultControls.Resources CreateStandardResources()
    {
        var resources = new DefaultControls.Resources();
        var sprite = CreateDefaultSprite();
        resources.standard = sprite;
        resources.background = sprite;
        resources.inputField = sprite;
        resources.knob = sprite;
        resources.checkmark = sprite;
        resources.dropdown = sprite;
        return resources;
    }

    private Sprite CreateDefaultSprite()
    {
        var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        var colorArray = new[] { Color.white, Color.white, Color.white, Color.white };
        texture.SetPixels(colorArray);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
    }

    private void OnStartGameClicked()
    {
        gameStarted = true;
        statusText.text = $"Game started: {numberOfPlayers} player(s), {startingScore} points, Double Out: {doubleOut}";
        Debug.Log(statusText.text);
        // Place game-start logic here
    }

    private void ResetSettings()
    {
        startingScore = 501;
        numberOfPlayers = 1;
        doubleOut = false;
        statusText.text = "Choose settings and press Start.";
        Debug.Log("Darts counter settings reset.");
    }
}
