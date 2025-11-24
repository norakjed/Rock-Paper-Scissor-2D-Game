using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameController : MonoBehaviour
{
    public List<Sprite> spriteList;
    public int yourMove;
    public int botMove;
    public TMP_Text resultText;
    public TMP_Text yourScore;
    public TMP_Text botScore;
    public int yourScoreCount;
    public int botScoreCount;
    GameObject yourImageObj;
    GameObject otherImageObj;
    // Start is called before the first frame update
    void Start()
    {
        yourImageObj = GameObject.Find("ImageYou");
        otherImageObj = GameObject.Find("ImageCom");
    }

    public void OnRandomClick()
    {
        botMove = Random.Range(0, spriteList.Count);
        otherImageObj.GetComponent<Image>().sprite = spriteList[botMove];
        Debug.Log("Random Clicked. Index:" + botMove);
    }
    public void OnClick(GameObject btn)
    {

        yourImageObj.GetComponent<Image>().sprite = btn.GetComponent<Image>().sprite;
        if (btn.name == "1_Rock")
        {
            yourMove = 0;
        }
        else if (btn.name == "2_Papper")
        {
            yourMove = 1;
        }
        else if (btn.name == "3_Scissors")
        {
            yourMove = 2;
        }
        Debug.Log("Your Move Index:" + yourMove);
        Debug.Log(btn.name + "Click");
    }
    public void CalculateScore()
    {
        if (yourMove == botMove)
        {
            resultText.text = "Draw!";
            Debug.Log("Draw!");
        }
        else if (yourMove == 0 && botMove == 2 ||
                  yourMove == 1 && botMove == 0 ||
                  yourMove == 2 && botMove == 1)
        {
            resultText.text = "You Win!";
            yourScoreCount += 1;
            yourScore.text = yourScoreCount.ToString();
            Debug.Log("You Win!");
        }
        else
        {
            resultText.text = "Bot Win!";
            botScoreCount += 1;
            botScore.text = botScoreCount.ToString();
            Debug.Log("Bot Win!");
        }
    }
}
