using System;
using System.Security;

namespace FullPakke.Core;

public class GameState
{
    public Player Player {get;} = new ();
    public int Tick{get;private set;}

    public void AdvanceTick()
    {
        Tick++;
    }
}
