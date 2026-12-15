using System.Collections;
using UnityEngine;

public class ApplePlant : Plant
{
    private IEnumerator Start()
    {
        yield return Grow(foliage, growTime);
        ready = true;
        plot.resources.TreeGrown();
        plot.label.text = "+" + value + " за цикл";
        while (true)
        {
            yield return SpawnFruits();
            yield return DropFruits();
            yield return new WaitForSeconds(2f);
            ClearFruit();
            plot.resources.AddMoney(value);
        }
    }
}
