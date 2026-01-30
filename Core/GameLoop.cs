using System;

namespace FullPakke.Core;

public class GameLoop
{
    private readonly Timer _timer;
    private readonly GameState _gameState;

    public event Action? OnTick;
    
    public GameLoop(GameState gameState)
    {
        _gameState = gameState;

        _timer = new Timer(600); //OSRS style tick
        _timer.Elapsed +=(_,_) =>Tick();
        _timer.AutoReset=true;
    }
    public void Start() =>_timer.Start();
    public void Stop()=>_timer.Stop();

    private void Tick()
    {
        _gameState.AdvanceTick();
        OnTick?.Invoke();
    }
}
