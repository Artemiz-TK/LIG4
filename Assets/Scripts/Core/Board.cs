using LIG4.States;

namespace LIG4.Core
{
    public class Board
    {
        public const int Width = 7;
        public const int Height = 6;

        private readonly Cell[,] cells;

        public Board()
        {
            cells = new Cell[Width, Height];

            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    cells[x, y] = new Cell(x, y);
                }
            }
        }

        public Cell GetCell(int x, int y)
        {
            return cells[x, y];
        }

        public bool TryPlacePiece(int column, CellState state, out Cell placedCell)
        {
            placedCell = null;

            for (int y = 0; y < Height; y++)
            {
                Cell cell = cells[column, y];

                if (cell.IsEmpty)
                {
                    cell.SetState(state);

                    placedCell = cell;

                    return true;
                }
            }

            return false;
        }

        public bool IsGameBoardFull()
        {
            for (int i = 0; i < Width; i++)
            {
                if (!IsThisColumnFull(i))
                    return false;
            }

            return true;
        }

        private bool IsThisColumnFull(int column)
        {
            return cells[column, Height - 1].State != CellState.Empty;
        }
    }
}
