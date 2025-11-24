using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameControllerPVP : MonoBehaviour
{
    [Header("Sprites (Rock = 0, Paper = 1, Scissors = 2)")]
    public List<Sprite> spriteList;

    [Header("Move Images")]
    public Image p1Image;       // final revealed image
    public Image p2Image;       // final revealed image
    public Sprite hiddenSprite; // a "?" sprite for hidden moves

    [Header("UI Panels")]
    public GameObject p1ButtonsPanel;
    public GameObject p2ButtonsPanel;

    [Header("UI Texts")]
    public TMP_Text resultText;
    public TMP_Text p1ScoreText;
    public TMP_Text p2ScoreText;

    [Header("Buttons")]
    public GameObject nextRoundButton;
    public GameObject restartButton;

    int p1Move = -1;
    int p2Move = -1;

    int p1Score = 0;
    int p2Score = 0;

    void Start()
    {
        RestartGame();
    }

    // -------------------------------------------------------------
    // PLAYER 1 SELECT
    // -------------------------------------------------------------
    public void Player1Select(int moveIndex)
    {
        p1Move = moveIndex;

        // Hide P1 move from Player 2
        p1Image.sprite = hiddenSprite;
        p1Image.color = Color.white;

        // Disable P1 buttons, enable P2 but inactive
        SetPanelInteractable(p1ButtonsPanel, false);
        SetPanelInteractable(p2ButtonsPanel, true);

        resultText.text = "Player 2, choose your move!";
    }

    // -------------------------------------------------------------
    // PLAYER 2 SELECT
    // -------------------------------------------------------------
    public void Player2Select(int moveIndex)
    {
        p2Move = moveIndex;

        // Hide P2 move until we reveal later
        p2Image.sprite = hiddenSprite;
        p2Image.color = Color.white;

        // Now calculate
        CalculateWinner();
    }

    // -------------------------------------------------------------
    // CALCULATE RESULT
    // -------------------------------------------------------------
    void CalculateWinner()
    {
        // Reveal actual moves AFTER P2 chooses
        p1Image.sprite = spriteList[p1Move];
        p2Image.sprite = spriteList[p2Move];

        // Determine winner
        if (p1Move == p2Move)
        {
            resultText.text = "Draw!";
        }
        else if (p1Move == 0 && p2Move == 2 ||
                 p1Move == 1 && p2Move == 0 ||
                 p1Move == 2 && p2Move == 1)
        {
            resultText.text = "Player 1 Wins Round!";
            p1Score++;
            p1ScoreText.text = p1Score.ToString();
        }
        else
        {
            resultText.text = "Player 2 Wins Round!";
            p2Score++;
            p2ScoreText.text = p2Score.ToString();
        }

        // Check match winner (first to 3)
        if (p1Score >= 3)
        {
            resultText.text = "Player 1 WINS the GAME!";
            EndGame();
            return;
        }
        else if (p2Score >= 3)
        {
            resultText.text = "Player 2 WINS the GAME!";
            EndGame();
            return;
        }

        // Pause, show results, wait for next round
        SetPanelInteractable(p1ButtonsPanel, false);
        SetPanelInteractable(p2ButtonsPanel, false);
        nextRoundButton.SetActive(true);
    }

    // -------------------------------------------------------------
    // NEXT ROUND
    // -------------------------------------------------------------
    public void NextRound()
    {
        p1Move = -1;
        p2Move = -1;

        // Show "?" sprites again
        p1Image.sprite = hiddenSprite;
        p2Image.sprite = hiddenSprite;

        p1Image.color = Color.white;
        p2Image.color = Color.white;

        // Player 1 starts again
        SetPanelInteractable(p1ButtonsPanel, true);
        SetPanelInteractable(p2ButtonsPanel, false);

        resultText.text = "Player 1, choose your move!";
        nextRoundButton.SetActive(false);
    }

    // -------------------------------------------------------------
    // END GAME
    // -------------------------------------------------------------
    void EndGame()
    {
        nextRoundButton.SetActive(false);
        restartButton.SetActive(true);

        SetPanelInteractable(p1ButtonsPanel, false);
        SetPanelInteractable(p2ButtonsPanel, false);
    }

    // -------------------------------------------------------------
    // FULL GAME RESET
    // -------------------------------------------------------------
    public void RestartGame()
    {
        p1Score = 0;
        p2Score = 0;

        p1ScoreText.text = "0";
        p2ScoreText.text = "0";


        NextRound();
    }

    // -------------------------------------------------------------
    // MAKE PANEL LOOK DISABLED BUT STILL VISIBLE
    // -------------------------------------------------------------
    void SetPanelInteractable(GameObject panel, bool state)
    {
        Button[] buttons = panel.GetComponentsInChildren<Button>();
        foreach (Button b in buttons)
            b.interactable = state;

        // Fade the panel so it looks inactive
        CanvasGroup cg = panel.GetComponent<CanvasGroup>();
        if (cg == null) cg = panel.AddComponent<CanvasGroup>();

        cg.alpha = state ? 1f : 0.35f; // faded when inactive
    }
}
