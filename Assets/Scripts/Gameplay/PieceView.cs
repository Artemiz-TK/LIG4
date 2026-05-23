using UnityEngine;
using LIG4.States;

namespace LIG4.Gameplay
{
    public class PieceView : MonoBehaviour
    {
        [SerializeField]
        private SpriteRenderer m_SpriteRenderer;

        [SerializeField]
        private Color m_RedColor;

        [SerializeField]
        private Color m_YellowColor;

        public void Initialize(CellState state)
        {
            m_SpriteRenderer.color =
                state == CellState.Red
                ? m_RedColor
                : m_YellowColor;
        }
    }
}
