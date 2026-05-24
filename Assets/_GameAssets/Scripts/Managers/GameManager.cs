using UnityEngine;
using System;

public class GameManager : MonoBehaviour
{
 public static GameManager Instance { get; private set; }

 public event Action<GameState> OnGameStateChanged;

[Header("References")]
[SerializeField] private EggCounterUI _eggCounterUI;
[SerializeField] private WinLoseUI _winLoseUI;

[Header("Settings")]
[SerializeField] private int _maxEggCount = 5;

private GameState _currentGameState;

private int _currentEggCount;

private void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        ChaneGameState(GameState.play);
    }

    public void ChaneGameState(GameState gameState)
    {
    OnGameStateChanged?.Invoke(gameState);
    _currentGameState = gameState;
    Debug.Log("Game State: " + gameState);
    }

    
public void OnEggCollected()
{
    _currentEggCount++;
    _eggCounterUI.SettEggCounterText(_currentEggCount, _maxEggCount);

    if (_currentEggCount == _maxEggCount)
    {
        //WIN
        _eggCounterUI.SettEggCompleted();
        ChaneGameState(GameState.GameOver);
        _winLoseUI.OnGameWin();
    }


}

public GameState GetCurrentGameState()
{
    return _currentGameState;
}

}
