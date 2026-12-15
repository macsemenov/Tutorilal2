using UnityEngine;

public class ResourceManager : MonoBehaviour
{
    public UIManager ui;
    public int money = 10;
    public int trees;
    public int planted;

    void Start()
    {
        ui.UpdateMoney(money);
        ui.UpdateTrees(trees);
    }

    public void AddMoney(int amount)
    {
        money += amount;
        ui.UpdateMoney(money);
    }

    public void BuyPlant(int price)
    {
        planted++;
        money -= price;
        ui.UpdateMoney(money);
    }

    public void SellHarvest(int value)
    {
        planted--;
        AddMoney(value);
        ui.ShowMessage("Урожай продан за " + value);

        // Даже после потери последнего куста можно посадить картошку.
        if (planted == 0 && money < 2)
        {
            AddMoney(2 - money);
            ui.ShowMessage("Подарок на посадку картофеля");
        }
    }

    public void TreeGrown()
    {
        trees++;
        ui.UpdateTrees(trees);
        if (trees == 5)
            ui.victory.SetActive(true);
    }
}
