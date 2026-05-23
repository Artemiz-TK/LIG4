using LIG4.States;

namespace LIG4.Core
{
    public static class VictoryChecker
    {
        public static bool HasWon(Board board, CellState piece)
        {
            for (int x = 0; x < Board.Width; x++)
            {
                for (int y = 0; y < Board.Height; y++)
                {
                    if (
                        CheckDirection(board, x, y, 1, 0, piece) ||
                        CheckDirection(board, x, y, 0, 1, piece) ||
                        CheckDirection(board, x, y, 1, 1, piece) ||
                        CheckDirection(board, x, y, 1, -1, piece)
                    )
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static bool CheckDirection(Board board, int startX, int startY, int dx, int dy, CellState piece)
        {
            for (int i = 0; i < 4; i++)
            {
                int x = startX + dx * i;
                int y = startY + dy * i;

                if (
                    x < 0 || x >= Board.Width ||
                    y < 0 || y >= Board.Height
                )
                    return false;

                if (board.GetCell(x, y).State != piece)
                    return false;
            }

            return true;
        }
    }
}
