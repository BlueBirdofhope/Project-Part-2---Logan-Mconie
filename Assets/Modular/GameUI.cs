using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class GameUI : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private CanvasGroup menuPanel;
    [SerializeField] private CanvasGroup hudPanel;
    [SerializeField] private CanvasGroup pausePanel;
    [SerializeField] private CanvasGroup resultPanel;

    [Header("Text")]
    [SerializeField] private Text scoreText;
    [SerializeField] private Text livesText;
    [SerializeField] private Text highScoreText;
    [SerializeField] private Text alarmText;
    [SerializeField] private Text resultTitleText;
    [SerializeField] private Text resultScoreText;

    [Header("Buttons, in navigation order")]
    [SerializeField] private Button[] menuButtons;
    [SerializeField] private Button[] pauseButtons;
    [SerializeField] private Button[] resultButtons;

    private ArcadeGameFlow flow;
    private InputReader input;
    private Button[] activeButtons;
    private int selectedButton;
    private int currentScore;
    private int currentLives = 3;
    private int currentHighScore;
    private Coroutine alarmRoutine;

    public bool Initialize(ArcadeGameFlow gameFlow, InputReader inputReader)
    {
        if (menuPanel == null || hudPanel == null || pausePanel == null || resultPanel == null ||
            scoreText == null || livesText == null || highScoreText == null ||
            resultTitleText == null || resultScoreText == null ||
            menuButtons == null || menuButtons.Length == 0 ||
            pauseButtons == null || pauseButtons.Length < 2 ||
            resultButtons == null || resultButtons.Length < 2 ||
            ContainsNull(menuButtons) || ContainsNull(pauseButtons) || ContainsNull(resultButtons) ||
            gameFlow == null || inputReader == null)
        {
            Debug.LogError("Assign all GameUI panels, text fields, button arrays, flow, and input references.", this);
            return false;
        }

        flow = gameFlow;
        input = inputReader;
        menuButtons[0].onClick.AddListener(flow.StartGame);
        pauseButtons[0].onClick.AddListener(flow.TogglePause);
        pauseButtons[1].onClick.AddListener(flow.QuitToMenu);
        resultButtons[0].onClick.AddListener(flow.StartGame);
        resultButtons[1].onClick.AddListener(flow.QuitToMenu);

        GameEvents.ScoreChanged += OnScoreChanged;
        GameEvents.LivesChanged += OnLivesChanged;
        GameEvents.HighScoreChanged += OnHighScoreChanged;
        GameEvents.StateChanged += OnStateChanged;
        GameEvents.AlarmRaised += OnAlarm;
        input.Move += Navigate;
        input.Submit += ActivateSelected;
        return true;
    }

    private void OnDestroy()
    {
        GameEvents.ScoreChanged -= OnScoreChanged;
        GameEvents.LivesChanged -= OnLivesChanged;
        GameEvents.HighScoreChanged -= OnHighScoreChanged;
        GameEvents.StateChanged -= OnStateChanged;
        GameEvents.AlarmRaised -= OnAlarm;

        if (input != null)
        {
            input.Move -= Navigate;
            input.Submit -= ActivateSelected;
        }

        if (flow != null && menuButtons != null && menuButtons.Length > 0 && menuButtons[0] != null)
            menuButtons[0].onClick.RemoveListener(flow.StartGame);
        if (flow != null && pauseButtons != null && pauseButtons.Length >= 2)
        {
            if (pauseButtons[0] != null)
                pauseButtons[0].onClick.RemoveListener(flow.TogglePause);
            if (pauseButtons[1] != null)
                pauseButtons[1].onClick.RemoveListener(flow.QuitToMenu);
        }
        if (flow != null && resultButtons != null && resultButtons.Length >= 2)
        {
            if (resultButtons[0] != null)
                resultButtons[0].onClick.RemoveListener(flow.StartGame);
            if (resultButtons[1] != null)
                resultButtons[1].onClick.RemoveListener(flow.QuitToMenu);
        }
    }

    private void OnScoreChanged(int score)
    {
        currentScore = score;
        scoreText.text = "SCORE  " + score;
    }

    private void OnLivesChanged(int lives)
    {
        currentLives = lives;
        livesText.text = "LIVES  " + lives;
    }

    private void OnHighScoreChanged(int score)
    {
        currentHighScore = score;
        highScoreText.text = "HIGH SCORE  " + score;
    }

    private void OnStateChanged(string state)
    {
        SetVisible(menuPanel, state == "Menu");
        SetVisible(hudPanel, state == "Playing" || state == "Paused");
        SetVisible(pausePanel, state == "Paused");
        bool result = state == "Won" || state == "GameOver";
        SetVisible(resultPanel, result);

        if (result)
        {
            resultTitleText.text = state == "Won" ? "MAZE CLEARED!" : "GAME OVER";
            resultScoreText.text = "SCORE  " + currentScore + "     HIGH SCORE  " + currentHighScore;
        }

        if (alarmText != null)
            alarmText.text = "";
        if (alarmRoutine != null)
        {
            StopCoroutine(alarmRoutine);
            alarmRoutine = null;
        }

        activeButtons = state == "Menu" ? menuButtons :
            state == "Paused" ? pauseButtons :
            result ? resultButtons : null;
        selectedButton = 0;
        SelectCurrent();
    }

    private void OnAlarm()
    {
        if (alarmText == null)
            return;
        if (alarmRoutine != null)
            StopCoroutine(alarmRoutine);
        alarmRoutine = StartCoroutine(ShowAlarmBriefly());
    }

    private IEnumerator ShowAlarmBriefly()
    {
        alarmText.text = "SECURITY ALARM! Exit responder dispatched.";
        yield return new WaitForSecondsRealtime(2.5f);
        alarmText.text = "";
        alarmRoutine = null;
    }

    private void Navigate(Vector2 value)
    {
        if (activeButtons == null || activeButtons.Length == 0)
            return;
        if (value.y < -0.5f)
            selectedButton = (selectedButton + 1) % activeButtons.Length;
        else if (value.y > 0.5f)
            selectedButton = (selectedButton - 1 + activeButtons.Length) % activeButtons.Length;
        else
            return;
        SelectCurrent();
    }

    private void SelectCurrent()
    {
        if (activeButtons == null || activeButtons.Length == 0)
            return;
        for (int i = 0; i < activeButtons.Length; i++)
        {
            if (activeButtons[i] == null)
                continue;
            Graphic graphic = activeButtons[i].targetGraphic;
            if (graphic != null)
                graphic.color = i == selectedButton ? new Color(0.2f, 0.48f, 1f) : Color.white;
        }

        if (EventSystem.current != null && activeButtons[selectedButton] != null)
            EventSystem.current.SetSelectedGameObject(activeButtons[selectedButton].gameObject);
    }

    private void ActivateSelected()
    {
        if (activeButtons != null && activeButtons.Length > 0 && activeButtons[selectedButton] != null)
            activeButtons[selectedButton].onClick.Invoke();
    }

    private static void SetVisible(CanvasGroup panel, bool visible)
    {
        panel.alpha = visible ? 1f : 0f;
        panel.interactable = visible;
        panel.blocksRaycasts = visible;
    }

    private static bool ContainsNull(Button[] buttons)
    {
        if (buttons == null)
            return true;
        foreach (Button button in buttons)
            if (button == null)
                return true;
        return false;
    }
}
