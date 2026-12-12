using System;
using UnityEngine;

public static class GameEvents
{
    public static event Action<int> ScoreChanged;
    public static event Action<int> LivesChanged;
    public static event Action<int> HighScoreChanged;
    public static event Action<string> StateChanged;
    public static event Action<Vector2> NoiseMade;
    public static event Action AlarmRaised;
    public static event Action AgentStateChanged;
    public static event Action PlayerCaught;
    public static event Action GameWon;
    public static event Action PelletCollected;

    public static void RaiseScoreChanged(int score) => ScoreChanged?.Invoke(score);
    public static void RaiseLivesChanged(int lives) => LivesChanged?.Invoke(lives);
    public static void RaiseHighScoreChanged(int score) => HighScoreChanged?.Invoke(score);
    public static void RaiseStateChanged(string state) => StateChanged?.Invoke(state);
    public static void RaiseNoise(Vector2 position) => NoiseMade?.Invoke(position);
    public static void RaiseAlarm() => AlarmRaised?.Invoke();
    public static void RaiseAgentStateChanged() => AgentStateChanged?.Invoke();
    public static void RaisePlayerCaught() => PlayerCaught?.Invoke();
    public static void RaiseGameWon() => GameWon?.Invoke();
    public static void RaisePelletCollected() => PelletCollected?.Invoke();
}
