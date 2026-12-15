using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public TMP_Text moneyText;
    public TMP_Text treesText;
    public TMP_Text messageText;
    public GameObject victory;

    public void UpdateMoney(int money)
    {
        moneyText.text = "Монеты   " + money;
    }

    public void UpdateTrees(int trees)
    {
        treesText.text = "Вырасти пять яблонь     " + trees + " / 5";
    }

    public void ShowMessage(string message)
    {
        messageText.text = message;
    }
}
