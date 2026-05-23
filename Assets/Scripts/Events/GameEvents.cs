using System;
using LIG4.States;

namespace LIG4.Events
{
    public static class GameEvents
    {
        public static Action<int> OnColumnSelected;

        public static Action<int, int, CellState> OnPiecePlaced;

        public static Action<CellState> OnTurnChanged;

        public static Action<GameResult> OnGameEnded;
    }
}
