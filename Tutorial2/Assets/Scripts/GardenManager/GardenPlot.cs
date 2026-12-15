using UnityEngine;
using TMPro;

public class GardenPlot : MonoBehaviour
{
    public ResourceManager resources;
    public bool orchard;
    public TMP_Text label;
    public GameObject highlight;
    public Plant crop;
    private GameObject fence;

    public void Sow(Plant seed)
    {
        if (seed.isTree != orchard)
        {
            resources.ui.ShowMessage("Яблони растут в дальнем ряду, овощи в ближнем");
            return;
        }
        if (resources.money < seed.price)
        {
            resources.ui.ShowMessage("Не хватает монет");
            return;
        }

        resources.BuyPlant(seed.price);
        crop = Instantiate(seed, transform.position, Quaternion.identity);
        crop.plot = this;
        if (seed.fencePrefab != null)
            fence = Instantiate(seed.fencePrefab, transform.position, Quaternion.identity);
        label.text = "Растёт...";
        resources.ui.ShowMessage(seed.hint);
    }

    public void Harvest()
    {
        if (orchard)
        {
            resources.ui.ShowMessage("Яблоня приносит монеты сама");
            return;
        }
        if (!crop.ready)
        {
            resources.ui.ShowMessage("Урожай ещё растёт");
            return;
        }

        resources.SellHarvest(crop.value);
        crop.StopAllCoroutines();
        crop.ClearFruit();
        Destroy(crop.gameObject);
        Destroy(fence);
        crop = null;
        label.text = "Посадить";
    }
}
