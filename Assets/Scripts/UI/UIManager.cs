using UnityEngine;
using LIG4.Events;
using LIG4.States;
using TMP_UGUI = TMPro.TextMeshProUGUI;

public class UIManager : MonoBehaviour
{
    [SerializeField]
    private TMP_UGUI m_TurnText;

    [SerializeField]
    private TMP_UGUI m_ResultText;

    private void OnEnable()
    {
        GameEvents.OnTurnChanged += UpdateTurn;
        GameEvents.OnGameEnded += ShowResult;
    }

    private void OnDisable()
    {
        GameEvents.OnTurnChanged -= UpdateTurn;
        GameEvents.OnGameEnded -= ShowResult;
    }

    private void UpdateTurn(CellState turn)
    {
        if (turn == CellState.Red) m_TurnText.color = Color.red;
        else m_TurnText.color = Color.yellow;

        m_TurnText.text = $"Turno: {turn}";
    }

    private void ShowResult(GameResult result)
    {
        m_TurnText.gameObject.SetActive(false);

        m_ResultText.color = result switch
        {
            GameResult.RedWins => Color.red,
            GameResult.YellowWins => Color.yellow,
            GameResult.Draw => Color.darkGray,
            _ => Color.white
        };

        m_ResultText.text = result switch
        {
            GameResult.RedWins =>
                "VERMELHO VENCEU",

            GameResult.YellowWins =>
                "AMARELO VENCEU",

            GameResult.Draw =>
                "EMPATE",

            _ => ""
        };
    }
}
