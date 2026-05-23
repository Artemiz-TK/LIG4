using UnityEngine;

namespace LIG4.Gameplay
{
    public class BoardView : MonoBehaviour
    {
        [Header("Grid")]

        [SerializeField]
        private int m_Width = 7;

        [SerializeField]
        private int m_Height = 6;

        [SerializeField]
        private float m_Spacing = 1f;

        [SerializeField]
        private CellView m_CellPrefab;

        [SerializeField]
        private PieceView m_PiecePrefab;

        private CellView[,] m_CellViews;

        private void Awake()
        {
            GenerateBoard();
        }

        private void GenerateBoard()
        {
            m_CellViews = new CellView[m_Width, m_Height];

            float offsetX = (m_Width - 1) * m_Spacing * 0.5f;

            float offsetY = (m_Height - 1) * m_Spacing * 0.5f;

            for (int x = 0; x < m_Width; x++)
            {
                for (int y = 0; y < m_Height; y++)
                {
                    Vector3 position = new(x * m_Spacing - offsetX, y * m_Spacing - offsetY, 0f);

                    CellView cell = Instantiate(m_CellPrefab, position, Quaternion.identity, transform);

                    cell.Initialize(x, y);

                    m_CellViews[x, y] = cell;
                }
            }
        }

        public void SpawnPiece(int column, int row, States.CellState state)
        {
            CellView cell = m_CellViews[column, row];

            PieceView piece = Instantiate(m_PiecePrefab, cell.transform.position, Quaternion.identity, transform);

            piece.Initialize(state);
        }
    }
}
