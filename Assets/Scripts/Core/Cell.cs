using LIG4.States;

namespace LIG4.Core
{
    public class Cell
    {
        public int Column { get; }
        public int Row { get; }

        public CellState State { get; private set; }

        public bool IsEmpty =>
            State == CellState.Empty;

        public Cell(int column, int row)
        {
            Column = column;
            Row = row;

            State = CellState.Empty;
        }

        public void SetState(CellState state)
        {
            State = state;
        }
    }
}
