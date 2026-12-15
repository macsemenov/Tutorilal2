using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class GardenManager : MonoBehaviour
{
    public static GardenManager Instance { get; private set; }
    public GameObject[] plants;
    public Camera gardenCamera;
    public Collider ground;
    public GardenHud hud;

    // Indices follow the existing Canvas buttons and prefab list.
    const int Apple = 0, Tomato = 1, Potato = 2;
    readonly int[] prices = { 100, 10, 2 };
    readonly GardenPlot[] plots = new GardenPlot[11];
    int selected = Potato, money = 10;
    bool won;

    void Awake()
    {
        Instance = this;
        gardenCamera.orthographic = true;
        var cameraTransform = gardenCamera.transform;
        cameraTransform.rotation = Quaternion.Euler(44, 0, 0);
        cameraTransform.position = Vector3.up * .75f - cameraTransform.forward * 20;
        for (int i = 0; i < plots.Length; i++)
        {
            bool tree = i < 5;
            float x = tree ? (i - 2) * 4.2f : (i - 7.5f) * 3.55f;
            plots[i] = GardenPlot.Create(transform, new Vector3(x, 0, tree ? 2.45f : -2.45f), tree);
        }
        hud.Build(prices);
    }

    public void SelectPlant(int index) => selected = index;

    public void Pay(int amount)
    {
        money += amount;
        hud.Message("Урожай   +" + amount);
    }

    void Update()
    {
        if (won) return;
        gardenCamera.orthographicSize = Mathf.Max(6.6f, 11.2f / gardenCamera.aspect);
        int trees = 0, occupied = 0;
        GardenPlot hover = null;
        var mouse = Mouse.current;
        bool pointing = mouse != null && !EventSystem.current.IsPointerOverGameObject();
        Ray ray = pointing ? gardenCamera.ScreenPointToRay(mouse.position.ReadValue()) : default;
        for (int i = 0; i < plots.Length; i++)
        {
            var plot = plots[i];
            if (pointing && plot.Hit(ray)) hover = plot;
            var crop = plot.crop;
            if (crop)
            {
                occupied++;
                if (plot.tree && crop.Ready) trees++;
            }
            bool valid = crop ? !plot.tree && crop.Ready : plot.tree == (selected == Apple);
            plot.Highlight(plot == hover, valid && (crop || money >= prices[selected]));
            hud.Plot(i, gardenCamera, plot);
        }
        if (occupied == 0 && money < prices[Potato])
        {
            money = prices[Potato];
            selected = Potato;
            hud.Message("Подарок на новую посадку");
        }
        hud.Status(money, trees, selected);
        if (trees == 5)
        {
            won = true;
            hud.Win();
            return;
        }
        if (hover == null || !mouse.leftButton.wasPressedThisFrame) return;

        if (hover.crop)
        {
            if (hover.tree) hud.Message("Яблоня приносит доход сама");
            else if (!hover.crop.Ready) hud.Message("Урожай ещё растёт");
            else
            {
                Pay(hover.crop.Value);
                hover.crop.StopAllCoroutines();
                hover.crop.ClearFruit();
                Destroy(hover.crop.gameObject);
                hover.crop = null;
                hover.Fence(-1);
            }
            return;
        }
        if (hover.tree != (selected == Apple))
        {
            hud.Message(hover.tree ? "Здесь растут яблони" : "Яблони сажаем в дальнем ряду");
            return;
        }
        if (money < prices[selected])
        {
            hud.Message("Не хватает монет");
            return;
        }
        money -= prices[selected];
        hover.Fence(selected);
        var cropToGrow = hover.PlantSeed(plants[selected]);
        if (selected == Potato)
        {
            cropToGrow.growTime = 3;
            ((PotatoPlant)cropToGrow).moundGrowTime = 2;
        }
        else if (selected == Tomato)
        {
            cropToGrow.growTime = 3;
            cropToGrow.fruitGrowTime = 1.5f;
            cropToGrow.fruitInterval = 0.5f;
            cropToGrow.dropInterval = 1;
            ((TomatoPlant)cropToGrow).ripenTime = 7;
        }
        else
        {
            cropToGrow.fruitGrowTime = 0.65f;
            cropToGrow.fruitInterval = 0.35f;
            cropToGrow.dropInterval = 0.3f;
        }
    }
}
