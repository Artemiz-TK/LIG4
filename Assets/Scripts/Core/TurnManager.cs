using LIG4.Events;
using LIG4.States;

namespace LIG4.Core
{
    public class TurnManager
    {
        public CellState currentTurn { get; private set; } = CellState.Red;

        public void SwitchTurn()
        {
            currentTurn =
                currentTurn == CellState.Red
                ? CellState.Yellow
                : CellState.Red;

            GameEvents.OnTurnChanged?.Invoke(currentTurn);
        }
    }
}
