using UnityEngine;
using LIG4.Core;
using LIG4.Events;
using LIG4.States;

namespace LIG4.Gameplay
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField]
        private BoardView m_BoardView;

        private Board m_Board;

        private CellState m_CurrentTurn =
            CellState.Red;

        private bool m_GameEnded;

        private void Awake()
        {
            m_Board = new Board();
        }

        private void Start()
        {
            GameEvents.OnTurnChanged?.Invoke(m_CurrentTurn);
        }

        public void PlacePiece(int column)
        {
            if (m_GameEnded)
                return;

            bool success = m_Board.TryPlacePiece(column, m_CurrentTurn, out Cell placedCell);

            if (!success)
                return;

            m_BoardView.SpawnPiece(placedCell.Column, placedCell.Row, m_CurrentTurn);

            if (VictoryChecker.HasWon(m_Board, m_CurrentTurn))
            {
                m_GameEnded = true;

                GameResult result = m_CurrentTurn == CellState.Red ? GameResult.RedWins : GameResult.YellowWins;

                GameEvents.OnGameEnded?.Invoke(result);

                return;
            }

            if (m_Board.IsGameBoardFull())
            {
                m_GameEnded = true;
                GameEvents.OnGameEnded?.Invoke(GameResult.Draw);
                return;
            }

            m_CurrentTurn = m_CurrentTurn == CellState.Red ? CellState.Yellow : CellState.Red;

            GameEvents.OnTurnChanged?.Invoke(m_CurrentTurn);
        }
    }
}
