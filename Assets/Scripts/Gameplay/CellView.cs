using UnityEngine;

namespace LIG4.Gameplay
{
    public class CellView : MonoBehaviour
    {
        public int Column { get; private set; }

        public int Row { get; private set; }

        public void Initialize(int column, int row)
        {
            Column = column;
            Row = row;
        }
    }
}
