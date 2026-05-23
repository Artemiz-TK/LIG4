using UnityEngine;
using UnityEngine.InputSystem;
using LIG4.Gameplay;

public class PlayerInputHandler : MonoBehaviour
{
    [SerializeField]
    private Camera m_MainCamera;

    [SerializeField]
    private GameManager m_GameManager;

    [SerializeField]
    private float m_Spacing = 1f;

    private void Update()
    {
        if (!Mouse.current.leftButton.wasPressedThisFrame)
            return;

        Vector2 mouse =
            Mouse.current.position.ReadValue();

        Vector3 world =
            m_MainCamera.ScreenToWorldPoint(
                new Vector3(
                    mouse.x,
                    mouse.y,
                    -m_MainCamera.transform.position.z
                )
            );

        float offsetX =
            (7 - 1) * m_Spacing * 0.5f;

        int column =
            Mathf.RoundToInt(
                (world.x + offsetX) / m_Spacing
            );

        if (column < 0 || column >= 7)
            return;

        m_GameManager.PlacePiece(column);
    }
}