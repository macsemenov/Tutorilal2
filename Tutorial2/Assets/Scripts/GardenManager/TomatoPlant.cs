using System.Collections;
using UnityEngine;

public class TomatoPlant : Plant
{
    [Header("Tomatoes")]
    public float ripenTime = 15f;
    public Color unripeColor = Color.green;
    public Color ripeColor = Color.red;
    public Color rottenColor = Color.black;

    private int landedFruits;

    public override void UpdateValue()
    {
        value = 0;
        foreach (GardenFruit fruit in fruits)
        {
            if (fruit.fallen) continue;
            if (fruit.ripe)
                value += 5;
            else
                value += 1;
        }
        if (!ready) return;
        plot.label.text = "Сбор +" + value;
        if (value == 0) plot.label.text = "Убрать";
    }

    private IEnumerator Start()
    {
        yield return Grow(foliage, growTime);
        yield return SpawnFruits(true, rottenColor);
        ready = true;
        UpdateValue();

        // Each fruit ripens from its own creation time.
        while (!fruits[fruits.Count - 1].ripe)
            yield return null;

        yield return new WaitForSeconds(2.5f);
        yield return DropFruits();
    }

    protected override void OnFruitSpawned(GardenFruit fruit)
    {
        fruit.StartRipening(ripenTime, unripeColor, ripeColor);
    }

    public override void FruitLanded()
    {
        landedFruits++;
        if (landedFruits == fruits.Count)
            foliage.gameObject.SetActive(false);
    }
}
