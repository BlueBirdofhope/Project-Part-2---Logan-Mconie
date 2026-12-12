using System.Collections;
using UnityEngine;

public sealed class ArcadeGameFlow : MonoBehaviour
{
    private enum GameState { Menu, Playing, Paused, GameOver, Won }

    private static ArcadeGameFlow instance;
    private MazeGrid maze;
    private PlayerController player;
    private GuardAI guard;
    private SecurityCameraAI securityCamera;
    private ExitBlockerAI exitBlocker;
    private InputReader input;
    private GameSaveData saveData;
    private GameState state = GameState.Menu;
    private int score;
    private int lives = 3;
    private bool recovering;

    public static bool IsPlaying => instance != null && instance.state == GameState.Playing;
    public bool Initialize(MazeGrid mazeGrid, PlayerController playerController, GuardAI guardAgent,
        SecurityCameraAI cameraAgent, ExitBlockerAI blockerAgent, InputReader inputReader, GameUI ui)
    {
        if (mazeGrid == null || playerController == null || guardAgent == null ||
            cameraAgent == null || blockerAgent == null || inputReader == null || ui == null)
        {
            Debug.LogError("Assign all gameplay references before initializing ArcadeGameFlow.", this);
            return false;
        }

        instance = this;
        maze = mazeGrid;
        player = playerController;
        guard = guardAgent;
        securityCamera = cameraAgent;
        exitBlocker = blockerAgent;
        input = inputReader;
        saveData = GameSaveData.Load();
        if (!ui.Initialize(this, input))
        {
            instance = null;
            return false;
        }

        input.Pause += TogglePause;
        GameEvents.PlayerCaught += HandleCaught;
        GameEvents.GameWon += HandleWon;
        GameEvents.RaiseHighScoreChanged(saveData.highScore);
        GameEvents.RaiseScoreChanged(score);
        GameEvents.RaiseLivesChanged(lives);
        SetState(GameState.Menu);
        return true;
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
        if (input != null)
            input.Pause -= TogglePause;
        GameEvents.PlayerCaught -= HandleCaught;
        GameEvents.GameWon -= HandleWon;
        if (instance == this)
            instance = null;
    }

    public void StartGame()
    {
        if (state != GameState.Menu && state != GameState.GameOver && state != GameState.Won)
            return;

        score = 0;
        lives = 3;
        recovering = false;
        maze.ResetMaze();
        player.ResetPlayer();
        guard.ResetAgent();
        securityCamera.ResetAgent();
        exitBlocker.ResetAgent();
        GameEvents.RaiseScoreChanged(score);
        GameEvents.RaiseLivesChanged(lives);
        SetState(GameState.Playing);
    }

    public void TogglePause()
    {
        if (state == GameState.Playing)
            SetState(GameState.Paused);
        else if (state == GameState.Paused)
            SetState(GameState.Playing);
    }

    public void QuitToMenu()
    {
        SetState(GameState.Menu);
    }

    public static void AddScore(int amount)
    {
        if (instance == null || !IsPlaying)
            return;
        instance.score += amount;
        if (instance.score > instance.saveData.highScore)
        {
            instance.saveData.highScore = instance.score;
            instance.saveData.Save();
            GameEvents.RaiseHighScoreChanged(instance.saveData.highScore);
        }
        GameEvents.RaiseScoreChanged(instance.score);
    }

    private void HandleCaught()
    {
        if (state != GameState.Playing || recovering)
            return;
        lives--;
        GameEvents.RaiseLivesChanged(lives);
        if (lives <= 0)
        {
            SetState(GameState.GameOver);
            return;
        }
        StartCoroutine(RecoverPlayer());
    }

    private IEnumerator RecoverPlayer()
    {
        recovering = true;
        yield return null;
        player.ResetPlayer();
        yield return new WaitForSeconds(1.2f);
        recovering = false;
    }

    private void HandleWon()
    {
        if (state != GameState.Playing)
            return;
        SetState(GameState.Won);
    }

    private void SetState(GameState next)
    {
        state = next;
        Time.timeScale = next == GameState.Paused ? 0f : 1f;
        GameEvents.RaiseStateChanged(next.ToString());
    }
}
